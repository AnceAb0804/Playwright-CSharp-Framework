using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Playwright_CSharp_Framework.Tests;
public class LoginTests : PageTest
{
    [Test]
    public async Task VerifyValidLogin()
    {
        await Page.GotoAsync("https://www.saucedemo.com/");
        // Find username field
        var username = Page.GetByPlaceholder("UserName");
        await username.FillAsync("standard_user");
        // add the password
        var password = Page.GetByPlaceholder("Password");
        await password.FillAsync("secret_sauce");
        // locate and click login button
        var loginButton = Page.Locator("#login-button");
        await loginButton.ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("inventory"));

    }
}


