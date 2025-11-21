using System.ComponentModel.DataAnnotations;

namespace ConiferApp.Models
{
    public class Species
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва виду обов'язкова")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва має бути від 2 до 100 символів")]
        [Display(Name = "Назва виду")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Наукова назва не може перевищувати 200 символів")]
        [RegularExpression(@"^[A-Z][a-z]+\s[a-z]+$", ErrorMessage = "Наукова назва має бути в форматі: Genus species (латиною)")]
        [Display(Name = "Наукова назва")]
        public string? ScientificName { get; set; }

        [StringLength(500, ErrorMessage = "Опис не може перевищувати 500 символів")]
        [Display(Name = "Опис")]
        public string? Description { get; set; }
        
        public ICollection<Conifer> Conifers { get; set; } = new List<Conifer>();
    }
}


