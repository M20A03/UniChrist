-- Apply only to the configured existing UniChrist database, after backing it up.
-- Additive migration: no table drops or seed records.
CREATE TABLE IF NOT EXISTS leave_requests (
    request_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    student_id INT NOT NULL,
    form_type VARCHAR(10) NOT NULL,
    absence_date DATE NOT NULL,
    reason VARCHAR(500) NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'PENDING',
    created_at DATETIME(6) NOT NULL,
    reviewed_by_user_id INT NULL,
    reviewed_at DATETIME(6) NULL,
    review_note VARCHAR(500) NULL,
    INDEX ix_leave_student_created (student_id, created_at),
    INDEX ix_leave_status_created (status, created_at),
    CONSTRAINT fk_leave_student FOREIGN KEY (student_id) REFERENCES students(student_id) ON DELETE RESTRICT,
    CONSTRAINT fk_leave_reviewer FOREIGN KEY (reviewed_by_user_id) REFERENCES users(user_id) ON DELETE RESTRICT,
    CONSTRAINT ck_leave_type CHECK (form_type IN ('YELLOW','BLUE')),
    CONSTRAINT ck_leave_status CHECK (status IN ('PENDING','APPROVED','REJECTED'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
