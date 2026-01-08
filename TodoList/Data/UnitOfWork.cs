namespace TodoList.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TodosContext context;
        public UnitOfWork(TodosContext context)
        {
            this.context = context;
        }

        private ITodoRepository? todos;
        public ITodoRepository Todos => todos ??= new TodoRepository(context);

        public async Task CommitAsync()
        {
            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                await DisposeAsync();
                throw new Exception("An error occurred while saving changes to the database.", ex);
            }
        }

        public async ValueTask DisposeAsync()
        {
            await context.DisposeAsync();
        }
    }
}
