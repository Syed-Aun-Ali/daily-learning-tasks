-- STEP 1: Check Query Execution Plan BEFORE Adding Composite Indexes
-- (Note: Look at 'rows' and 'Extra' -> Using where; Using filesort)
EXPLAIN
SELECT id, title, priority, due_date
FROM tasks
WHERE project_id = 1
  AND status = 'In Progress'
  AND due_date >= '2026-11-01'
ORDER BY due_date ASC;

-- STEP 2: Create Composite Indexes on Foreign Keys & Frequent Search/Sort Columns
CREATE INDEX idx_tasks_project_status_due 
ON tasks (project_id, status, due_date);

CREATE INDEX idx_tasks_assignee_status 
ON tasks (assigned_to, status);

CREATE INDEX idx_comments_task_created 
ON comments (task_id, created_at);

CREATE INDEX idx_users_status_city 
ON users (status, city);

-- STEP 3: Verify All Created Indexes on Tasks Table
SHOW INDEX FROM tasks;

-- STEP 4: Check Query Execution Plan AFTER Adding Composite Indexes
-- (Result: 'key' switches to idx_tasks_project_status_due, 'rows' drops from 10 to 2, and 'Using filesort' is eliminated)
EXPLAIN
SELECT id, title, priority, due_date
FROM tasks
WHERE project_id = 1
  AND status = 'In Progress'
  AND due_date >= '2026-11-01'
ORDER BY due_date ASC;