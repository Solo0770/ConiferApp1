using System.ComponentModel.DataAnnotations;

namespace ConiferApp.Models
{
    public class HabitatRegion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва регіону обов'язкова")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва має бути від 2 до 100 символів")]
        [Display(Name = "Назва регіону")]
        public string Name { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Назва країни не може перевищувати 100 символів")]
        [Display(Name = "Країна")]
        public string? Country { get; set; }

        [StringLength(500, ErrorMessage = "Опис не може перевищувати 500 символів")]
        [Display(Name = "Опис")]
        public string? Description { get; set; }
        
        public ICollection<Conifer> Conifers { get; set; } = new List<Conifer>();
    }
}


