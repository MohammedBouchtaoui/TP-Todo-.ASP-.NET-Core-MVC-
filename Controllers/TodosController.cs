using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TODOS.Mappers;
using TODOS.Models;
using TODOS.Services;
using TODOS.ViewModel;

namespace TODOS.Controllers
{
    // En Symfony  -- Spring ==> DTO ++>(Data Transfert Des Données )
    public class TodosController : Controller
    {
        ISessionManagerService session;
        public TodosController(ISessionManagerService session)

        {
            this.session = session;
            
        }
        public IActionResult Index()
        {

            List<Todo> list = session.Get<List<Todo>>("Todos", HttpContext);
            ViewBag.count = list.Count;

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
            List<Todo> list;

            if (HttpContext.Session.GetString("Todos") == null)
            { //ila makanch eandi ddéja les todos dans la liste  ghadi ninstancie List khawya 
                list = new List<Todo>();
            }

            else    // si jai déja des Todos dans laliste
            {
                list = JsonSerializer.Deserialize<List<Todo>>(HttpContext.Session.GetString("Todos"));
            }

            Todo todo = TodoMapper.GetTodoFromTodoVM(vm);

                                //Mappage ==> tranformer les donnes de vm vers todo car on a unstatier un objet todo vide 
                                // c*en Géneral ce*'st tranformer un ViewModel vers un Model 

            list.Add(todo);

            //Apres ca khasni nserialise ya3ni objet nrdo string a travers JSON  la7a9ac man9derch nstocke liste wla objjet f session n9dr nstocker ghe string 

            session.Add("Todos",list, HttpContext);

                return RedirectToAction(nameof(Index));
        }
    }
}
