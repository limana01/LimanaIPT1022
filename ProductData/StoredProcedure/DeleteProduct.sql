CREATE PROCEDURE [dbo].[DeleteProduct]
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[Product]
    WHERE [ProductId] = @ProductId;
END;
