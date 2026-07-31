using playwright.ui.Fixtures;
using playwright.ui.Pages;

namespace playwright.ui.Tests;

[TestFixture]
public class HomePageTests : BrowserFixture
{
  [Test]
  public async Task Opens_HomePage_Successfully()
  {
    var homePage = new HomePage(Page);

    await homePage.GotoAsync();

    var title = await homePage.GetTitleAsync();
    Assert.That(title, Does.Contain("ParaBank"), $"Expected page title to contain 'ParaBank' but was '{title}'");
  }
}
