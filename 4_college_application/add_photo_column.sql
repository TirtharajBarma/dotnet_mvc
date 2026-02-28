-- Add photo column to store student images
-- Run this SQL in your database

USE Learning;
GO

ALTER TABLE [college master]
ADD photo NVARCHAR(255) NULL;
GO

-- Verify
SELECT TOP 1 * FROM [college master];
GO
