using Microsoft.Playwright;
using System.Threading.Tasks;

namespace OrangeHRM.Playwright.Tests.Pages
{
    public class DashboardPage : BasePage
    {
        // Ejemplos de widgets/elementos del dashboard
        private readonly string DashboardHeader = "h6:has-text('Dashboard')";
        private readonly string UserMenu = ".oxd-userdropdown"; // avatar arriba derecha
        private readonly string LogoutItem = "a:has-text('Logout')";

        public DashboardPage(IPage page) : base(page) { }

        public async Task WaitLoadedAsync() =>
            await WaitVisibleAsync(DashboardHeader);

        public async Task LogoutAsync()
        {
            await Page.ClickAsync(UserMenu);
            await Page.ClickAsync(LogoutItem);
        }
    }
}
