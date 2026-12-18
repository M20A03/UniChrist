CREATE TABLE IF NOT EXISTS phase3_notifications (
    Id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    Kind VARCHAR(32) NOT NULL,
    Message VARCHAR(160) NOT NULL,
    Path VARCHAR(120) NOT NULL,
    DedupKey VARCHAR(120) NULL,
    CreatedAt DATETIME(6) NOT NULL,
    ReadAt DATETIME(6) NULL,
    KEY ix_notification_unread (UserId,ReadAt,Id),
    KEY ix_notification_history (UserId,Id),
    UNIQUE KEY uq_notification_dedup (UserId,DedupKey),
    FOREIGN KEY (UserId) REFERENCES users(user_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS phase3_parking_reservations (
 Id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
 StudentId INT NOT NULL,
 SlotId INT NOT NULL,
 VehicleRegistration VARCHAR(30) NOT NULL,
 StartUtc DATETIME(6) NOT NULL,
 Active INT NULL,
 CreatedAt DATETIME(6) NOT NULL,
 CancelledAt DATETIME(6) NULL,
 UNIQUE KEY uq_res_slot (SlotId,StartUtc,Active),
 UNIQUE KEY uq_res_student (StudentId,StartUtc,Active),
 UNIQUE KEY uq_res_vehicle (VehicleRegistration,StartUtc,Active),
 FOREIGN KEY (StudentId) REFERENCES students(student_id),
 FOREIGN KEY (SlotId) REFERENCES parking_slots(slot_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS phase3_cafeteria_checkouts (
 Id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
 UserId INT NOT NULL,
 RequestKey VARCHAR(32) NOT NULL,
 OrderId INT NOT NULL,
 UNIQUE KEY uq_checkout_request (UserId,RequestKey),
 FOREIGN KEY (UserId) REFERENCES users(user_id),
 FOREIGN KEY (OrderId) REFERENCES cafeteria_orders(order_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS phase3_cafeteria_photos (
 ItemId INT NOT NULL PRIMARY KEY,
 MimeType VARCHAR(32) NOT NULL,
 Bytes MEDIUMBLOB NOT NULL,
 FOREIGN KEY (ItemId) REFERENCES cafeteria_items(item_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS phase3_class_notices (
 Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
 ScheduleId INT NOT NULL,
 AuthorId INT NOT NULL,
 DeptId INT NOT NULL,
 Section VARCHAR(20) NOT NULL,
 CourseCode VARCHAR(30) NOT NULL,
 NoticeKey VARCHAR(64) NOT NULL,
 RequestKey VARCHAR(64) NOT NULL UNIQUE,
 Title VARCHAR(120) NOT NULL,
 Body VARCHAR(1500) NOT NULL,
 Version INT NOT NULL,
 UpdatedAt DATETIME(6) NOT NULL,
 Withdrawn TINYINT(1) NOT NULL,
 UNIQUE KEY uq_class_notice_key (NoticeKey),
 KEY ix_class_audience (DeptId,Section,Withdrawn,UpdatedAt),
 KEY ix_class_author (AuthorId,UpdatedAt),
 FOREIGN KEY (ScheduleId) REFERENCES faculty_timetables(schedule_id),
 FOREIGN KEY (AuthorId) REFERENCES users(user_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
