using AutoMapper;
using TodoList.Data;
using TodoList.DTOs;

namespace TodoList.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoListItemDto>> GetAllAsync();
        Task<TodoDetailDto> GetTodoById(int id);
        Task CreateTodo(CreateTodoDto model);
        Task UpdateTodo(int id, UpdateTodoDto model);
        Task DeleteTodo(int id);
        Task CompleteTodo(int id);
    }

    public class TodoService : ITodoService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        public TodoService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public Task CompleteTodo(int id)
        {
            throw new NotImplementedException();
        }

        public Task CreateTodo(CreateTodoDto model)
        {
            throw new NotImplementedException();
        }

        public Task DeleteTodo(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<TodoListItemDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<TodoDetailDto> GetTodoById(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateTodo(int id, UpdateTodoDto model)
        {
            throw new NotImplementedException();
        }
    }
}
