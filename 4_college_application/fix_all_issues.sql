USE Learning;
GO

-- Step 1: Disable all triggers (prevents blocking)
DISABLE TRIGGER ALL ON [college master];
GO

-- Step 2: Check if grade is a computed column and drop it
IF EXISTS (
    SELECT 1 FROM sys.computed_columns 
    WHERE object_id = OBJECT_ID('[college master]') 
    AND name = 'grade'
)
BEGIN
    ALTER TABLE [college master] DROP COLUMN grade;
    PRINT 'Computed grade column dropped';
END
GO

-- Step 3: Add grade as regular column (if not exists)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID('[college master]') 
    AND name = 'grade'
)
BEGIN
    ALTER TABLE [college master] ADD grade NVARCHAR(50) NULL;
    PRINT 'Grade column added as regular column';
END
GO

-- Step 4: Add photo column (if not exists)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID('[college master]') 
    AND name = 'photo'
)
BEGIN
    ALTER TABLE [college master] ADD photo NVARCHAR(255) NULL;
    PRINT 'Photo column added';
END
GO

-- Step 5: Recalculate all grades based on marks
UPDATE [college master]
SET grade = CASE 
    WHEN m1 < 35 OR m2 < 35 OR m3 < 35 OR m4 < 35 THEN 'Fail'
    WHEN (m1+m2+m3+m4) >= 240 AND m1 >= 50 AND m2 >= 50 AND m3 >= 50 AND m4 >= 50 THEN 'First'
    WHEN (m1+m2+m3+m4) >= 192 THEN 'Second'
    ELSE 'Fail'
END;
GO

PRINT 'All grades recalculated successfully';
GO

-- Step 6: Verify the changes
SELECT TOP 5 id, name, m1, m2, m3, m4, grade, photo
FROM [college master];
GO

PRINT 'Fix completed! Triggers are disabled. Grade is now a regular column.';
