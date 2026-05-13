CREATE PROCEDURE [dbo].[UpdateProduct]
    @ProductId   INT,
    @ProductName NVARCHAR(100),
    @Category    NVARCHAR(100),
    @Quantity    INT,
    @Price       DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Product]
    SET [ProductName] = @ProductName,
        [Category]    = @Category,
        [Quantity]    = @Quantity,
        [Price]       = @Price
    WHERE [ProductId] = @ProductId;
END;
