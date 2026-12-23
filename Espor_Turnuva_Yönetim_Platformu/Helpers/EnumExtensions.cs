using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Espor_Turnuva_Yönetim_Platformu.Helpers
{
    public static class EnumExtensions
    {
        // Enum üzerindeki [Display(Name = "...")] değerini okur.
        public static string GetText(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();

            return member?.GetCustomAttribute<DisplayAttribute>()?.Name
                ?? value.ToString();
        }

        // Duruma göre rozet rengini seçer (renkler wwwroot/css/brand.css içinde).
        public static string GetBadgeClass(this Enum value)
        {
            switch (value.ToString())
            {
                // Turuncu: şu an olan veya işlem bekleyen
                case "InProgress":
                case "Pending":
                    return "status-live";

                // Mavi: açık, onaylı
                case "Open":
                case "Approved":
                    return "status-open";

                // Koyu kırmızı: olumsuz
                case "Rejected":
                case "Cancelled":
                    return "status-bad";

                case "Captain":
                    return "status-strong";

                // Gri: biten, bekleyen plan, taslak
                default:
                    return "status-done";
            }
        }
    }
}
