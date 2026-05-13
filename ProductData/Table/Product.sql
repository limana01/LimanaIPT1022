CREATE TABLE [dbo].[Product] (
    [ProductId]   INT            IDENTITY(1,1) NOT NULL,
    [ProductName] NVARCHAR(100)  NOT NULL,
    [Category]    NVARCHAR(100)  NOT NULL,
    [Quantity]    INT            NOT NULL,
    [Price]       DECIMAL(18, 2) NOT NULL,
    CONSTRAINT [PK_Product] PRIMARY KEY ([ProductId])
);
