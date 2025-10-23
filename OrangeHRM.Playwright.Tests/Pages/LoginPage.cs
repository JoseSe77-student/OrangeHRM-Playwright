using Microsoft.Playwright;
using System.Threading.Tasks;

namespace OrangeHRM.Playwright.Tests.Pages
{
    public class LoginPage : BasePage
    {
        // Selectors (actuales en OrangeHRM demo)
        private readonly string UsernameInput = "input[name='username']";
        private readonly string PasswordInput = "input[name='password']";
        private readonly string LoginButton = "button:has-text('Login')";
        private readonly string ErrorToast = ".oxd-alert-content-text"; // “Invalid credentials”

        public LoginPage(IPage page) : base(page) { }

        public async Task GotoAsync(string baseUrl) =>
            await Page.GotoAsync($"{baseUrl}/web/index.php/auth/login");

        public async Task LoginAsync(string user, string pass)
        {
            await Page.FillAsync(UsernameInput, user);
            await Page.FillAsync(PasswordInput, pass);
            await Page.ClickAsync(LoginButton);
        }

        public ILocator ErrorMessage() => Page.Locator(ErrorToast);
    }
}
