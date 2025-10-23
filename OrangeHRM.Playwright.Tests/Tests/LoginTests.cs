using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using OrangeHRM.Playwright.Tests.Fixtures;
using OrangeHRM.Playwright.Tests.Pages;
using Xunit;

namespace OrangeHRM.Playwright.Tests.Tests
{
    [Collection("e2e")]
    public class LoginTests : PageTest
    {
        private readonly PlaywrightFixture _fx;

        public LoginTests(PlaywrightFixture fx)
        {
            _fx = fx;
        }

        private async Task<IPage> NewPageAsync() =>
            await _fx.Browser.NewPageAsync(new BrowserNewPageOptions
            {
                ViewportSize = new() { Width = 1366, Height = 768 }
            });

        [Fact(DisplayName = "TC01 - Login exitoso muestra el Dashboard")]
        public async Task Login_Success_ShowsDashboard()
        {
            var page = await NewPageAsync();

            var login = new LoginPage(page);
            await login.GotoAsync(_fx.Settings.baseUrl);
            await login.LoginAsync(_fx.Settings.username, _fx.Settings.password);

            var dashboard = new DashboardPage(page);
            await dashboard.WaitLoadedAsync();

            page.Url.Should().Contain("/dashboard");
        }

        [Fact(DisplayName = "TC02 - Login inválido muestra 'Invalid credentials'")]
        public async Task Login_Invalid_ShowsError()
        {
            var page = await NewPageAsync();

            var login = new LoginPage(page);
            await login.GotoAsync(_fx.Settings.baseUrl);
            await login.LoginAsync("Admin", "badpassword");

            await Expect(page.Locator(".oxd-alert-content-text")).ToContainTextAsync("Invalid credentials");
        }

        [Fact(DisplayName = "TC03 - Navegar a Admin > Users y buscar 'Admin' devuelve resultados")]
        public async Task Admin_Search_AdminUser_ReturnsRows()
        {
            var page = await NewPageAsync();

            var login = new LoginPage(page);
            await login.GotoAsync(_fx.Settings.baseUrl);
            await login.LoginAsync(_fx.Settings.username, _fx.Settings.password);

            var admin = new AdminUsersPage(page);
            await admin.NavigateAsync(_fx.Settings.baseUrl);
            await admin.SearchUserAsync("Admin");

            var rowsCount = await admin.ResultRows().CountAsync();
            rowsCount.Should().BeGreaterThan(0);
        }
    }
}
