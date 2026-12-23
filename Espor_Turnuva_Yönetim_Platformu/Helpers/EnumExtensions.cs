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

        // Duruma göre Bootstrap rozet rengini seçer.
        public static string GetBadgeClass(this Enum value)
        {
            switch (value.ToString())
            {
                case "Open":
                case "Approved":
                    return "text-bg-success";

                case "InProgress":
                case "Pending":
                    return "text-bg-warning";

                case "Rejected":
                case "Cancelled":
                    return "text-bg-danger";

                case "Completed":
                case "Captain":
                    return "text-bg-primary";

                default:
                    return "text-bg-secondary";
            }
        }
    }
}
