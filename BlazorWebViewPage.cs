using Microsoft.AspNetCore.Components.WebView.Maui;

namespace DocuPad;

public class BlazorWebViewPage : ContentPage
{
    public BlazorWebViewPage()
    {
        var blazorWebView = new BlazorWebView
        {
            HostPage = "wwwroot/index.html"
        };

        blazorWebView.RootComponents.Add(
            new RootComponent
            {
                Selector = "#app",
                ComponentType = typeof(DocuPad.Components.Routes)
            }
        );

        Content = blazorWebView;
    }
}
