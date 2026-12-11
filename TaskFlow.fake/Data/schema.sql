PRAGMA foreign_keys = ON;
CREATE TABLE IF NOT EXISTS accounts (
 id INTEGER PRIMARY KEY AUTOINCREMENT,
 username TEXT NOT NULL UNIQUE COLLATE NOCASE,
 full_name TEXT NOT NULL,
 password_hash TEXT NOT NULL,
 role TEXT NOT NULL CHECK(role IN ('ADMIN','MEMBER')),
 active INTEGER NOT NULL DEFAULT 1 CHECK(active IN (0,1))
);
CREATE TABLE IF NOT EXISTS projects (
 id INTEGER PRIMARY KEY AUTOINCREMENT,
 name TEXT NOT NULL UNIQUE COLLATE NOCASE,
 description TEXT NOT NULL DEFAULT '',
 status TEXT NOT NULL CHECK(status IN ('Đang hoạt động','Tạm dừng','Hoàn thành'))
);
CREATE TABLE IF NOT EXISTS tasks (
 id INTEGER PRIMARY KEY AUTOINCREMENT,
 title TEXT NOT NULL,
 description TEXT NOT NULL DEFAULT '',
 project_id INTEGER NOT NULL REFERENCES projects(id) ON DELETE RESTRICT,
 assignee_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE RESTRICT,
 priority TEXT NOT NULL CHECK(priority IN ('Thấp','Trung bình','Cao','Khẩn cấp')),
 status TEXT NOT NULL CHECK(status IN ('Chưa bắt đầu','Đang thực hiện','Hoàn thành')),
 start_date TEXT NOT NULL,
 due_date TEXT NOT NULL CHECK(due_date >= start_date)
);
CREATE INDEX IF NOT EXISTS ix_tasks_assignee ON tasks(assignee_id);
CREATE INDEX IF NOT EXISTS ix_tasks_project ON tasks(project_id);
