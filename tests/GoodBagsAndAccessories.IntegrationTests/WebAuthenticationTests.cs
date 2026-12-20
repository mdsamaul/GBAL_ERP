using System.Net;
using GoodBagsAndAccessories.Web;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GoodBagsAndAccessories.IntegrationTests;

public sealed class WebAuthenticationTests : IClassFixture<WebApplicationFactory<WebAssemblyMarker>>
{
    private readonly HttpClient client;

    public WebAuthenticationTests(WebApplicationFactory<WebAssemblyMarker> factory)
    {
        client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task LoginPage_IsAvailableWithoutAuthentication()
    {
        var response = await client.GetAsync("/Account/Login");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Sign in", content);
        Assert.Contains("GCTL ERP", content);
        Assert.Contains("First time here? Set up the first account", content);
    }

    [Theory]
    [InlineData("/lib/select2/js/select2.min.js")]
    [InlineData("/lib/custom-select-2/custom-select-2.js")]
    [InlineData("/lib/datatables/js/jquery.dataTables.min.js")]
    [InlineData("/lib/toastr/js/toastr.min.js")]
    [InlineData("/js/layout/flatpickr/flatpickr.min.js")]
    [InlineData("/js/datatable/custom-datatable.js")]
    [InlineData("/js/modal/base-modal.js")]
    [InlineData("/ajax/base-ajax.js")]
    [InlineData("/css/gctl-shell.css")]
    [InlineData("/lib/jquery-validation-unobtrusive/dist/jquery.validate.unobtrusive.min.js")]
    public async Task SharedUiAssets_AreServed(string path)
    {
        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SharedComponentsPage_RedirectsUnauthenticatedVisitorsToLogin()
    {
        var response = await client.GetAsync("/Components");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

}
