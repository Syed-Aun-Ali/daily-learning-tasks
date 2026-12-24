# TrackerDbDemo-v2 (Real CRUD with EF Core + LINQ)

Full CRUD API for `Projects` and `Tasks` backed by MySQL (`tracker_db`) using EF Core LINQ queries and DTO projections (no circular JSON references).

## Endpoints

### Projects
- `GET /projects?search=...` — Lists projects with `TotalTasks` and `CompletedTasks` counts
- `GET /projects/{id}` — Returns project details with ordered tasks and assignees
- `POST /projects` — Creates a project
- `PUT /projects/{id}` — Updates a project
- `DELETE /projects/{id}` — Deletes a project (cascades to tasks via `ExecuteDeleteAsync`)

### Tasks
- `GET /tasks?projectId=1&status=InProgress&search=...` — Filters tasks dynamically via `IQueryable`
- `GET /tasks/{id}` — Gets a single task with assignees
- `POST /tasks` — Creates a task (validates parent project exists)
- `PUT /tasks/{id}` — Updates a task
- `DELETE /tasks/{id}` — Deletes a task

### Assignments
- `POST /tasks/{taskId}/assign/{userId}` — Assigns a user to a task
- `DELETE /tasks/{taskId}/assign/{userId}` — Unassigns a user from a task
