using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace PlaywrightNUnitDotnet10;

public class BaseTests : PageTest
{
    protected Uri RootUri { get; private set; } = new("https://localhost:45039");

    public override BrowserNewContextOptions ContextOptions()
    {
        var options = base.ContextOptions() ?? new();
        options.ColorScheme = ColorScheme.Light;
        options.ViewportSize = new()
        {
            Height = 1920,
            Width = 1080
        };
        options.BaseURL = RootUri.ToString();
        options.IgnoreHTTPSErrors = true;

        return options;
    }
}

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class HomePageTests : BaseTests
{
    [Test]
    public async Task User_Can_Visit_Home_Page_And_View_Content()
    {
        TestContext.Out.WriteLine("Navigate to home page");

        _ = await Page.GotoAsync("/");

        TestContext.Out.WriteLine("Validate content renders");

        await Expect(Page.Locator("#gridsection-updates")).ToBeVisibleAsync();
        await Expect(Page.Locator(".error-hero")).Not.ToBeVisibleAsync();
    }
}
