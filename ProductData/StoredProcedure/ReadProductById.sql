CREATE PROCEDURE [dbo].[ReadProductById]
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [ProductId], [ProductName], [Category], [Quantity], [Price]
    FROM [dbo].[Product]
    WHERE [ProductId] = @ProductId;
END;
