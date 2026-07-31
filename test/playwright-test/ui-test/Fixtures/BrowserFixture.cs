using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace playwright.ui.Fixtures;

public class BrowserFixture : PageTest
{
  public override BrowserNewContextOptions ContextOptions()
  {
    return new BrowserNewContextOptions
    {
      BaseURL = "https://parabank.parasoft.com",
      ViewportSize = new ViewportSize { Width = 1280, Height = 720 },
      IgnoreHTTPSErrors = true
    };
  }
}
