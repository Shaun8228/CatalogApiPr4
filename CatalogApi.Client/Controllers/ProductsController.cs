using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using CatalogApi.Client.Models;

namespace CatalogApi.Client.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient GetClient() => _httpClientFactory.CreateClient("CatalogApi");

        // Выборка всех + фильтрация через API
        public async Task<IActionResult> Index(int? categoryId, string? name, decimal? maxPrice)
        {
            var client = GetClient();

            var url = $"api/Products/filter?categoryId={categoryId}&name={name}&maxPrice={maxPrice}";
            var products = await client.GetFromJsonAsync<List<ProductModel>>(url)
                           ?? new List<ProductModel>();

            var categories = await client.GetFromJsonAsync<List<CategoryModel>>("api/Categories")
                             ?? new List<CategoryModel>();

            ViewBag.Categories = new SelectList(categories, "Id", "Title", categoryId);
            ViewBag.SearchName = name;
            ViewBag.MaxPrice = maxPrice;

            return View(products);
        }

        public async Task<IActionResult> Create()
        {
            var client = GetClient();
            var categories = await client.GetFromJsonAsync<List<CategoryModel>>("api/Categories")
                             ?? new List<CategoryModel>();

            ViewBag.Categories = new SelectList(categories, "Id", "Title");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductModel product)
        {
            if (ModelState.IsValid)
            {
                var client = GetClient();
                var response = await client.PostAsJsonAsync("api/Products", product);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));
            }

            var categories = await GetClient().GetFromJsonAsync<List<CategoryModel>>("api/Categories")
                             ?? new List<CategoryModel>();
            ViewBag.Categories = new SelectList(categories, "Id", "Title", product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = GetClient();
            var product = await client.GetFromJsonAsync<ProductModel>($"api/Products/{id}");
            if (product == null) return NotFound();

            var categories = await client.GetFromJsonAsync<List<CategoryModel>>("api/Categories")
                             ?? new List<CategoryModel>();
            ViewBag.Categories = new SelectList(categories, "Id", "Title", product.CategoryId);

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductModel product)
        {
            if (ModelState.IsValid)
            {
                var client = GetClient();
                var response = await client.PutAsJsonAsync($"api/Products/{product.Id}", product);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));
            }

            var categories = await GetClient().GetFromJsonAsync<List<CategoryModel>>("api/Categories")
                             ?? new List<CategoryModel>();
            ViewBag.Categories = new SelectList(categories, "Id", "Title", product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = GetClient();
            var product = await client.GetFromJsonAsync<ProductModel>($"api/Products/{id}");
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = GetClient();
            await client.DeleteAsync($"api/Products/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}