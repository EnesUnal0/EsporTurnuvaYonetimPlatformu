using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Espor_Turnuva_Yönetim_Platformu.TagHelpers
{
    // CUSTOM TAG HELPER
    // Kullanımı: <team-logo src="@team.LogoUrl" name="@team.Name" size="48"></team-logo>
    // Logo varsa resmi, yoksa takım adının baş harflerini gösterir.
    [HtmlTargetElement("team-logo")]
    public class TeamLogoTagHelper : TagHelper
    {
        public string? Src { get; set; }

        public string? Name { get; set; }

        public int Size { get; set; } = 40;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Attributes.SetAttribute("class", "team-logo");

            if (!string.IsNullOrWhiteSpace(Src))
            {
                output.TagName = "img";
                output.TagMode = TagMode.SelfClosing;
                output.Attributes.SetAttribute("src", Src);
                output.Attributes.SetAttribute("alt", string.Empty);
                output.Attributes.SetAttribute("width", Size);
                output.Attributes.SetAttribute("height", Size);
                return;
            }

            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("aria-hidden", "true");
            output.Attributes.SetAttribute(
                "style", $"width:{Size}px;height:{Size}px;font-size:{Size * 2 / 5}px");
            output.Content.SetContent(GetInitials());
        }

        // "Kızıl Şahinler" -> "KŞ"
        private string GetInitials()
        {
            var words = (Name ?? "?").Split(
                ' ', StringSplitOptions.RemoveEmptyEntries);

            return string.Concat(words.Take(2).Select(w => w[0]));
        }
    }
}
