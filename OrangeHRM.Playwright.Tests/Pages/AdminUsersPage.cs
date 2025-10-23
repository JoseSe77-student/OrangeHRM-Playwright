using Microsoft.Playwright;
using System.Threading.Tasks;

namespace OrangeHRM.Playwright.Tests.Pages
{
    public class AdminUsersPage : BasePage
    {
        private ILocator UsersHeader => Page.GetByRole(AriaRole.Heading, new() { Name = "System Users" });

        private ILocator UsernameInput =>
            Page.Locator("//label[normalize-space()='Username']/ancestor::div[contains(@class,'oxd-input-group')]//input");
        private ILocator SearchButton => Page.GetByRole(AriaRole.Button, new() { Name = "Search" });
        private ILocator ResultsTableRows => Page.Locator(".oxd-table-body .oxd-table-card");

        public AdminUsersPage(IPage page) : base(page) { }

        public async Task NavigateAsync(string baseUrl)
        {
            await Page.GotoAsync($"{baseUrl}/web/index.php/admin/viewSystemUsers",
                new() { WaitUntil = WaitUntilState.NetworkIdle });

            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await UsersHeader.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 45000 });
        }

        public async Task SearchUserAsync(string username)
        {
            await UsernameInput.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
            await UsernameInput.FillAsync(username);
            await SearchButton.ClickAsync();
            await ResultsTableRows.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
        }

        public ILocator ResultRows() => ResultsTableRows;
    }
}
