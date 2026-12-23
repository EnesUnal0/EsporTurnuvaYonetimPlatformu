using System.ComponentModel.DataAnnotations;

namespace Espor_Turnuva_Yönetim_Platformu.ViewModels
{
    public class TournamentFormViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Turnuva adı zorunludur.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Turnuva adı 3-150 karakter olmalıdır.")]
        [Display(Name = "Turnuva adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Oyun seçmelisiniz.")]
        [Display(Name = "Oyun")]
        public int? GameId { get; set; }

        [StringLength(3000, ErrorMessage = "Açıklama en fazla 3000 karakter olabilir.")]
        [Display(Name = "Açıklama ve kurallar")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "En az oyuncu sayısını girin.")]
        [Range(1, 20, ErrorMessage = "Oyuncu sayısı 1-20 arasında olmalıdır.")]
        [Display(Name = "Takımda en az oyuncu")]
        public int? MinTeamSize { get; set; } = 5;

        [Required(ErrorMessage = "En çok oyuncu sayısını girin.")]
        [Range(1, 20, ErrorMessage = "Oyuncu sayısı 1-20 arasında olmalıdır.")]
        [Display(Name = "Takımda en çok oyuncu")]
        public int? MaxTeamSize { get; set; } = 7;

        [Required(ErrorMessage = "Kontenjanı girin.")]
        [Range(2, 64, ErrorMessage = "Kontenjan 2-64 takım arasında olmalıdır.")]
        [Display(Name = "Kontenjan (takım)")]
        public int? MaxEntries { get; set; } = 8;

        [Required(ErrorMessage = "Başlangıç tarihini girin.")]
        [Display(Name = "Başlangıç tarihi")]
        public DateTime? StartAt { get; set; }

        public List<SelectListItem> Games { get; set; } = new();

        // SERVER-SIDE VALIDATION: iki alanı birbiriyle karşılaştıran kurallar
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (MaxTeamSize < MinTeamSize)
            {
                yield return new ValidationResult(
                    "En çok oyuncu sayısı, en az oyuncu sayısından küçük olamaz.",
                    new[] { nameof(MaxTeamSize) });
            }

            if (StartAt <= TurkeyTime.Now)
            {
                yield return new ValidationResult(
                    "Başlangıç tarihi gelecekte olmalıdır.",
                    new[] { nameof(StartAt) });
            }
        }
    }

    public class TournamentCardViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string GameName { get; set; } = string.Empty;

        public string? GameImageUrl { get; set; }

        public DateTime StartAt { get; set; }

        public TournamentStatus Status { get; set; }

        public int? MinTeamSize { get; set; }

        public int? MaxTeamSize { get; set; }

        public int MaxEntries { get; set; }

        public int ApprovedCount { get; set; }
    }

    public class TournamentListViewModel
    {
        [Display(Name = "Turnuva ara")]
        public string? Search { get; set; }

        [Display(Name = "Oyun")]
        public int? GameId { get; set; }

        [Display(Name = "Durum")]
        public TournamentStatus? Status { get; set; }

        public List<SelectListItem> Games { get; set; } = new();

        public List<SelectListItem> Statuses { get; set; } = new();

        public PagedResult<TournamentCardViewModel> Result { get; set; } = new();
    }

    // Kart bilgilerini miras alır, detay sayfasına özel alanları ekler
    public class TournamentDetailsViewModel : TournamentCardViewModel
    {
        public int GameId { get; set; }

        public string? Description { get; set; }

        public TournamentFormat Format { get; set; }

        public int PendingCount { get; set; }

        public List<TeamCardViewModel> Teams { get; set; } = new();

        public List<BracketRoundViewModel> Rounds { get; set; } = new();

        public string? ChampionName { get; set; }

        // Kullanıcının bu turnuvaya başvurabilecek takımları
        public List<SelectListItem> MyTeams { get; set; } = new();

        // Kullanıcının bu turnuvadaki başvuruları
        public List<EntryViewModel> MyEntries { get; set; } = new();
    }

    // Turnuva ağacındaki bir sütun (tur)
    public class BracketRoundViewModel
    {
        public string Name { get; set; } = string.Empty;

        public List<MatchCardViewModel> Matches { get; set; } = new();
    }

    // Takımın turnuva başvurusu
    public class EntryViewModel
    {
        public int Id { get; set; }

        public int TournamentId { get; set; }

        public string TournamentName { get; set; } = string.Empty;

        public TournamentStatus TournamentStatus { get; set; }

        public string TeamName { get; set; } = string.Empty;

        public TournamentEntryStatus Status { get; set; }

        public DateTime AppliedAt { get; set; }

        // Turnuva başlamadan geri çekilebilir
        public bool CanWithdraw =>
            TournamentStatus == TournamentStatus.Open &&
            (Status == TournamentEntryStatus.Pending ||
             Status == TournamentEntryStatus.Approved);
    }
}
