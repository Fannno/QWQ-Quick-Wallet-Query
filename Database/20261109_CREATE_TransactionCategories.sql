USE QWQ;
GO

/* 預設交易類別範本表 */
CREATE TABLE TransactionCategoryTemplates
(
    TemplateId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(30) NOT NULL,
    TransactionType NVARCHAR(10) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    SortOrder INT NOT NULL DEFAULT 0,

    CONSTRAINT CK_TransactionCategoryTemplates_Type
        CHECK (TransactionType IN ('Income', 'Expense')),

    CONSTRAINT UQ_TransactionCategoryTemplates
        UNIQUE (TransactionType, CategoryName)
);
GO

/* 使用者交易類別資料表 */
CREATE TABLE TransactionCategories
(
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    CategoryName NVARCHAR(30) NOT NULL,
    TransactionType NVARCHAR(10) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    SortOrder INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,

    CONSTRAINT FK_TransactionCategories_Users
        FOREIGN KEY (UserId)
        REFERENCES Users(UserId),

    CONSTRAINT CK_TransactionCategories_Type
        CHECK (TransactionType IN ('Income', 'Expense'))
);
GO

/* 同一使用者不能建立相同類型的重複類別 */
CREATE UNIQUE INDEX IX_TransactionCategories
ON TransactionCategories(UserId, TransactionType, CategoryName);
GO

/* 預設收入類別 */
INSERT INTO TransactionCategoryTemplates
    (CategoryName, TransactionType, SortOrder)
VALUES
    (N'薪資', 'Income', 1),
    (N'獎金', 'Income', 2),
    (N'生活費', 'Income', 3),
    (N'兼職收入', 'Income', 4),
    (N'投資收益', 'Income', 5),
    (N'其他收入', 'Income', 6);
GO

/* 預設支出類別 */
INSERT INTO TransactionCategoryTemplates
    (CategoryName, TransactionType, SortOrder)
VALUES
    (N'餐飲', 'Expense', 1),
    (N'交通', 'Expense', 2),
    (N'購物', 'Expense', 3),
    (N'娛樂', 'Expense', 4),
    (N'生活用品', 'Expense', 5),
    (N'房租／住宿', 'Expense', 6),
    (N'水電瓦斯', 'Expense', 7),
    (N'醫療', 'Expense', 8),
    (N'教育', 'Expense', 9),
    (N'其他支出', 'Expense', 10);
GO
