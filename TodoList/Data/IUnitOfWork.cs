namespace TodoList.Data
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        ITodoRepository Todos { get; }
        Task CommitAsync();
    }
}
