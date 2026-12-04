-- ============================================================================
-- 8. STORED PROCEDURES (IN / OUT PARAMETERS) & STORED FUNCTIONS
-- ============================================================================

-- Drop existing procedures and function if they already exist
DROP PROCEDURE IF EXISTS sp_create_task;
DROP PROCEDURE IF EXISTS sp_get_tasks_by_user;
DROP FUNCTION IF EXISTS fn_get_user_task_count;

DELIMITER //

-- ----------------------------------------------------------------------------
-- PROCEDURE 1: sp_create_task (Uses IN parameters + OUT parameter for new ID)
-- ----------------------------------------------------------------------------
CREATE PROCEDURE sp_create_task (
    IN p_project_id INT,
    IN p_assigned_to INT,
    IN p_title VARCHAR(200),
    IN p_priority ENUM('Low', 'Medium', 'High'),
    IN p_due_date DATE,
    OUT p_new_task_id INT
)
BEGIN
    INSERT INTO tasks (project_id, assigned_to, title, priority, status, due_date)
    VALUES (p_project_id, p_assigned_to, p_title, COALESCE(p_priority, 'Medium'), 'Todo', p_due_date);

    -- Return the auto-generated ID of the newly created task
    SET p_new_task_id = LAST_INSERT_ID();
END //

-- ----------------------------------------------------------------------------
-- PROCEDURE 2: sp_get_tasks_by_user (Uses IN parameter + OUT total count)
-- ----------------------------------------------------------------------------
CREATE PROCEDURE sp_get_tasks_by_user (
    IN p_user_id INT,
    OUT p_total_tasks INT
)
BEGIN
    -- 1. Set OUT parameter with the user's total assigned task count
    SELECT COUNT(*) INTO p_total_tasks
    FROM tasks
    WHERE assigned_to = p_user_id;

    -- 2. Return the full list of tasks for that user
    SELECT 
        t.id AS task_id,
        t.title AS task_title,
        p.title AS project_title,
        t.priority,
        t.status,
        t.due_date
    FROM tasks t
    INNER JOIN projects p ON t.project_id = p.id
    WHERE t.assigned_to = p_user_id
    ORDER BY t.due_date ASC;
END //

-- ----------------------------------------------------------------------------
-- STORED FUNCTION: fn_get_user_task_count (Returns single scalar value)
-- ----------------------------------------------------------------------------
CREATE FUNCTION fn_get_user_task_count(p_user_id INT)
RETURNS INT
DETERMINISTIC
READS SQL DATA
BEGIN
    DECLARE v_count INT DEFAULT 0;

    SELECT COUNT(*) INTO v_count
    FROM tasks
    WHERE assigned_to = p_user_id;

    RETURN v_count;
END //

DELIMITER ;

-- ============================================================================
-- 9. TEST CALLS FOR STORED PROCEDURES & FUNCTION
-- ============================================================================

-- Test 1: Call sp_create_task and read the OUT parameter (@created_id)
CALL sp_create_task(1, 2, 'Implement password reset email flow', 'High', '2026-12-15', @created_id);
SELECT @created_id AS newly_created_task_id;

-- Test 2: Call sp_get_tasks_by_user for User ID 2 (Aun Raza) and read OUT count
CALL sp_get_tasks_by_user(2, @user_task_total);
SELECT @user_task_total AS total_tasks_for_user;

-- Test 3: Use the Stored Function directly inside a SELECT query
SELECT 
    id AS user_id,
    full_name,
    role,
    fn_get_user_task_count(id) AS assigned_task_count
FROM users
ORDER BY assigned_task_count DESC;