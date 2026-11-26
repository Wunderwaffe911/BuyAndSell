CREATE DATABASE BuyAndSellDb;
GO

USE BuyAndSellDb;
GO

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT 'User',
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Items (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(150) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Platform NVARCHAR(50) NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    ImageUrl NVARCHAR(300) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UserId INT NOT NULL,
    CONSTRAINT FK_Items_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

CREATE TABLE ContactMessages (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

INSERT INTO Users (Name, Email, PasswordHash, Role)
VALUES (N'Admin BuySell', 'admin@buysell.ru', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Admin');

INSERT INTO Items (Title, Category, Platform, Price, Description, ImageUrl, UserId)
VALUES
(N'Grand Theft Auto V: Premium Edition', N'Ключи', N'Steam', 1290.00, N'Лицензионный ключ активации для Steam. Моментальная доставка после оплаты.', 'https://placehold.co/600x400/1a1a2e/00ff88?text=GTA+V', 1),
(N'Red Dead Redemption 2', N'Ключи', N'Rockstar', 1850.00, N'Полная версия игры для Rockstar Games Launcher. Регион: Global.', 'https://placehold.co/600x400/1a1a2e/ff4d4d?text=RDR+2', 1),
(N'Discord Nitro Full 1 месяц', N'Подписки', N'Discord', 399.00, N'Официальная активация подписки Discord Nitro на ваш аккаунт.', 'https://placehold.co/600x400/1a1a2e/5865f2?text=Discord+Nitro', 1),
(N'Telegram Premium 3 месяца', N'Подписки', N'Telegram', 890.00, N'Подарочная подписка Telegram Premium без входа в аккаунт.', 'https://placehold.co/600x400/1a1a2e/29b6f6?text=TG+Premium', 1),
(N'PlayStation Plus Deluxe 12 мес.', N'Подписки', N'PlayStation', 5490.00, N'Подписка на турецкий аккаунт с полным каталогом игр.', 'https://placehold.co/600x400/1a1a2e/0070d1?text=PS+Plus', 1);