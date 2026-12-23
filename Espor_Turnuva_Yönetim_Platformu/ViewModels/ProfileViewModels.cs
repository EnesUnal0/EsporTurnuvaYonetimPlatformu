using System.ComponentModel.DataAnnotations;

namespace Espor_Turnuva_Yönetim_Platformu.ViewModels
{
    public class ProfileViewModel
    {
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public List<TeamCardViewModel> Teams { get; set; } = new();

        public List<EntryViewModel> Entries { get; set; } = new();

        public List<MatchCardViewModel> Matches { get; set; } = new();
    }

    public class ProfileEditViewModel
    {
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad soyad 3-100 karakter olmalıdır.")]
        [Display(Name = "Ad soyad")]
        public string FullName { get; set; } = string.Empty;
    }
}
