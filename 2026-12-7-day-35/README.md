# Day 35 - Security + Backup (07-Dec-2026)

**Phase 2 - Database (MySQL)** | Deliverable: Finished tracker database

## What I did
- Created a limited app user `tracker_app` with GRANT (no DROP/ALTER, no root)
- Backed up `tracker_db` with MySQL Workbench Data Export (`tracker_db_backup.sql`) and tested the restore
- Learned SQL injection and fixed it with parameterized (prepared) queries

## Files
| File | Purpose |
|------|---------|
| `01_tracker_db_setup.sql` | Tables, sample data, view, trigger, stored procedures |
| `02_security_and_injection.sql` | App user + GRANTs, injection demo, prepared statements |
| `tracker_db_backup.sql` | Full backup exported from Workbench |

## Key rules
1. The app connects as `tracker_app`, never root
2. Give only the privileges needed (least privilege)
3. Always use parameters, never join user input into SQL
4. Take regular backups and test the restore
