using CatalogApi.Server.Models;

namespace CatalogApi.Server.Data
{
    public static class DbSeeder
    {
        public static void Initialize(CatalogApiDbContext context)
        {
            if (context.Categories.Any())
                return;

            var tools = new Category { Title = "Инструменты", Description = "Ручной и электроинструмент" };
            var materials = new Category { Title = "Материалы", Description = "Расходные материалы" };

            context.Categories.AddRange(tools, materials);
            context.SaveChanges();

            context.Products.AddRange(
                new Product { Name = "Дрель ударная", Price = 6490, Stock = 12, CategoryId = tools.Id },
                new Product { Name = "Набор отверток 32 шт.", Price = 1250, Stock = 40, CategoryId = tools.Id },
                new Product { Name = "Электрод сварочный 3 мм", Price = 320, Stock = 150, CategoryId = materials.Id },
                new Product { Name = "Круг отрезной по металлу", Price = 85, Stock = 500, CategoryId = materials.Id }
            );
            context.SaveChanges();
        }
    }
}