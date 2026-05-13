using Domain.Models;

namespace Domain.Queries;

public interface IGetAllProduct
{
    Task<IEnumerable<Product>> ExecuteAsync();
}
