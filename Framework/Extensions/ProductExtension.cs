using System.Data;
using Dapper;
using Domain.Models;

namespace Framework.Extensions
{
    public static class ProductExtension
    {
        public static DynamicParameters ToProductDynamicParameters(this Product model)
        {
            var param = new DynamicParameters();
            param.Add("@ProductId", model.ProductId, DbType.Int32, ParameterDirection.Input);
            param.Add("@ProductName", model.ProductName, DbType.String, ParameterDirection.Input);
            param.Add("@Category", model.Category, DbType.String, ParameterDirection.Input);
            param.Add("@Quantity", model.Quantity, DbType.Int32, ParameterDirection.Input);
            param.Add("@Price", model.Price, DbType.Decimal, ParameterDirection.Input);
            return param;
        }

        public static DynamicParameters ToCreateProductDynamicParameters(this Product model)
        {
            var param = new DynamicParameters();
            param.Add("@ProductName", model.ProductName, DbType.String, ParameterDirection.Input);
            param.Add("@Category", model.Category, DbType.String, ParameterDirection.Input);
            param.Add("@Quantity", model.Quantity, DbType.Int32, ParameterDirection.Input);
            param.Add("@Price", model.Price, DbType.Decimal, ParameterDirection.Input);
            return param;
        }

        public static DynamicParameters ToDeleteProductDynamicParameters(this Product model)
        {
            var param = new DynamicParameters();
            param.Add("@ProductId", model.ProductId, DbType.Int32, ParameterDirection.Input);
            return param;
        }
    }
}
