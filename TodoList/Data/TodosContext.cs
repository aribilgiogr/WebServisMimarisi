using Microsoft.EntityFrameworkCore;
using TodoList.Entities;

namespace TodoList.Data
{
    public class TodosContext : DbContext
    {
        public TodosContext(DbContextOptions<TodosContext> options) : base(options)
        {
        }

        public virtual DbSet<Todo> Todos { get; set; }
    }
}
