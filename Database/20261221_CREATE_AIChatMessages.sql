USE QWQ

CREATE TABLE AIChatMessages
(
    MessageId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_AIChatMessages_CreatedAt
        DEFAULT SYSDATETIME(),

    CONSTRAINT FK_AIChatMessages_Users
        FOREIGN KEY (UserId)
        REFERENCES Users(UserId)
        ON DELETE CASCADE,

    CONSTRAINT CK_AIChatMessages_Role
        CHECK (Role IN ('User', 'Assistant'))
);
GO

-- 加速使用者聊天紀錄的時間排序與搜尋
CREATE INDEX IX_AIChatMessages_UserId_CreatedAt
ON AIChatMessages(UserId, CreatedAt DESC);
GO
