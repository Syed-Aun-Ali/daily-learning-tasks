-- Day 35 | 07-Dec-2026 | Security: limited app user + SQL injection demo
-- Run 01_tracker_db_setup.sql first.
USE tracker_db;

-- PART 1: limited app user (least privilege)
DROP USER IF EXISTS 'tracker_app'@'localhost';
CREATE USER 'tracker_app'@'localhost' IDENTIFIED BY 'ChangeMe_Str0ng#2026';

GRANT SELECT, INSERT, UPDATE, DELETE ON tracker_db.users           TO 'tracker_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON tracker_db.projects        TO 'tracker_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON tracker_db.project_members TO 'tracker_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON tracker_db.tasks           TO 'tracker_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON tracker_db.comments        TO 'tracker_app'@'localhost';
GRANT SELECT ON tracker_db.audit_log       TO 'tracker_app'@'localhost';
GRANT SELECT ON tracker_db.vw_task_summary TO 'tracker_app'@'localhost';
GRANT EXECUTE ON PROCEDURE tracker_db.sp_create_task       TO 'tracker_app'@'localhost';
GRANT EXECUTE ON PROCEDURE tracker_db.sp_get_tasks_by_user TO 'tracker_app'@'localhost';
FLUSH PRIVILEGES;
SHOW GRANTS FOR 'tracker_app'@'localhost';

-- PART 2: SQL injection demo (the BAD query)
SET @evil = "' OR '1'='1";
SET @bad_sql = CONCAT("SELECT user_id, email FROM tracker_db.users WHERE email = '", @evil, "'");
SELECT @bad_sql AS bad_query;   -- WHERE is always true -> returns every user

-- PART 3: parameterized query (the FIX)
SET @email = "' OR '1'='1";
PREPARE stmt FROM 'SELECT user_id, email FROM tracker_db.users WHERE email = ?';
EXECUTE stmt USING @email;      -- 0 rows: input is only data
DEALLOCATE PREPARE stmt;

SET @email = 'ali@example.com';
PREPARE stmt FROM 'SELECT user_id, email FROM tracker_db.users WHERE email = ?';
EXECUTE stmt USING @email;      -- 1 row
DEALLOCATE PREPARE stmt;
