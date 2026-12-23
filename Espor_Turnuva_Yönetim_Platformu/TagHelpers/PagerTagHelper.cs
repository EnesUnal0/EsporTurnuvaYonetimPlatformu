using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.WebUtilities;

namespace Espor_Turnuva_Yönetim_Platformu.TagHelpers
{
    // CUSTOM TAG HELPER
    // Kullanımı: <pager current-page="2" total-pages="5"></pager>
    // Arama ve filtre değerlerini koruyarak sayfa bağlantılarını üretir.
    [HtmlTargetElement("pager")]
    public class PagerTagHelper : TagHelper
    {
        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        // ViewContext'i çerçeve doldurur, HTML'den yazılamaz.
        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = null!;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            // Tek sayfa varsa hiçbir şey gösterme
            if (TotalPages <= 1)
            {
                output.SuppressOutput();
                return;
            }

            output.TagName = "nav";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("aria-label", "Sayfalar");

            var list = new TagBuilder("ul");
            list.AddCssClass("pagination");

            AddItem(list, "Önceki", CurrentPage - 1, CurrentPage > 1, false);

            for (int page = 1; page <= TotalPages; page++)
            {
                // İlk, son ve bulunduğumuz sayfanın komşularını göster
                bool visible = page == 1
                    || page == TotalPages
                    || Math.Abs(page - CurrentPage) <= 2;

                if (visible)
                {
                    AddItem(list, page.ToString(), page, true, page == CurrentPage);
                }
            }

            AddItem(list, "Sonraki", CurrentPage + 1, CurrentPage < TotalPages, false);

            output.Content.SetHtmlContent(list);
        }

        private void AddItem(
            TagBuilder list, string text, int page, bool enabled, bool active)
        {
            var item = new TagBuilder("li");
            item.AddCssClass("page-item");

            TagBuilder link;

            if (enabled)
            {
                link = new TagBuilder("a");
                link.Attributes["href"] = BuildUrl(page);
            }
            else
            {
                link = new TagBuilder("span");
                item.AddCssClass("disabled");
            }

            if (active)
            {
                item.AddCssClass("active");
                link.Attributes["aria-current"] = "page";
            }

            link.AddCssClass("page-link");
            link.InnerHtml.Append(text);

            item.InnerHtml.AppendHtml(link);
            list.InnerHtml.AppendHtml(item);
        }

        private string BuildUrl(int page)
        {
            var request = ViewContext.HttpContext.Request;
            var values = new Dictionary<string, string?>();

            foreach (var item in request.Query)
            {
                if (item.Key != "p")
                {
                    values[item.Key] = item.Value.ToString();
                }
            }

            values["p"] = page.ToString();

            return QueryHelpers.AddQueryString(
                request.PathBase.Add(request.Path).ToUriComponent(), values);
        }
    }
}
