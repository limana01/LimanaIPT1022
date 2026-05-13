namespace Domain.Commands;

public interface IDeleteCommand
{
    Task ExecuteAsync(int productId);
}
