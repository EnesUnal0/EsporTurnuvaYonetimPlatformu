using System.ComponentModel.DataAnnotations;

namespace Espor_Turnuva_Yönetim_Platformu.ViewModels
{
    public class AnnouncementFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Başlık 3-150 karakter olmalıdır.")]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "İçerik zorunludur.")]
        [StringLength(5000, ErrorMessage = "İçerik en fazla 5000 karakter olabilir.")]
        [Display(Name = "İçerik")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "İlgili turnuva")]
        public int? TournamentId { get; set; }

        [Display(Name = "Sitede yayınla")]
        public bool IsPublished { get; set; } = true;

        public List<SelectListItem> Tournaments { get; set; } = new();
    }

    public class AnnouncementViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public int? TournamentId { get; set; }

        public string? TournamentName { get; set; }
    }
}
