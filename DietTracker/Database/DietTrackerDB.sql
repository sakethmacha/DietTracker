CREATE DATABASE DietTrackerDB;
GO
USE DietTrackerDB;
GO

CREATE TABLE dbo.Users
(
    UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    UserName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(256) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT(1),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT(SYSUTCDATETIME())
);
GO
CREATE UNIQUE INDEX UX_Users_Email ON dbo.Users(Email);
GO

CREATE TABLE dbo.FoodItems
(
    FoodId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FoodItems PRIMARY KEY,
    ApiFoodId NVARCHAR(50) NOT NULL,
    FoodName NVARCHAR(300) NOT NULL,
    CaloriesPer100g DECIMAL(10,2) NOT NULL,
    ProteinPer100g DECIMAL(10,2) NOT NULL,
    CarbsPer100g DECIMAL(10,2) NOT NULL,
    FatPer100g DECIMAL(10,2) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_FoodItems_CreatedAt DEFAULT(SYSUTCDATETIME()),
    CONSTRAINT UQ_FoodItems_ApiFoodId UNIQUE(ApiFoodId)
);
GO

CREATE TABLE dbo.MealEntries
(
    MealEntryId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MealEntries PRIMARY KEY,
    UserId INT NOT NULL,
    MealDate DATE NOT NULL,
    MealType NVARCHAR(20) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_MealEntries_CreatedAt DEFAULT(SYSUTCDATETIME()),
    CONSTRAINT FK_MealEntries_Users FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_MealEntries_MealType CHECK(MealType IN ('Breakfast','Lunch','Snacks','Dinner')),
    CONSTRAINT UQ_MealEntries_User_Date_Type UNIQUE(UserId, MealDate, MealType)
);
GO

CREATE TABLE dbo.FoodEntries
(
    EntryId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FoodEntries PRIMARY KEY,
    MealEntryId BIGINT NOT NULL,
    FoodId INT NOT NULL,
    QuantityInGrams DECIMAL(10,2) NOT NULL,
    Calories DECIMAL(10,2) NOT NULL,
    Protein DECIMAL(10,2) NOT NULL,
    Carbs DECIMAL(10,2) NOT NULL,
    Fat DECIMAL(10,2) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_FoodEntries_CreatedAt DEFAULT(SYSUTCDATETIME()),
    CONSTRAINT FK_FoodEntries_MealEntries FOREIGN KEY(MealEntryId) REFERENCES dbo.MealEntries(MealEntryId),
    CONSTRAINT FK_FoodEntries_FoodItems FOREIGN KEY(FoodId) REFERENCES dbo.FoodItems(FoodId),
    CONSTRAINT CK_FoodEntries_Quantity CHECK(QuantityInGrams > 0)
);
GO

CREATE INDEX IX_MealEntries_User_MealDate ON dbo.MealEntries(UserId, MealDate);
CREATE INDEX IX_FoodEntries_MealEntryId ON dbo.FoodEntries(MealEntryId);
GO
