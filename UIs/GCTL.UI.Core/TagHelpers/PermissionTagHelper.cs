using GCTL.Service.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace GCTL.UI.Core.TagHelpers;

[HtmlTargetElement("gctl-authorize")]
public sealed class PermissionTagHelper(IAuthorizationService authorizationService) : TagHelper
{
    [HtmlAttributeName("permission")]
    public string Permission { get; set; } = string.Empty;

    [ViewContext]
    public ViewContext ViewContext { get; set; } = default!;

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        if (string.IsNullOrWhiteSpace(Permission))
        {
            throw new InvalidOperationException("A permission name is required.");
        }

        var result = await authorizationService.AuthorizeAsync(
            ViewContext.HttpContext.User,
            PermissionPolicyProvider.For(Permission));
        if (!result.Succeeded)
        {
            output.SuppressOutput();
            return;
        }

        var content = await output.GetChildContentAsync();
        output.TagName = null;
        output.Content.SetHtmlContent(content);
    }
}
