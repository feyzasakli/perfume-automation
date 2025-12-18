using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PerfumeTests
{
    public class Tests
    {
        [Test]
        public async Task SweetPerfumeSelection_ShouldShowCorrectPerfumes()
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new()
            {
                Headless = true
            });

            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            // 🔴 BURASI ÇOK ÖNEMLİ
            await page.GotoAsync("file:///Users/feyzasakli/perfume-automation/perfume-ui/index.html");

            await page.ClickAsync("#sweetBtn");

            var content = await page.TextContentAsync("#perfumeList");

            Assert.That(content, Does.Contain("YSL Black Opium"));
            Assert.That(content, Does.Contain("Lancôme La Vie Est Belle"));
            Assert.That(content, Does.Contain("Kayali Vanilla 28"));
        }
    }
}
