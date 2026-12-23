using System.ComponentModel.DataAnnotations;

namespace Espor_Turnuva_Yönetim_Platformu.Models.Enums
{
    // Display adları ekranda gösterilir (bkz. Helpers/EnumExtensions.cs).
    // Veritabanında sayı değerleri saklandığı için migration gerektirmez.

    public enum TournamentParticipationType
    {
        [Display(Name = "Takım")]
        Team = 1,

        [Display(Name = "Bireysel")]
        Individual = 2
    }

    public enum TournamentStatus
    {
        [Display(Name = "Taslak")]
        Draft = 1,

        [Display(Name = "Başvuruya açık")]
        Open = 2,

        [Display(Name = "Devam ediyor")]
        InProgress = 3,

        [Display(Name = "Tamamlandı")]
        Completed = 4,

        [Display(Name = "İptal edildi")]
        Cancelled = 5
    }

    public enum TournamentFormat
    {
        [Display(Name = "Tek eleme")]
        SingleElimination = 1,

        [Display(Name = "Çift eleme")]
        DoubleElimination = 2,

        [Display(Name = "Lig usulü")]
        RoundRobin = 3
    }

    public enum TournamentEntryStatus
    {
        [Display(Name = "Bekliyor")]
        Pending = 1,

        [Display(Name = "Onaylandı")]
        Approved = 2,

        [Display(Name = "Reddedildi")]
        Rejected = 3,

        [Display(Name = "Geri çekildi")]
        Withdrawn = 4
    }

    public enum MatchStatus
    {
        [Display(Name = "Planlandı")]
        Scheduled = 1,

        [Display(Name = "Oynanıyor")]
        InProgress = 2,

        [Display(Name = "Tamamlandı")]
        Completed = 3,

        [Display(Name = "İptal edildi")]
        Cancelled = 4
    }

    public enum TeamMemberRole
    {
        [Display(Name = "Kaptan")]
        Captain = 1,

        [Display(Name = "Oyuncu")]
        Member = 2
    }
}
