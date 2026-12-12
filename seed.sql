-- Team Task Board — Sample Seed Data
-- Run schema.sql first, then run this file to populate sample users, projects, and tasks.
-- Uses relative dates (CURDATE) so overdue tasks remain overdue regardless of when you run it.

USE team_task_board;

-- Sample users
INSERT IGNORE INTO users (id, firebase_uid, email) VALUES
  (1, 'seed-firebase-uid-amal',  'amal@example.com'),
  (2, 'seed-firebase-uid-kasun', 'kasun@example.com');

-- Sample projects
INSERT IGNORE INTO projects (id, owner_id, name, description) VALUES
  (1, 1, 'Website Redesign',    'Q1 marketing site refresh and responsive fixes'),
  (2, 1, 'Mobile API Rollout',  'Backend endpoints and authentication for the mobile app'),
  (3, 2, 'Internal Ops Portal', 'Admin tooling for onboarding and reporting');

-- Sample tasks (mix of To Do, In Progress, Done; upcoming and overdue due dates)
INSERT IGNORE INTO tasks (id, project_id, title, description, status, priority, due_date, assignee) VALUES
  (1, 1, 'Design landing page hero',
      'Create responsive hero banner and CTA section.',
      'Done', 'High', DATE_SUB(CURDATE(), INTERVAL 5 DAY), 'amal@example.com'),

  (2, 1, 'Fix mobile navigation menu',
      'Menu overlaps content on screens smaller than 400px.',
      'In Progress', 'High', DATE_SUB(CURDATE(), INTERVAL 2 DAY), 'dev1@example.com'),

  (3, 1, 'Optimize hero images',
      'Convert large PNG assets to compressed WebP.',
      'To Do', 'Medium', DATE_SUB(CURDATE(), INTERVAL 1 DAY), 'dev1@example.com'),

  (4, 1, 'Write accessibility audit checklist',
      'Check keyboard navigation and color contrast.',
      'To Do', 'Low', DATE_ADD(CURDATE(), INTERVAL 4 DAY), 'dev2@example.com'),

  (5, 2, 'Configure Firebase JWT verification',
      'Validate Bearer tokens against Firebase project issuer.',
      'Done', 'High', DATE_SUB(CURDATE(), INTERVAL 3 DAY), 'amal@example.com'),

  (6, 2, 'Add overdue tasks SQL report',
      'Single JOIN + GROUP BY query for manager summary.',
      'In Progress', 'High', DATE_SUB(CURDATE(), INTERVAL 4 DAY), 'dev2@example.com'),

  (7, 2, 'Document API endpoints in HTTP file',
      'Cover all project, task, and report routes.',
      'To Do', 'Medium', DATE_ADD(CURDATE(), INTERVAL 3 DAY), 'dev1@example.com'),

  (8, 3, 'Set up staging database backup',
      'Daily mysqldump cron job for staging MySQL.',
      'To Do', 'Medium', DATE_SUB(CURDATE(), INTERVAL 2 DAY), 'kasun@example.com');
