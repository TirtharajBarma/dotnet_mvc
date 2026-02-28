-- Create Students table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Students')
BEGIN
    CREATE TABLE Students (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        Course NVARCHAR(100) NOT NULL,
        Age INT NOT NULL
    );
    
    PRINT 'Students table created successfully';
END
ELSE
BEGIN
    PRINT 'Students table already exists';
END
GO
