using System.ComponentModel.DataAnnotations;

namespace Espor_Turnuva_Yönetim_Platformu.ViewModels
{
    public class GameFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Oyun adı zorunludur.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Oyun adı 2-100 karakter olmalıdır.")]
        [Display(Name = "Oyun adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Oyun görseli")]
        public IFormFile? ImageFile { get; set; }

        public string? CurrentImageUrl { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }

    public class GameDetailsViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; }

        public int TeamCount { get; set; }

        public int TournamentCount { get; set; }
    }
}
