using TPTodo_filtre.Mappers;
using TPTodo_filtre.Models;
using TPTodo_filtre.ViewModels;

namespace TPTodo_filtre.Services
{
    public class TodoService : ITodoService
    {

        private const string SessionKey = "todos";// Nom de la clé utilisée dans la session pour stocker les todos

        private readonly ISessionManagerService _session;

        public TodoService(ISessionManagerService session)
        {
            _session = session;
        }

        private List<Todo> LoadTodos(HttpContext context)
        {
            return _session.Get<List<Todo>>(SessionKey, context) ?? new List<Todo>();
        }

        private void SaveTodos(List<Todo> todos, HttpContext context)
        {
            _session.Add(SessionKey, todos, context);
        }

        public List<Todo> GetAll(HttpContext context)
        {
            return LoadTodos(context);
        }

        public Todo? GetByIndex(int index, HttpContext context)
        {
            var list = LoadTodos(context);
            return list[index];
        }

        public void Add(TodoVM vm, HttpContext context)
        {
            var list = LoadTodos(context);
            var todo = TodoMapper.GetTodoFromTodoAddVM(vm);
            list.Add(todo);
            SaveTodos(list, context);
        }

        public void Update(int index, TodoVM vm, HttpContext context)
        {
            var list = LoadTodos(context);
            if (index < 0 || index >= list.Count) return;

            list[index] = TodoMapper.GetTodoFromTodoAddVM(vm);
            SaveTodos(list, context);
        }

        public void Delete(int index, HttpContext context)
        {
            var list = LoadTodos(context);
            if (index < 0 || index >= list.Count) return;

            list.RemoveAt(index);
            SaveTodos(list, context);
        }
    }
}