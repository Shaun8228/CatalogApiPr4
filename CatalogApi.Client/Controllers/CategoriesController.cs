using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using CatalogApi.Client.Models;

namespace CatalogApi.Client.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CategoriesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient GetClient() => _httpClientFactory.CreateClient("CatalogApi");

        public async Task<IActionResult> Index()
        {
            var client = GetClient();
            var categories = await client.GetFromJsonAsync<List<CategoryModel>>("api/Categories")
                             ?? new List<CategoryModel>();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryModel category)
        {
            if (ModelState.IsValid)
            {
                var client = GetClient();
                var response = await client.PostAsJsonAsync("api/Categories", category);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = GetClient();
            var category = await client.GetFromJsonAsync<CategoryModel>($"api/Categories/{id}");
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryModel category)
        {
            if (ModelState.IsValid)
            {
                var client = GetClient();
                var response = await client.PutAsJsonAsync($"api/Categories/{category.Id}", category);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = GetClient();
            var category = await client.GetFromJsonAsync<CategoryModel>($"api/Categories/{id}");
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = GetClient();
            await client.DeleteAsync($"api/Categories/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}