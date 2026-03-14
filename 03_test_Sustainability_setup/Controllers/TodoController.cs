using _03_test_Sustainability_setup.Data;
using _03_test_Sustainability_setup.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace _03_test_Sustainability_setup.Controllers
{
    public class TodoController : Controller
    {
        public IActionResult Index()
        {
            var viewModels = TodoMockData.Tasks
                .Join(
                    TodoMockData.Details,
                    task => task.TodoDetailId,
                    detail => detail.Id,
                    (task, detail) => new TodoViewModel
                    {
                        Id = task.Id,
                        Title = task.Title,
                        Status = detail.Status,
                        Description = detail.Description,
                        Deadline = detail.Deadline,
                        Priority = detail.Priority
                    })
                .ToList();

            return View(viewModels);
        }

        public IActionResult Details(int id)
        {
            var task = TodoMockData.Tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return NotFound();

            var detail = TodoMockData.Details.FirstOrDefault(d => d.Id == task.TodoDetailId);
            if (detail == null) return NotFound();

            var viewModel = new TodoViewModel
            {
                Id = task.Id,
                Title = task.Title,
                Status = detail.Status,
                Description = detail.Description,
                Deadline = detail.Deadline,
                Priority = detail.Priority
            };

            return View(viewModel);
        }
    }
}
