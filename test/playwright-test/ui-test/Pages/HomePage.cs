using Microsoft.Playwright;

namespace playwright.ui.Pages;

public class HomePage(IPage page)
{
  private readonly IPage page = page;

  public ILocator Logo => page.Locator("#logo");


  public async Task GotoAsync() =>
      await page.GotoAsync("/parabank/index.htm");

  public async Task<string> GetTitleAsync() =>
      await page.TitleAsync();
}
