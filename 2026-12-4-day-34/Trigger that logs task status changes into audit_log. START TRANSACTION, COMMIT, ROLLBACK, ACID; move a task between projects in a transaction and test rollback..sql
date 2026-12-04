

-- Step 1: Create Audit Log Table
DROP TABLE IF EXISTS audit_log;

CREATE TABLE audit_log (
    id INT AUTO_INCREMENT PRIMARY KEY,
    table_name VARCHAR(50) NOT NULL,
    record_id INT NOT NULL,
    action_type VARCHAR(20) NOT NULL,
    old_status VARCHAR(50),
    new_status VARCHAR(50),
    changed_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Step 2: Create AFTER UPDATE Trigger on tasks table
DROP TRIGGER IF EXISTS trg_tasks_status_audit;

DELIMITER //

CREATE TRIGGER trg_tasks_status_audit
AFTER UPDATE ON tasks
FOR EACH ROW
BEGIN
    -- Only log a record if the task's status actually changed
    IF OLD.status <> NEW.status THEN
        INSERT INTO audit_log (table_name, record_id, action_type, old_status, new_status)
        VALUES ('tasks', NEW.id, 'STATUS_UPDATE', OLD.status, NEW.status);
    END IF;
END //

DELIMITER ;

-- Step 3: Test the Trigger by updating a task's status
UPDATE tasks 
SET status = 'Done' 
WHERE id = 3;

-- Verify the automatic entry in audit_log
SELECT * FROM audit_log;




-- Scenario A: Move Task ID 4 from Project 1 to Project 2 and Add a Comment (COMMIT)
START TRANSACTION;

    -- 1. Move task to Project 2
    UPDATE tasks 
    SET project_id = 2 
    WHERE id = 4;

    -- 2. Log a comment explaining the transfer
    INSERT INTO comments (task_id, user_id, body)
    VALUES (4, 1, 'Moved task from Client Portal Redesign to Educational Video Series.');

COMMIT;

-- Verify Task 4 now belongs to Project 2
SELECT id, title, project_id FROM tasks WHERE id = 4;


-- Scenario B: Test ROLLBACK (Undo Changes Safely)
START TRANSACTION;

    -- 1. Attempt to move Task ID 5 to Project 3
    UPDATE tasks 
    SET project_id = 3 
    WHERE id = 5;

    -- 2. Add a temporary comment
    INSERT INTO comments (task_id, user_id, body)
    VALUES (5, 1, 'Testing task transfer before rollback.');

    -- Preview uncommitted state inside transaction (shows project_id = 3)
    SELECT id, title, project_id FROM tasks WHERE id = 5;

-- Cancel everything done since START TRANSACTION
ROLLBACK;

-- Verify Task 5 is still safely in Project 1 and the test comment was NOT saved
SELECT id, title, project_id FROM tasks WHERE id = 5;
SELECT * FROM comments WHERE task_id = 5 ORDER BY id DESC LIMIT 2;