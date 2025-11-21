using System.ComponentModel.DataAnnotations;

namespace ConiferApp.Models
{
    public class SoilType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва типу ґрунту обов'язкова")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва має бути від 2 до 100 символів")]
        [Display(Name = "Тип ґрунту")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Опис не може перевищувати 500 символів")]
        [Display(Name = "Опис")]
        public string? Description { get; set; }

        [StringLength(50, ErrorMessage = "Рівень pH не може перевищувати 50 символів")]
        [RegularExpression(@"^\d+(\.\d+)?\s*-\s*\d+(\.\d+)?$|^\d+(\.\d+)?$", ErrorMessage = "pH має бути числом (наприклад: 6.5 або 6.0-7.0)")]
        [Display(Name = "Рівень pH")]
        public string? PhLevel { get; set; }
        
        public ICollection<Conifer> Conifers { get; set; } = new List<Conifer>();
    }
}


