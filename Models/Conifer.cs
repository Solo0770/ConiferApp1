using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConiferApp.Models
{
    public class Conifer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва хвойного дерева обов'язкова")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва має бути від 2 до 100 символів")]
        [Display(Name = "Назва")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Опис не може перевищувати 500 символів")]
        [Display(Name = "Опис")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Висота обов'язкова")]
        [Range(1, 150, ErrorMessage = "Висота має бути від 1 до 150 метрів")]
        [Display(Name = "Висота (м)")]
        public int Height { get; set; }
        
        [Required(ErrorMessage = "Вік обов'язковий")]
        [Range(1, 5000, ErrorMessage = "Вік має бути від 1 до 5000 років")]
        [Display(Name = "Вік (років)")]
        public int Age { get; set; }
        
        [Required(ErrorMessage = "Вид обов'язковий")]
        [Display(Name = "Вид")]
        public int SpeciesId { get; set; }
        
        [ForeignKey("SpeciesId")]
        public Species? Species { get; set; }

        [Required(ErrorMessage = "Тип ґрунту обов'язковий")]
        [Display(Name = "Тип ґрунту")]
        public int SoilTypeId { get; set; }
        
        [ForeignKey("SoilTypeId")]
        public SoilType? SoilType { get; set; }

        [Required(ErrorMessage = "Регіон проживання обов'язковий")]
        [Display(Name = "Регіон проживання")]
        public int HabitatRegionId { get; set; }
        
        [ForeignKey("HabitatRegionId")]
        public HabitatRegion? HabitatRegion { get; set; }
    }
}


