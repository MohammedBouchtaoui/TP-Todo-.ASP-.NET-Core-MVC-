using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TODOS.Mappers;
using TODOS.Models;
using TODOS.ViewModel;

namespace TODOS.Controllers
{
    // En Symfony  -- Spring ==> DTO ++>(Data Transfert Des Données )
    public class TodosController : Controller
    {


        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Add()//Méthode HTTP : GET par défaut 

        {
            return View();
        }
        [HttpPost]// Quand l'utilisateur soumet le formulairre
                  //bjectif : Traiter les données du formulaire soumises  Usage typique : Valider, sauvegarder les données, rediriger
        public IActionResult Add(TodosAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();

            }
            List<Todo> list = new List<Todo>();
            Todo todo = TodoMapper.GetTodoFromTodoVM(vm);

            //Mappage ==> tranformer les donnes de vm vers todo car on a unstatier un objet todo vide 
            // c*en Géneral ce*'st tranformer un ViewModel vers un Model 


            list.Add(todo);


            return RedirectToAction(nameof(Index));
        }
    }
}
