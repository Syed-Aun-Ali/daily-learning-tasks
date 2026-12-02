-- ============================================================================
-- 7. SQL VIEWS: CREATE & QUERY vw_task_summary
-- ============================================================================

-- STEP 1: Drop View if it already exists
DROP VIEW IF EXISTS vw_task_summary;

-- STEP 2: Create View combining Tasks, Projects, and Users
CREATE VIEW vw_task_summary AS
SELECT 
    t.id AS task_id,
    t.title AS task,
    p.title AS project,
    COALESCE(u.full_name, 'Unassigned') AS assignee,
    t.status AS status,
    t.priority AS priority,
    t.due_date AS due_date
FROM tasks t
INNER JOIN projects p ON t.project_id = p.id
LEFT JOIN users u ON t.assigned_to = u.id;

-- STEP 3: Query the View (All Tasks Summary)
SELECT task, project, assignee, status
FROM vw_task_summary
ORDER BY project ASC, task_id ASC;

-- STEP 4: Filter the View (Example: Only Open/In-Progress Tasks)
SELECT task, project, assignee, status
FROM vw_task_summary
WHERE status IN ('Todo', 'In Progress', 'Review')
ORDER BY due_date ASC;