CREATE PROCEDURE [dbo].[GetAllProducts]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [ProductId], [ProductName], [Category], [Quantity], [Price]
    FROM [dbo].[Product]
    ORDER BY [ProductId];
END;
