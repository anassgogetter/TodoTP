using CorrectionTodo.Enums;
using CorrectionTodo.Filters;
using CorrectionTodo.Models;
using CorrectionTodo.Services;
using CorrectionTodo.ViewModels.Todo;
using Microsoft.AspNetCore.Mvc;


namespace CorrectionTodo.Controllers
{
    [SessionAuthorizeFilter]
    public class TodosController : Controller
    {
        //Comme ca on aura un couplage faible pas de communication direct avec la class 
        ISessionManagerService session;
        
        public TodosController(ISessionManagerService session)
        {
            this.session = session;
        }

        public IActionResult Index()
        {
            List<Todo> todos = session.GetObjectsFromSession<List<Todo>>("todos", HttpContext);
            return View(todos);
        }

        public IActionResult Add() {
            return View();
        }

        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid) return View();
            
            List<Todo> todos = session.GetObjectsFromSession<List<Todo>>("todos",HttpContext);
          
            Todo todo = new Todo
            {
                Libelle = vm.Libelle,
                Description = vm.Description,
                Statut = vm.Statut,
                DateLimite = vm.DateLimite
            };
            todos.Add(todo);
            session.SaveObjectToSession("todos",todos,HttpContext);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult UpdateStatus(string libelle, State statut)
        {
            List<Todo> todos = session.GetObjectsFromSession<List<Todo>>("todos", HttpContext);
            Todo todo = todos.FirstOrDefault(t => t.Libelle == libelle);
            if (todo != null)
            {
                todo.Statut = statut;
                session.SaveObjectToSession("todos", todos, HttpContext);
            }
            return Ok();
        }

    }
}
