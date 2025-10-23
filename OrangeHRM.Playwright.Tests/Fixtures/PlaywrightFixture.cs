using System.IO;
using System.Text.Json;
using Microsoft.Playwright;
using Xunit;

namespace OrangeHRM.Playwright.Tests.Fixtures
{
    public class TestSettings
    {
        public string baseUrl { get; set; } = "";
        public string username { get; set; } = "";
        public string password { get; set; } = "";
        public bool headless { get; set; } = true;
        public int slowMoMs { get; set; } = 0;
        public bool video { get; set; } = false;
        public bool trace { get; set; } = false;
    }

    [CollectionDefinition("e2e")]
    public class E2ECollection : ICollectionFixture<PlaywrightFixture> { }

    public class PlaywrightFixture : IAsyncLifetime
    {
        public IPlaywright PW { get; private set; } = default!;
        public IBrowser Browser { get; private set; } = default!;
        public TestSettings Settings { get; private set; } = default!;

        public async Task InitializeAsync()
        {
            // Carga settings
            var json = await File.ReadAllTextAsync(Path.Combine("Config", "TestSettings.json"));
            Settings = JsonSerializer.Deserialize<TestSettings>(json)!;

            PW = await Microsoft.Playwright.Playwright.CreateAsync();
            var launchOptions = new BrowserTypeLaunchOptions
            {
                Headless = Settings.headless,
                SlowMo = Settings.slowMoMs
            };
            Browser = await PW.Chromium.LaunchAsync(launchOptions);
        }

        public async Task DisposeAsync()
        {
            await Browser.CloseAsync();
            PW.Dispose();
        }
    }
}
