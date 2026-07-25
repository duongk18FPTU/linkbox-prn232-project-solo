using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.Bookmarklet;

[Authorize]
public class IndexModel : PageModel
{
    public string BookmarkletHref { get; private set; } = string.Empty;

    public void OnGet()
    {
        var addLinkUrl = Url.Page(
            "/Links/Create",
            pageHandler: null,
            values: null,
            protocol: Request.Scheme);

        if (string.IsNullOrWhiteSpace(addLinkUrl))
        {
            throw new InvalidOperationException(
                "The Add Link URL could not be generated.");
        }

        BookmarkletHref = BookmarkletScriptBuilder.Build(addLinkUrl);
    }
}
