using Domain.Models;

namespace Domain.Queries;

public interface IReadProductById
{
    Task<Product?> ExecuteAsync(int productId);
}
