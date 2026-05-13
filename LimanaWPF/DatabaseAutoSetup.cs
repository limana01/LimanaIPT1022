using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Framework
{
    public class DatabaseAutoSetup
    {
        private readonly IConfiguration _configuration;

        public DatabaseAutoSetup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task EnsureDatabaseSetupAsync()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            var builder = new SqlConnectionStringBuilder(connectionString);
            var databaseName = builder.InitialCatalog;
            var masterConnectionString = connectionString.Replace($"Initial Catalog={databaseName}", "Initial Catalog=master");

            try
            {
                await CreateDatabaseIfNotExistsAsync(masterConnectionString, databaseName);
                await CreateTableIfNotExistsAsync(connectionString);
                await CreateStoredProceduresAsync(connectionString);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Database auto-setup failed: {ex.Message}", ex);
            }
        }

        private async Task CreateDatabaseIfNotExistsAsync(string masterConnectionString, string databaseName)
        {
            using var connection = new SqlConnection(masterConnectionString);
            await connection.OpenAsync();

            using var checkCmd = new SqlCommand($"SELECT database_id FROM sys.databases WHERE name = '{databaseName}'", connection);
            var result = await checkCmd.ExecuteScalarAsync();

            if (result == null)
            {
                using var createCmd = new SqlCommand($"CREATE DATABASE [{databaseName}]", connection);
                await createCmd.ExecuteNonQueryAsync();
            }
        }

        private async Task CreateTableIfNotExistsAsync(string connectionString)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            // Check if table has the correct columns, if not drop and recreate
            var sql = @"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Product')
                BEGIN
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Product') AND name = 'ProductName')
                    BEGIN
                        DROP TABLE [dbo].[Product];
                    END
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Product')
                BEGIN
                    CREATE TABLE [dbo].[Product]
                    (
                        [ProductId]   INT            IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [ProductName] NVARCHAR(100)  NOT NULL,
                        [Category]    NVARCHAR(100)  NOT NULL,
                        [Quantity]    INT            NOT NULL,
                        [Price]       DECIMAL(18, 2) NOT NULL
                    );
                END";

            using var command = new SqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }

        private async Task CreateStoredProceduresAsync(string connectionString)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            var procedures = new[]
            {
                "IF OBJECT_ID('[dbo].[CreateProduct]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[CreateProduct];",
                @"CREATE PROCEDURE [dbo].[CreateProduct]
                    @ProductName NVARCHAR(100),
                    @Category    NVARCHAR(100),
                    @Quantity    INT,
                    @Price       DECIMAL(18, 2)
                AS
                BEGIN
                    INSERT INTO [dbo].[Product] (ProductName, Category, Quantity, Price)
                    VALUES (@ProductName, @Category, @Quantity, @Price);
                END",

                "IF OBJECT_ID('[dbo].[UpdateProduct]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[UpdateProduct];",
                @"CREATE PROCEDURE [dbo].[UpdateProduct]
                    @ProductId   INT,
                    @ProductName NVARCHAR(100),
                    @Category    NVARCHAR(100),
                    @Quantity    INT,
                    @Price       DECIMAL(18, 2)
                AS
                BEGIN
                    UPDATE [dbo].[Product]
                    SET ProductName = @ProductName,
                        Category    = @Category,
                        Quantity    = @Quantity,
                        Price       = @Price
                    WHERE ProductId = @ProductId;
                END",

                "IF OBJECT_ID('[dbo].[DeleteProduct]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[DeleteProduct];",
                @"CREATE PROCEDURE [dbo].[DeleteProduct]
                    @ProductId INT
                AS
                BEGIN
                    DELETE FROM [dbo].[Product]
                    WHERE ProductId = @ProductId;
                END",

                "IF OBJECT_ID('[dbo].[GetAllProducts]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[GetAllProducts];",
                @"CREATE PROCEDURE [dbo].[GetAllProducts]
                AS
                BEGIN
                    SELECT * FROM [dbo].[Product] ORDER BY ProductId;
                END",

                "IF OBJECT_ID('[dbo].[ReadProductById]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[ReadProductById];",
                @"CREATE PROCEDURE [dbo].[ReadProductById]
                    @ProductId INT
                AS
                BEGIN
                    SELECT * FROM [dbo].[Product]
                    WHERE ProductId = @ProductId;
                END"
            };

            foreach (var sql in procedures)
            {
                using var command = new SqlCommand(sql, connection);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
