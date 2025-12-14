using TODOS.Models;
using TODOS.ViewModel;

namespace TODOS.Mappers
{
    public class TodoMapper
    {
        // objectif de ce mapper :
        // TodoAddVM  --> TodoMapper -->  TODO
        public static  Todo GetTodoFromTodoVM(TodosAddVM vm)
        {

            /*          Todo todo =new Todo();

                        todo.Libelle = vm.Libelle;
                        todo.Status = vm.Status;
                        todo.DateLimite = vm.DateLimite;
                        todo.Description = vm.Description;

                        return todo;   */
           //=====> c'est le meme chose d'instantiation dans .NET 

            return new Todo
            {
                Description = vm.Description,
                Libelle = vm.Libelle,
                Status = vm.Status,
                DateLimite = vm.DateLimite,
            };

        }

    }
}
