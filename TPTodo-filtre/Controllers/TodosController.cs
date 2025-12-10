using Microsoft.AspNetCore.Mvc;
using TPTodo_filtre.Filtres;
using TPTodo_filtre.Mappers;
using TPTodo_filtre.Models;
using TPTodo_filtre.Services;
using TPTodo_filtre.ViewModels;

namespace TPTodo_filtre.Controllers
{
    [AuthFilter]
    public class TodosController : Controller
    {
        private readonly ITodoService _todoService;

        public TodosController(ITodoService todoService)
        {
            _todoService = todoService;
        }


        public IActionResult Index()
        {
            // Récupération de tous les Todos via le service
            var list = _todoService.GetAll(HttpContext);
            return View(list); //Envoi de la liste à la vue Index
        }

        
        [RoleFilter("admin")]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [RoleFilter("admin")]
        public IActionResult Add(TodoVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);
            // Appel du service pour ajouter le nouveau Todo
            _todoService.Add(vm, HttpContext);
            return RedirectToAction(nameof(Index));
        }

        
        [RoleFilter("admin")]
        public IActionResult Edit(int id)
        {
            var todo = _todoService.GetByIndex(id, HttpContext);
            

            var vm = TodoMapper.GetVmFromTodo(todo);//Mapper conversion Todo → TodoVM
            ViewBag.Id = id;

            return View(vm);
        }

        
        [HttpPost]
        [RoleFilter("admin")]
        public IActionResult Edit(int id, TodoVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            _todoService.Update(id, vm, HttpContext);
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        [RoleFilter("admin")]

        public IActionResult Delete(int id)
        {
            _todoService.Delete(id, HttpContext);
            return RedirectToAction(nameof(Index));
        }
    }
}