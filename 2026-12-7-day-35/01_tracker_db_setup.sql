-- Day 35 | 07-Dec-2026 | tracker_db setup (tables, sample data, view, trigger, procedures)
CREATE DATABASE IF NOT EXISTS tracker_db;
USE tracker_db;

CREATE TABLE IF NOT EXISTS users (
  user_id INT AUTO_INCREMENT PRIMARY KEY,
  full_name VARCHAR(100) NOT NULL,
  email VARCHAR(150) NOT NULL UNIQUE,
  password_hash VARCHAR(255) NOT NULL,
  role VARCHAR(20) NOT NULL DEFAULT 'User',
  created_at DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS projects (
  project_id INT AUTO_INCREMENT PRIMARY KEY,
  name VARCHAR(100) NOT NULL,
  owner_id INT NOT NULL,
  FOREIGN KEY (owner_id) REFERENCES users(user_id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS project_members (
  project_id INT NOT NULL,
  user_id INT NOT NULL,
  PRIMARY KEY (project_id, user_id),
  FOREIGN KEY (project_id) REFERENCES projects(project_id) ON DELETE CASCADE,
  FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS tasks (
  task_id INT AUTO_INCREMENT PRIMARY KEY,
  project_id INT NOT NULL,
  title VARCHAR(150) NOT NULL,
  assignee_id INT NULL,
  status VARCHAR(20) NOT NULL DEFAULT 'Open',
  due_date DATE NULL,
  FOREIGN KEY (project_id) REFERENCES projects(project_id) ON DELETE CASCADE,
  FOREIGN KEY (assignee_id) REFERENCES users(user_id) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS comments (
  comment_id INT AUTO_INCREMENT PRIMARY KEY,
  task_id INT NOT NULL,
  user_id INT NOT NULL,
  body TEXT NOT NULL,
  created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (task_id) REFERENCES tasks(task_id) ON DELETE CASCADE,
  FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS audit_log (
  log_id INT AUTO_INCREMENT PRIMARY KEY,
  task_id INT NOT NULL,
  old_status VARCHAR(20),
  new_status VARCHAR(20),
  changed_at DATETIME DEFAULT CURRENT_TIMESTAMP
);

INSERT IGNORE INTO users (user_id, full_name, email, password_hash, role) VALUES
 (1,'Ali Khan','ali@example.com','hash1','Admin'),
 (2,'Sara Ahmed','sara@example.com','hash2','User'),
 (3,'Usman Raza','usman@example.com','hash3','User');
INSERT IGNORE INTO projects (project_id, name, owner_id) VALUES (1,'Website',1),(2,'Mobile App',2);
INSERT IGNORE INTO project_members (project_id, user_id) VALUES (1,1),(1,2),(2,2),(2,3);
INSERT IGNORE INTO tasks (task_id, project_id, title, assignee_id, status, due_date) VALUES
 (1,1,'Design homepage',2,'Open','2026-12-15'),
 (2,1,'Build login page',3,'In Progress','2026-12-20'),
 (3,2,'Create API',2,'Open','2026-12-25'),
 (4,2,'Write tests',3,'Done','2026-12-10'),
 (5,1,'Deploy site',1,'Open','2026-12-30');
INSERT IGNORE INTO comments (comment_id, task_id, user_id, body) VALUES
 (1,1,1,'Please use Bootstrap'),(2,2,2,'Started work');

CREATE OR REPLACE VIEW vw_task_summary AS
SELECT t.task_id, t.title AS task, p.name AS project, u.full_name AS assignee, t.status
FROM tasks t
JOIN projects p ON p.project_id = t.project_id
LEFT JOIN users u ON u.user_id = t.assignee_id;

DROP TRIGGER IF EXISTS trg_task_status_log;
DELIMITER $$
CREATE TRIGGER trg_task_status_log AFTER UPDATE ON tasks
FOR EACH ROW
BEGIN
  IF OLD.status <> NEW.status THEN
    INSERT INTO audit_log (task_id, old_status, new_status)
    VALUES (OLD.task_id, OLD.status, NEW.status);
  END IF;
END$$
DELIMITER ;

DROP PROCEDURE IF EXISTS sp_create_task;
DROP PROCEDURE IF EXISTS sp_get_tasks_by_user;
DELIMITER $$
CREATE PROCEDURE sp_create_task(IN p_project_id INT, IN p_title VARCHAR(150), IN p_assignee_id INT)
BEGIN
  INSERT INTO tasks (project_id, title, assignee_id) VALUES (p_project_id, p_title, p_assignee_id);
END$$
CREATE PROCEDURE sp_get_tasks_by_user(IN p_user_id INT)
BEGIN
  SELECT * FROM tasks WHERE assignee_id = p_user_id;
END$$
DELIMITER ;
