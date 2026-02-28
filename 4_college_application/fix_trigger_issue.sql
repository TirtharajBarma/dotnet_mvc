-- Check what's blocking the UPDATE
USE Learning;
GO

-- 1. Check if grade is a computed column
SELECT 
    c.name AS ColumnName,
    c.is_computed,
    cc.definition AS Formula
FROM sys.columns c
LEFT JOIN sys.computed_columns cc ON c.object_id = cc.object_id AND c.column_id = cc.column_id
WHERE c.object_id = OBJECT_ID('[college master]')
    AND c.name = 'grade';
GO

-- 2. List all triggers on the table
SELECT 
    name AS TriggerName,
    OBJECT_DEFINITION(object_id) AS TriggerCode
FROM sys.triggers
WHERE parent_id = OBJECT_ID('[college master]');
GO

-- 3. SOLUTION OPTIONS:

-- Option A: If grade is a computed column, drop and recreate as regular column
-- ALTER TABLE [college master] DROP COLUMN grade;
-- ALTER TABLE [college master] ADD grade NVARCHAR(50) NULL;

-- Option B: Disable trigger temporarily (run this, then test update, then enable)
-- DISABLE TRIGGER ALL ON [college master];
-- (test your update)
-- ENABLE TRIGGER ALL ON [college master];

-- Option C: Drop problematic trigger (if it exists)
-- DROP TRIGGER IF EXISTS [TriggerName];
