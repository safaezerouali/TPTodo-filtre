using TPTodo_filtre.Models;
using TPTodo_filtre.ViewModels;

namespace TPTodo_filtre.Services
{
    public interface ITodoService//Interface décrivant toutes les opérations possibles sur les Todos.
    {
        public List<Todo> GetAll(HttpContext context);
        public Todo GetByIndex(int index, HttpContext context);
        void Add(TodoVM vm, HttpContext context);
        void Update(int index, TodoVM vm, HttpContext context);
        void Delete(int index, HttpContext context);
    }
}
