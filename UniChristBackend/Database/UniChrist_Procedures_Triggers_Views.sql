-- ============================================================================
-- DATABASE MANAGEMENT SYSTEMS PROJECT (BCA381-4)
-- CHRIST (Deemed to be University) - Bangalore Yeshwanthpur Campus
-- Department of Computer Science | Academic Year: 2025-2026
--
-- PROJECT TITLE: UniChrist - Integrated Smart Campus ERP & Location Services
-- ADVANCED DATABASE OBJECTS: STORED PROCEDURES, TRIGGERS & ANALYTICAL VIEWS
-- For Evaluation: Dr Hemanth K S (Guide)
-- Team: Mayank Raj Gupta (2543115), Sonti Sri Lakshmi Aslesha (2543140), Aadiya Naresh (2543163)
-- ============================================================================

USE unichrist_db;

-- ============================================================================
-- 1. ANALYTICAL & REPORTING VIEWS
-- ============================================================================

-- View 1: Live Faculty Location & Consultation Status View
CREATE OR REPLACE VIEW vw_LiveFacultyLocations AS
SELECT 
    f.faculty_id,
    u.full_name AS faculty_name,
    u.email AS faculty_email,
    f.designation,
    d.dept_name,
    cb.block_name AS cabin_block,
    cr.room_number AS cabin_room,
    f.consultation_hours,
    COALESCE(ov.status_type, 
             CASE 
                WHEN tt.schedule_id IS NOT NULL THEN 'IN_CLASS'
                ELSE 'AVAILABLE'
             END) AS current_status,
    COALESCE(ov.notes,
             CASE 
                WHEN tt.schedule_id IS NOT NULL THEN CONCAT('In Lecture: ', tt.course_code, ' (', tt_room.room_number, ')')
                ELSE CONCAT('Available in Cabin: ', cr.room_number)
             END) AS location_details
FROM faculties f
JOIN users u ON f.faculty_id = u.user_id
JOIN departments d ON f.dept_id = d.dept_id
LEFT JOIN campus_rooms cr ON f.cabin_room_id = cr.room_id
LEFT JOIN campus_blocks cb ON cr.block_id = cb.block_id
LEFT JOIN faculty_status_overrides ov ON f.faculty_id = ov.faculty_id 
    AND ov.override_date = CURRENT_DATE 
    AND CURRENT_TIME BETWEEN ov.start_time AND ov.end_time
LEFT JOIN faculty_timetables tt ON f.faculty_id = tt.faculty_id
    AND tt.day_of_week = UPPER(DAYNAME(CURRENT_DATE))
    AND CURRENT_TIME BETWEEN tt.start_time AND tt.end_time
LEFT JOIN campus_rooms tt_room ON tt.room_id = tt_room.room_id;

-- View 2: Cafeteria Daily Revenue and Vendor Sales Summary
CREATE OR REPLACE VIEW vw_CafeteriaDailySalesReport AS
SELECT 
    v.vendor_id,
    v.vendor_name,
    b.block_name,
    DATE(o.order_timestamp) AS sales_date,
    COUNT(DISTINCT o.order_id) AS total_orders,
    SUM(o.total_amount) AS gross_revenue_inr,
    AVG(o.total_amount) AS average_order_value_inr
FROM cafeteria_vendors v
JOIN campus_blocks b ON v.block_id = b.block_id
LEFT JOIN cafeteria_orders o ON v.vendor_id = o.vendor_id AND o.order_status != 'CANCELLED'
GROUP BY v.vendor_id, v.vendor_name, b.block_name, DATE(o.order_timestamp);

-- View 3: Grievance Resolution SLA and Category Performance
CREATE OR REPLACE VIEW vw_GrievanceSLAReport AS
SELECT 
    g.category,
    COUNT(g.ticket_id) AS total_tickets,
    SUM(CASE WHEN g.status = 'PENDING' THEN 1 ELSE 0 END) AS pending_tickets,
    SUM(CASE WHEN g.status = 'IN_PROGRESS' THEN 1 ELSE 0 END) AS in_progress_tickets,
    SUM(CASE WHEN g.status = 'RESOLVED' THEN 1 ELSE 0 END) AS resolved_tickets,
    ROUND(SUM(CASE WHEN g.status = 'RESOLVED' THEN 1 ELSE 0 END) * 100.0 / COUNT(g.ticket_id), 2) AS resolution_rate_percentage
FROM grievances g
GROUP BY g.category;

-- View 4: Real-time Parking Block Occupancy Overview
CREATE OR REPLACE VIEW vw_ParkingOccupancySummary AS
SELECT 
    b.block_code,
    b.block_name,
    COUNT(p.slot_id) AS total_slots,
    SUM(CASE WHEN p.is_occupied = 1 THEN 1 ELSE 0 END) AS occupied_slots,
    SUM(CASE WHEN p.is_occupied = 0 THEN 1 ELSE 0 END) AS vacant_slots,
    SUM(CASE WHEN p.is_ev_charging = 1 THEN 1 ELSE 0 END) AS ev_charging_slots,
    ROUND((SUM(CASE WHEN p.is_occupied = 1 THEN 1 ELSE 0 END) * 100.0) / COUNT(p.slot_id), 1) AS occupancy_percentage
FROM campus_blocks b
JOIN parking_slots p ON b.block_id = p.block_id
GROUP BY b.block_code, b.block_name;

-- View 5: Live Cafeteria Order Queue
CREATE OR REPLACE VIEW vw_CafeteriaLiveQueue AS
SELECT
    o.order_id,
    o.token_number,
    u.full_name AS customer_name,
    u.register_number,
    v.vendor_name,
    b.block_code,
    o.total_amount,
    o.payment_mode,
    o.order_status,
    o.order_timestamp,
    TIMESTAMPDIFF(MINUTE, o.order_timestamp, NOW()) AS wait_minutes
FROM cafeteria_orders o
JOIN users u ON o.user_id = u.user_id
JOIN cafeteria_vendors v ON o.vendor_id = v.vendor_id
JOIN campus_blocks b ON v.block_id = b.block_id
WHERE o.order_status IN ('PLACED', 'PREPARING', 'READY')
ORDER BY o.order_timestamp ASC;

-- View 6: Active Grievances SLA Tracking
CREATE OR REPLACE VIEW vw_ActiveGrievancesSLA AS
SELECT
    g.ticket_id,
    g.ticket_subject,
    g.category,
    g.priority,
    g.status,
    u.full_name AS student_name,
    u.register_number,
    COALESCE(r.room_number, 'General Campus') AS location_room,
    COALESCE(st.full_name, 'Unassigned') AS assigned_staff,
    g.created_at,
    TIMESTAMPDIFF(HOUR, g.created_at, NOW()) AS hours_open,
    CASE
        WHEN TIMESTAMPDIFF(HOUR, g.created_at, NOW()) > 48 THEN 'SLA_BREACHED'
        WHEN TIMESTAMPDIFF(HOUR, g.created_at, NOW()) > 24 THEN 'AT_RISK'
        ELSE 'ON_TRACK'
    END AS sla_status
FROM grievances g
JOIN users u ON g.student_id = u.user_id
LEFT JOIN campus_rooms r ON g.room_id = r.room_id
LEFT JOIN users st ON g.assigned_to_staff_id = st.user_id
WHERE g.status IN ('PENDING', 'ASSIGNED', 'IN_PROGRESS')
ORDER BY g.created_at ASC;

-- ============================================================================
-- 2. DATABASE TRIGGERS
-- ============================================================================

DELIMITER $$

-- Trigger 1: Auto-generate Audit Trail on Grievance Status Change
DROP TRIGGER IF EXISTS trg_GrievanceAudit_AfterUpdate$$
CREATE TRIGGER trg_GrievanceAudit_AfterUpdate
AFTER UPDATE ON grievances
FOR EACH ROW
BEGIN
    IF OLD.status != NEW.status THEN
        INSERT INTO grievance_audit_logs (
            ticket_id, 
            changed_by_user_id, 
            previous_status, 
            new_status, 
            action_timestamp, 
            action_comment
        ) VALUES (
            NEW.ticket_id,
            COALESCE(NEW.assigned_to_staff_id, NEW.student_id),
            OLD.status,
            NEW.status,
            NOW(),
            CONCAT('Status updated automatically from ', OLD.status, ' to ', NEW.status)
        );
    END IF;
END$$

-- Trigger 2: Prevent placing orders with quantity greater than available stock
DROP TRIGGER IF EXISTS trg_ValidateOrderItemStock_BeforeInsert$$
CREATE TRIGGER trg_ValidateOrderItemStock_BeforeInsert
BEFORE INSERT ON cafeteria_order_items
FOR EACH ROW
BEGIN
    DECLARE v_available_stock INT;
    DECLARE v_item_name VARCHAR(100);

    SELECT current_stock_qty, item_name 
    INTO v_available_stock, v_item_name
    FROM cafeteria_items 
    WHERE item_id = NEW.item_id;

    IF v_available_stock < NEW.quantity THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Error: Requested quantity exceeds available cafeteria stock.';
    END IF;
END$$

-- ============================================================================
-- 3. TRANSACTION-SAFE STORED PROCEDURES (ACID COMPLIANCE)
-- ============================================================================

-- Stored Procedure 1: Atomic Cafeteria Pre-Order Creation with Token Generation
DROP PROCEDURE IF EXISTS sp_PlaceCafeteriaOrder$$
CREATE PROCEDURE sp_PlaceCafeteriaOrder (
    IN p_user_id INT,
    IN p_vendor_id INT,
    IN p_item_id INT,
    IN p_quantity INT,
    IN p_payment_mode VARCHAR(30),
    OUT p_order_id INT,
    OUT p_token_number INT,
    OUT p_total_amount DECIMAL(9,2)
)
proc_label: BEGIN
    DECLARE v_item_price DECIMAL(8,2);
    DECLARE v_stock INT;
    DECLARE v_subtotal DECIMAL(9,2);
    DECLARE v_today_orders INT;

    -- Error handler to rollback transaction on any SQL error
    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;

    -- 1. Check stock and price
    SELECT price, current_stock_qty INTO v_item_price, v_stock
    FROM cafeteria_items
    WHERE item_id = p_item_id AND is_available = 1
    FOR UPDATE;

    IF v_stock IS NULL OR v_stock < p_quantity THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Selected item is out of stock or unavailable.';
    END IF;

    -- 2. Calculate subtotal & generate daily cycling token (101 - 999)
    SET v_subtotal = v_item_price * p_quantity;
    SET p_total_amount = v_subtotal;

    SELECT COUNT(*) INTO v_today_orders
    FROM cafeteria_orders
    WHERE DATE(order_timestamp) = CURRENT_DATE;

    SET p_token_number = 100 + (v_today_orders % 900) + 1;

    -- 3. Insert Cafeteria Order Header
    INSERT INTO cafeteria_orders (
        user_id, vendor_id, order_timestamp, token_number, total_amount, payment_mode, order_status
    ) VALUES (
        p_user_id, p_vendor_id, NOW(), p_token_number, v_subtotal, p_payment_mode, 'PLACED'
    );

    SET p_order_id = LAST_INSERT_ID();

    -- 4. Insert Order Item Detail
    INSERT INTO cafeteria_order_items (
        order_id, item_id, quantity, unit_price, subtotal
    ) VALUES (
        p_order_id, p_item_id, p_quantity, v_item_price, v_subtotal
    );

    -- 5. Decrement Item Stock Inventory
    UPDATE cafeteria_items
    SET current_stock_qty = current_stock_qty - p_quantity
    WHERE item_id = p_item_id;

    COMMIT;
END$$

-- Stored Procedure 2: Atomic Parking Slot Occupancy Sensor Toggle
DROP PROCEDURE IF EXISTS sp_ToggleParkingSlot$$
CREATE PROCEDURE sp_ToggleParkingSlot (
    IN p_slot_id INT,
    IN p_is_occupied BOOLEAN,
    IN p_vehicle_reg VARCHAR(30),
    IN p_user_id INT
)
BEGIN
    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;

    IF p_is_occupied = 1 THEN
        -- Slot marked occupied: update slot and insert parking entry log
        UPDATE parking_slots
        SET is_occupied = 1,
            assigned_vehicle_reg = p_vehicle_reg
        WHERE slot_id = p_slot_id;

        INSERT INTO parking_logs (slot_id, user_id, vehicle_reg_number, entry_timestamp)
        VALUES (p_slot_id, p_user_id, p_vehicle_reg, NOW());
    ELSE
        -- Slot released: update slot and close active parking log
        UPDATE parking_slots
        SET is_occupied = 0,
            assigned_vehicle_reg = NULL
        WHERE slot_id = p_slot_id;

        UPDATE parking_logs
        SET exit_timestamp = NOW()
        WHERE slot_id = p_slot_id AND exit_timestamp IS NULL
        ORDER BY entry_timestamp DESC
        LIMIT 1;
    END IF;

    COMMIT;
END$$

-- Trigger 3: Auto-mark Cafeteria Item Unavailable When Stock Hits Zero
DROP TRIGGER IF EXISTS trg_CafeteriaInventory_AfterUpdate$$
CREATE TRIGGER trg_CafeteriaInventory_AfterUpdate
BEFORE UPDATE ON cafeteria_items
FOR EACH ROW
BEGIN
    IF NEW.current_stock_qty < 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Cafeteria stock quantity cannot be negative.';
    END IF;
    IF NEW.current_stock_qty = 0 THEN
        SET NEW.is_available = 0;
    END IF;
END$$

-- Trigger 4: Library Inventory Integrity Validation
DROP TRIGGER IF EXISTS trg_LibraryInventory_BeforeUpdate$$
CREATE TRIGGER trg_LibraryInventory_BeforeUpdate
BEFORE UPDATE ON library_books
FOR EACH ROW
BEGIN
    IF NEW.available_copies < 0 OR NEW.available_copies > NEW.total_copies THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Invalid library inventory: available_copies must be between 0 and total_copies.';
    END IF;
END$$

-- Trigger 5: Grievance Input Integrity Validation
DROP TRIGGER IF EXISTS trg_GrievanceValidate_BeforeInsert$$
CREATE TRIGGER trg_GrievanceValidate_BeforeInsert
BEFORE INSERT ON grievances
FOR EACH ROW
BEGIN
    IF TRIM(NEW.ticket_subject) = '' OR TRIM(NEW.description) = '' THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Grievance subject and description cannot be empty.';
    END IF;
END$$

-- Stored Procedure 3: Get Faculty Current Location by Day & Time
DROP PROCEDURE IF EXISTS sp_GetFacultyCurrentLocation$$
CREATE PROCEDURE sp_GetFacultyCurrentLocation (
    IN p_faculty_id INT,
    IN p_day VARCHAR(15),
    IN p_time TIME
)
BEGIN
    DECLARE v_day VARCHAR(15);
    DECLARE v_time TIME;

    SET v_day = COALESCE(NULLIF(UPPER(TRIM(p_day)), ''), UPPER(DAYNAME(CURRENT_DATE)));
    SET v_time = COALESCE(p_time, CURRENT_TIME);

    SELECT
        f.faculty_id,
        u.full_name AS faculty_name,
        f.designation,
        d.dept_name AS department_name,
        COALESCE(ov.status_type,
            CASE WHEN tt.schedule_id IS NOT NULL THEN 'IN_CLASS' ELSE 'AVAILABLE' END
        ) AS status_badge,
        COALESCE(
            CASE WHEN ov.override_id IS NOT NULL AND ov_room.room_id IS NOT NULL
                 THEN CONCAT(ov_room.room_number, ' (', ov_blk.block_code, ')')
                 WHEN ov.override_id IS NOT NULL THEN COALESCE(ov.notes, ov.status_type)
                 WHEN tt.schedule_id IS NOT NULL
                 THEN CONCAT(tt_room.room_number, ' (', tt_blk.block_code, ')')
                 ELSE CONCAT(cr.room_number, ' (', cb.block_code, ')')
            END,
            'Staff Room 304 (BLK-A)'
        ) AS current_location,
        tt.course_code,
        tt.course_name,
        tt.class_section,
        f.consultation_hours
    FROM faculties f
    JOIN users u ON f.faculty_id = u.user_id
    JOIN departments d ON f.dept_id = d.dept_id
    LEFT JOIN campus_rooms cr ON f.cabin_room_id = cr.room_id
    LEFT JOIN campus_blocks cb ON cr.block_id = cb.block_id
    LEFT JOIN faculty_status_overrides ov ON f.faculty_id = ov.faculty_id
        AND ov.override_date = CURRENT_DATE
        AND v_time BETWEEN ov.start_time AND ov.end_time
    LEFT JOIN campus_rooms ov_room ON ov.assigned_room_id = ov_room.room_id
    LEFT JOIN campus_blocks ov_blk ON ov_room.block_id = ov_blk.block_id
    LEFT JOIN faculty_timetables tt ON f.faculty_id = tt.faculty_id
        AND tt.day_of_week = v_day
        AND v_time BETWEEN tt.start_time AND tt.end_time
    LEFT JOIN campus_rooms tt_room ON tt.room_id = tt_room.room_id
    LEFT JOIN campus_blocks tt_blk ON tt_room.block_id = tt_blk.block_id
    WHERE (p_faculty_id IS NULL OR p_faculty_id = 0 OR f.faculty_id = p_faculty_id)
    ORDER BY u.full_name ASC;
END$$

-- Stored Procedure 4: Lodge Grievance Ticket with Initial Audit Trail (ACID)
DROP PROCEDURE IF EXISTS sp_LodgeGrievanceTicket$$
CREATE PROCEDURE sp_LodgeGrievanceTicket (
    IN p_student_id INT,
    IN p_category VARCHAR(50),
    IN p_room_id INT,
    IN p_subject VARCHAR(180),
    IN p_description TEXT,
    IN p_priority VARCHAR(20),
    OUT p_ticket_id INT
)
BEGIN
    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;

    INSERT INTO grievances (
        student_id, category, room_id, ticket_subject, description, priority, status, created_at
    ) VALUES (
        p_student_id, p_category, p_room_id, p_subject, p_description, COALESCE(NULLIF(p_priority, ''), 'MEDIUM'), 'PENDING', NOW()
    );

    SET p_ticket_id = LAST_INSERT_ID();

    INSERT INTO grievance_audit_logs (
        ticket_id, changed_by_user_id, previous_status, new_status, action_timestamp, action_comment
    ) VALUES (
        p_ticket_id, p_student_id, NULL, 'PENDING', NOW(), 'Ticket registered via sp_LodgeGrievanceTicket.'
    );

    COMMIT;
END$$

-- Stored Procedure 5: Canonical Parking Occupancy Update
DROP PROCEDURE IF EXISTS sp_UpdateParkingOccupancy$$
CREATE PROCEDURE sp_UpdateParkingOccupancy (
    IN p_slot_id INT,
    IN p_is_occupied BOOLEAN,
    IN p_vehicle_reg VARCHAR(30),
    IN p_user_id INT
)
BEGIN
    CALL sp_ToggleParkingSlot(p_slot_id, p_is_occupied, p_vehicle_reg, p_user_id);
END$$

-- Stored Procedure 6 (CURSOR): Escalate Overdue Grievances (>48h) & Log SLA Audit
DROP PROCEDURE IF EXISTS sp_EscalateOverdueGrievancesCursor$$
CREATE PROCEDURE sp_EscalateOverdueGrievancesCursor (
    OUT p_escalated_count INT
)
BEGIN
    DECLARE v_done INT DEFAULT 0;
    DECLARE v_ticket_id INT;
    DECLARE v_student_id INT;
    DECLARE v_current_status VARCHAR(20);

    DECLARE cur_overdue CURSOR FOR
        SELECT ticket_id, student_id, status
        FROM grievances
        WHERE status IN ('PENDING', 'ASSIGNED')
          AND priority != 'HIGH'
          AND TIMESTAMPDIFF(HOUR, created_at, NOW()) >= 48;

    DECLARE CONTINUE HANDLER FOR NOT FOUND SET v_done = 1;

    SET p_escalated_count = 0;

    OPEN cur_overdue;
    read_loop: LOOP
        FETCH cur_overdue INTO v_ticket_id, v_student_id, v_current_status;
        IF v_done = 1 THEN
            LEAVE read_loop;
        END IF;

        UPDATE grievances
        SET priority = 'HIGH'
        WHERE ticket_id = v_ticket_id;

        INSERT INTO grievance_audit_logs (
            ticket_id, changed_by_user_id, previous_status, new_status, action_timestamp, action_comment
        ) VALUES (
            v_ticket_id, v_student_id, v_current_status, v_current_status, NOW(),
            'Automated 48h SLA Cursor Escalation: Priority raised to HIGH.'
        );

        SET p_escalated_count = p_escalated_count + 1;
    END LOOP;
    CLOSE cur_overdue;
END$$

DELIMITER ;

