using playwright.ui.Fixtures;
using playwright.ui.Pages;

namespace playwright.ui.Tests;

[TestFixture]
public class HomePageTests : BrowserFixture
{
  /* 
   * Problem Statement
   * 1. Build the solution. Run the existing test and if it fails, fix it. 
   * 2. Open the website https://parabank.parasoft.com
   * 3. Write a playwright test for the below scenario
        a. Open website
        b. Navigate to Contact Us
        c. Enter 'abc' in Message text field
        d. Click on Send to Customer Care
        e. Validate the error messages like 'name is required' 
   * 
   * Note: Please use Hooks, Setup, Test Cleanup
   * 
   * Additional Scenario :
      a. Open website
      b. Click 'About Us'
      c. Validate the page title.
      d. Click parasoft.com
      e. Navigate to the other tab
      f. Click Products ---> dotTest ---> Click on that
      g. Click 'View All Integrations'
      h. Validate Title
   * 
   * 
   *  * Below is an example of an playwright test for your reference *
   */

  [Test]
  public async Task Opens_HomePage_Successfully()
  {
    var homePage = new HomePage(Page);

    await homePage.GotoAsync();

    var title = await homePage.GetTitleAsync();
    Assert.That(title, Does.Contain("ParaBank"), $"Expected page title to contain 'ParaBank' but was '{title}'");
  }

}
