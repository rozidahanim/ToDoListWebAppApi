using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using TodoWebApp.Models;

namespace TodoWebApp.Controllers
{
    public class TodoController : Controller
    {
        Uri baseAddress = new Uri("https://localhost:7222/api");
        private readonly HttpClient _client;

        public TodoController()
        {
            _client = new HttpClient();
            _client.BaseAddress = baseAddress;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<TodoViewModel> list = new List<TodoViewModel>();
            HttpResponseMessage response = await _client.GetAsync(_client.BaseAddress + "/Todo/GetTodo");

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                list = System.Text.Json.JsonSerializer.Deserialize<List<TodoViewModel>>(data) ?? new List<TodoViewModel>();

            }
            return View(list);
        }

        [HttpGet]
        public IActionResult CreateTodo()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateTodo(TodoViewModel model)
        {
            try
            {
                string data = JsonConvert.SerializeObject(model);
                StringContent content = new StringContent(data, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _client.PostAsync(_client.BaseAddress + "/Todo/AddTodo", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["successMessage"] = "Task Created";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);

            }
            return View(model);
        }

       


    }
}
