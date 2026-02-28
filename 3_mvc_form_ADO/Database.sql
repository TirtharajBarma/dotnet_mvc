-- Use your existing database
USE [adu .net];
GO

-- Create Students Table
CREATE TABLE Students (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Course NVARCHAR(100) NOT NULL,
    Age INT NOT NULL
);
GO

-- Insert Sample Data
INSERT INTO Students (Name, Email, Course, Age) VALUES 
('John Doe', 'john@example.com', 'Computer Science', 21),
('Jane Smith', 'jane@example.com', 'Information Technology', 22),
('Mike Johnson', 'mike@example.com', 'Software Engineering', 20);
GO

-- View Data
SELECT * FROM Students;
GO
