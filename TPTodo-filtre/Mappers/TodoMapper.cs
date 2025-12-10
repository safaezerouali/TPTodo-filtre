using TPTodo_filtre.Models;
using TPTodo_filtre.ViewModels;

namespace TPTodo_filtre.Mappers
{
    public class TodoMapper
    {
        //Mappage(Transformer un objet A → en objet B)
        //sert à transformer un objet reçu en un objet adapté à la base ou à la logique métier.
        //TodoAddVM-->TodoMApper.methode-->Todo(model)
        public static Todo GetTodoFromTodoAddVM(TodoVM vm)
        {
            return new Todo
            {
                libelle = vm.libelle,
                statut = vm.statut,
                datelimite = vm.datelimite,
                description = vm.description
            };
        }
        //Controller NE DOIT PAS faire des conversions
        //Todo -> TodoAddVm
        public static TodoVM GetVmFromTodo(Todo todo)
        {
            return new TodoVM
            {
                libelle = todo.libelle,
                description = todo.description,
                datelimite = todo.datelimite,
                statut = todo.statut
            };
        }

    }
}