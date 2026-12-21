using System.ComponentModel.DataAnnotations;

namespace CatalogApi.Client.Models
{
    public class ProductModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите наименование")]
        [Display(Name = "Наименование")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 1000000, ErrorMessage = "Цена должна быть больше нуля")]
        [Display(Name = "Цена (руб.)")]
        public decimal Price { get; set; }

        [Range(0, 10000, ErrorMessage = "Некорректный остаток")]
        [Display(Name = "Остаток")]
        public int Stock { get; set; }

        [Display(Name = "Категория")]
        public int CategoryId { get; set; }

        public CategoryModel? Category { get; set; }
    }
}