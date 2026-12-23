using System.Globalization;
using Microsoft.AspNetCore.Html;

namespace Espor_Turnuva_Yönetim_Platformu.Helpers
{
    // CUSTOM HTML HELPER
    // View içinde @Html.StatusBadge(...) ve @Html.DateText(...) olarak kullanılır.
    public static class HtmlHelperExtensions
    {
        // Örnek: @Html.StatusBadge(Model.Status)
        // Çıktı: <span class="badge text-bg-success">Başvuruya açık</span>
        public static IHtmlContent StatusBadge(this IHtmlHelper html, Enum status)
        {
            var tag = new TagBuilder("span");
            tag.AddCssClass(status.GetBadgeClass());
            tag.AddCssClass("badge");
            tag.InnerHtml.Append(status.GetText());

            return tag;
        }

        // Örnek: @Html.DateText(Model.StartAt)
        // Çıktı: <time datetime="2026-12-25T20:00">25 Aralık 2026 20:00</time>
        public static IHtmlContent DateText(
            this IHtmlHelper html,
            DateTime? date,
            string emptyText = "Tarih belli değil")
        {
            if (date == null)
            {
                var empty = new TagBuilder("span");
                empty.AddCssClass("text-muted");
                empty.InnerHtml.Append(emptyText);
                return empty;
            }

            var tag = new TagBuilder("time");
            tag.Attributes["datetime"] =
                date.Value.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
            tag.InnerHtml.Append(
                date.Value.ToString("d MMMM yyyy HH:mm", new CultureInfo("tr-TR")));

            return tag;
        }
    }
}
