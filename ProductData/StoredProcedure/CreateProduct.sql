CREATE PROCEDURE [dbo].[CreateProduct]
    @ProductName NVARCHAR(100),
    @Category    NVARCHAR(100),
    @Quantity    INT,
    @Price       DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO [dbo].[Product] ([ProductName], [Category], [Quantity], [Price])
    VALUES (@ProductName, @Category, @Quantity, @Price);
END;
