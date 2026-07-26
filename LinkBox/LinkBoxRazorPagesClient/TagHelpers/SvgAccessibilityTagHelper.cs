using Microsoft.AspNetCore.Razor.TagHelpers;

namespace LinkBoxRazorPagesClient.TagHelpers;

[HtmlTargetElement("svg")]
public sealed class SvgAccessibilityTagHelper : TagHelper
{
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var hasAccessibleName =
            output.Attributes.ContainsName("aria-label")
            || output.Attributes.ContainsName("aria-labelledby")
            || string.Equals(
                output.Attributes["role"]?.Value?.ToString(),
                "img",
                StringComparison.OrdinalIgnoreCase);

        if (!hasAccessibleName)
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
            output.Attributes.SetAttribute("focusable", "false");
        }
    }
}
