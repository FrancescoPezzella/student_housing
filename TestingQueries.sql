USE dbi549842_housing

CREATE TABLE [User](
UserId INT PRIMARY KEY IDENTITY(1,1),
FirstName VARCHAR(50) NOT NULL,
LastName VARCHAR(50) NOT NULL,
Username VARCHAR(50) NOT NULL,
Email VARCHAR(50) NOT NULL,
[Password] VARCHAR(50) NOT NULL,
DateOfBirth DATETIME NOT NULL
)

SELECT * FROM [User]

ALTER TABLE [User]
ALTER COLUMN Password VARCHAR(255) NOT NULL;

TRUNCATE TABLE [User]

CREATE TABLE Announcement(
AnnouncementId INT PRIMARY KEY IDENTITY(1,1),
[Type] INT NOT NULL,
[Description] VARCHAR(MAX) NOT NULL,
[Date] VARCHAR(50) NOT NULL,
UserId INT FOREIGN KEY REFERENCES [User](UserId)
)

DROP TABLE Announcement

CREATE TABLE Complaint(
ComplaintId INT PRIMARY KEY IDENTITY(1,1),
Complaint VARCHAR(MAX) NOT NULL,
AccusedName VARCHAR(50) NOT NULL,
UserId INT FOREIGN KEY REFERENCES [User](UserId)
)

TRUNCATE TABLE Announcement

SELECT * FROM Complaint

SELECT * FROM Announcement

UPDATE Announcement SET IsCompleted = 0 WHERE AnnouncementId = 24

SELECT ComplaintId, Complaint, AccusedName, Username,Complaint.UserId
FROM Complaint 
INNER JOIN [User] 
ON Complaint.UserId = [User].UserId

INSERT INTO Complaint (Complaint, AccusedName, UserId) VALUES ('Testing the complaints', 'Ivelin', NULL)

SELECT 
    ComplaintId, 
    Complaint, 
    AccusedName, 
    ISNULL(Username, 'Anonymous') AS Username, 
    ISNULL(Complaint.UserId, 0) AS UserId
FROM 
    Complaint
LEFT JOIN 
    [User] 
ON 
    Complaint.UserId = [User].UserId;

ALTER TABLE Announcement
ADD IsCompleted BIT NOT NULL DEFAULT 0;

SELECT AnnouncementId, [Type], [Description], [Date], UserId 
FROM Announcement 
WHERE UserId = 1 AND [Date] =  AND ([Type] = 0 OR [Type] = 3) AND IsCompleted = 0