using System.Net;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.BusinessObjects.DTOs.SharedBox;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LinkBoxRazorPagesClient.Pages.SharedBoxes;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly SharedBoxApiService _sharedBoxApiService;
    private readonly LinkApiService _linkApiService;

    public DetailsModel(
        SharedBoxApiService sharedBoxApiService,
        LinkApiService linkApiService)
    {
        _sharedBoxApiService = sharedBoxApiService;
        _linkApiService = linkApiService;
    }

    public SharedBoxUpdateDto UpdateInput { get; set; } = new();

    public SharedBoxInviteDto InviteInput { get; set; } = new();

    public SharedBoxAddLinkDto AddLinkInput { get; set; } = new();

    public SharedBoxDetailDto? SharedBox { get; private set; }
    public List<LinkListItemDto> AvailableLinks { get; private set; } = new();
    public string? LoadError { get; private set; }
    public string? LibraryError { get; private set; }

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await LoadAsync(id, cancellationToken);
        return result ?? Page();
    }

    public async Task<IActionResult> OnPostUpdateAsync(
        int id,
        [Bind(Prefix = nameof(UpdateInput))] SharedBoxUpdateDto updateInput,
        CancellationToken cancellationToken)
    {
        UpdateInput = updateInput;
        if (!ModelState.IsValid)
        {
            var loadResult = await LoadAsync(
                id,
                cancellationToken,
                populateUpdateInput: false);
            return loadResult ?? Page();
        }

        var (updated, isUnauthorized, _, error) =
            await _sharedBoxApiService.UpdateSharedBoxAsync(
                id,
                updateInput,
                cancellationToken);
        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (updated is null)
        {
            ErrorMessage = error ?? "We could not update the shared box.";
        }
        else
        {
            SuccessMessage = $"Shared box \"{updated.Name}\" updated.";
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostInviteAsync(
        int id,
        [Bind(Prefix = nameof(InviteInput))] SharedBoxInviteDto inviteInput,
        CancellationToken cancellationToken)
    {
        InviteInput = inviteInput;
        if (!ModelState.IsValid)
        {
            var loadResult = await LoadAsync(id, cancellationToken);
            return loadResult ?? Page();
        }

        var (member, isUnauthorized, _, error) =
            await _sharedBoxApiService.InviteMemberAsync(
                id,
                inviteInput,
                cancellationToken);
        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (member is null)
        {
            ErrorMessage = error ?? "We could not add this member.";
        }
        else
        {
            SuccessMessage = $"{member.Username} joined this shared box.";
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostAddLinkAsync(
        int id,
        [Bind(Prefix = nameof(AddLinkInput))] SharedBoxAddLinkDto addLinkInput,
        CancellationToken cancellationToken)
    {
        AddLinkInput = addLinkInput;
        if (!ModelState.IsValid)
        {
            var loadResult = await LoadAsync(id, cancellationToken);
            return loadResult ?? Page();
        }

        var (link, isUnauthorized, _, error) =
            await _sharedBoxApiService.AddLinkAsync(
                id,
                addLinkInput,
                cancellationToken);
        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (link is null)
        {
            ErrorMessage = error ?? "We could not add this link.";
        }
        else
        {
            SuccessMessage = $"\"{link.Title}\" added to the shared box.";
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostRemoveLinkAsync(
        int id,
        int linkId,
        CancellationToken cancellationToken)
    {
        var (success, isUnauthorized, _, error) =
            await _sharedBoxApiService.RemoveLinkAsync(
                id,
                linkId,
                cancellationToken);
        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (success)
        {
            SuccessMessage = "Link removed from the box. The personal link was preserved.";
        }
        else
        {
            ErrorMessage = error ?? "We could not remove this link.";
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostRemoveMemberAsync(
        int id,
        int memberUserId,
        CancellationToken cancellationToken)
    {
        var (success, isUnauthorized, _, error) =
            await _sharedBoxApiService.RemoveMemberAsync(
                id,
                memberUserId,
                cancellationToken);
        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (success)
        {
            SuccessMessage = "Member removed from the shared box.";
        }
        else
        {
            ErrorMessage = error ?? "We could not remove this member.";
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostLeaveAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var (success, isUnauthorized, _, error) =
            await _sharedBoxApiService.LeaveSharedBoxAsync(id, cancellationToken);
        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (!success)
        {
            ErrorMessage = error ?? "We could not leave this shared box.";
            return RedirectToPage(new { id });
        }

        SuccessMessage = "You left the shared box.";
        return RedirectToPage("Index");
    }

    public async Task<IActionResult> OnPostDeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var (success, isUnauthorized, _, error) =
            await _sharedBoxApiService.DeleteSharedBoxAsync(id, cancellationToken);
        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (!success)
        {
            ErrorMessage = error ?? "We could not delete this shared box.";
            return RedirectToPage(new { id });
        }

        SuccessMessage = "Shared box deleted. Personal links were preserved.";
        return RedirectToPage("Index");
    }

    public string GetDisplayHost(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            ? uri.Host
            : url;
    }

    public string GetPlatformMark(string platformName) =>
        platformName switch
        {
            "YouTube" => "YT",
            "TikTok" => "TT",
            "Facebook" => "FB",
            "Instagram" => "IG",
            "GitHub" => "GH",
            _ => "WEB"
        };

    private async Task<IActionResult?> LoadAsync(
        int id,
        CancellationToken cancellationToken,
        bool populateUpdateInput = true)
    {
        if (id < 1)
        {
            LoadError = "Shared box was not found.";
            return null;
        }

        var (box, isUnauthorized, statusCode, error) =
            await _sharedBoxApiService.GetSharedBoxAsync(id, cancellationToken);
        if (isUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (box is null)
        {
            LoadError = statusCode == HttpStatusCode.NotFound
                ? "Shared box was not found or you no longer have access."
                : error ?? "We could not load this shared box.";
            return null;
        }

        SharedBox = box;
        if (populateUpdateInput)
        {
            UpdateInput = new SharedBoxUpdateDto
            {
                Name = box.Name,
                Description = box.Description
            };
        }

        var linkFilter = new LinkFilterDto
        {
            PageIndex = 1,
            PageSize = 100,
            SortBy = "title",
            IsDescending = false
        };
        var (links, linksUnauthorized, linksError) =
            await _linkApiService.GetLinksAsync(linkFilter, cancellationToken);
        if (linksUnauthorized)
        {
            return await HandleUnauthorizedAsync();
        }

        if (links is null)
        {
            LibraryError = linksError ?? "Your link library is unavailable.";
            return null;
        }

        var existingLinkIds = box.Links.Select(link => link.LinkId).ToHashSet();
        AvailableLinks = links.Items
            .Where(link => !existingLinkIds.Contains(link.Id))
            .ToList();
        return null;
    }

    private async Task<IActionResult> HandleUnauthorizedAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["ErrorMessage"] = "Your session has expired. Please sign in again.";
        return RedirectToPage("/Auth/Login");
    }
}
