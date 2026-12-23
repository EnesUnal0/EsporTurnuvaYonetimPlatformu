using System.ComponentModel.DataAnnotations;

namespace Espor_Turnuva_Yönetim_Platformu.ViewModels
{
    public class TeamFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Takım adı zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Takım adı 3-100 karakter olmalıdır.")]
        [Display(Name = "Takım adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(10, MinimumLength = 2, ErrorMessage = "Kısaltma 2-10 karakter olmalıdır.")]
        [Display(Name = "Kısaltma")]
        public string? Tag { get; set; }

        [Required(ErrorMessage = "Oyun seçmelisiniz.")]
        [Display(Name = "Oyun")]
        public int? GameId { get; set; }

        [Display(Name = "Takım logosu")]
        public IFormFile? LogoFile { get; set; }

        public string? CurrentLogoUrl { get; set; }

        public List<SelectListItem> Games { get; set; } = new();
    }

    public class TeamCardViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Tag { get; set; }

        public string? LogoUrl { get; set; }

        public string GameName { get; set; } = string.Empty;

        public int MemberCount { get; set; }
    }

    public class TeamListViewModel
    {
        [Display(Name = "Takım ara")]
        public string? Search { get; set; }

        [Display(Name = "Oyun")]
        public int? GameId { get; set; }

        public List<SelectListItem> Games { get; set; } = new();

        public PagedResult<TeamCardViewModel> Result { get; set; } = new();
    }

    public class TeamMemberViewModel
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public TeamMemberRole Role { get; set; }

        public DateTime JoinedAt { get; set; }
    }

    public class TeamDetailsViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Tag { get; set; }

        public string? LogoUrl { get; set; }

        public string GameName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public List<TeamMemberViewModel> Members { get; set; } = new();

        public List<EntryViewModel> Entries { get; set; } = new();

        // Sayfayı açan kişi bu takımı yönetebilir mi?
        public bool CanManage { get; set; }

        // Aktif başvurusu varken kadro değiştirilemez
        public bool RosterLocked { get; set; }
    }
}
