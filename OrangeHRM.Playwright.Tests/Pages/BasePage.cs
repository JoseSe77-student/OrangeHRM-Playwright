using Microsoft.Playwright;
using System.Threading.Tasks;

namespace OrangeHRM.Playwright.Tests.Pages
{
    public abstract class BasePage
    {
        protected readonly IPage Page;
        protected BasePage(IPage page) => Page = page;

        public string Url => Page.Url;

        // Espera visible
        protected Task WaitVisibleAsync(string selector) =>
            Page.Locator(selector).WaitForAsync(new() { State = WaitForSelectorState.Visible });
    }
}
