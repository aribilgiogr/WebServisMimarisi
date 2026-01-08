using TodoList.Entities;
using Utilities.Generics;

namespace TodoList.Data
{
    public class TodoRepository:Repository<Todo>, ITodoRepository
    {
        public TodoRepository(TodosContext context) : base(context)
        {
        }
    }
}
