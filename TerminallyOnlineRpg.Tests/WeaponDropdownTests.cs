using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace TerminallyOnlineRpg.Tests;

public class WeaponDropdownTests : PageTest
{
    [Fact]
    public async Task WeaponDropdown_IsEnabled_AfterEquippingAnotherWeapon()
    {
        const string characterId = "test-character";
        const string daggerId = "tin-dagger";
        const string swordId = "rusty-sword";
        var equippedSwordId = daggerId;
        var inventory = new[]
        {
            new { id = daggerId, swordId = daggerId, name = "Tin Dagger", type = "weapon",
                level = 1, quantity = 1, damage = 8 },
            new { id = swordId, swordId, name = "Rusty Sword", type = "weapon",
                level = 1, quantity = 1, damage = 12 }
        };

        await Page.AddInitScriptAsync("""
            sessionStorage.setItem("terminally-online-rpg-token", "test-token");
            sessionStorage.setItem("terminally-online-rpg-user", "Test player");
            """);

        await Page.RouteAsync("https://rpg.test/**", async route =>
        {
            var path = new Uri(route.Request.Url).AbsolutePath;
            switch (path)
            {
                case "/":
                    await FulfillAssetAsync(route, "index.html", "text/html; charset=utf-8");
                    break;
                case "/css/game.css":
                    await FulfillAssetAsync(route, "game.css", "text/css");
                    break;
                case "/js/game.js":
                    await FulfillAssetAsync(route, "game.js", "text/javascript");
                    break;
                case "/StoreCharacters":
                    await route.FulfillAsync(new()
                    {
                        Json = new[]
                        {
                            new
                            {
                                id = characterId,
                                name = "Test Warrior",
                                characterClass = "Warrior",
                                level = 1,
                                hp = 300,
                                damage = 8,
                                swordId = equippedSwordId,
                                swordLevel = 1
                            }
                        }
                    });
                    break;
                case $"/StoreCharacters/{characterId}/inventory":
                    await route.FulfillAsync(new() { Json = inventory });
                    break;
                case $"/StoreCharacters/{characterId}/equipment/{swordId}/1" when route.Request.Method == "PUT":
                    equippedSwordId = swordId;
                    await route.FulfillAsync(new()
                    {
                        Json = new { swordName = "Rusty Sword", swordDamage = 12 }
                    });
                    break;
                case "/StoreMonsters":
                case "/Dungeons":
                    await route.FulfillAsync(new() { Json = Array.Empty<object>() });
                    break;
                case "/auth/features":
                    await route.FulfillAsync(new() { Json = new { gold = 0 } });
                    break;
                default:
                    await route.FulfillAsync(new() { Status = 404 });
                    break;
            }
        });

        await Page.GotoAsync("https://rpg.test/");
        var weaponDropdown = Page.GetByLabel("Choose a weapon");
        var equippedWeapon = Page.Locator("#equipped-weapon");
        await Expect(equippedWeapon).ToContainTextAsync("Equipped: Tin Dagger");

        await weaponDropdown.SelectOptionAsync(swordId);

        await Expect(equippedWeapon).ToContainTextAsync("Equipped: Rusty Sword");
        await Expect(weaponDropdown).ToHaveValueAsync(swordId);
        await Expect(weaponDropdown).ToBeEnabledAsync();
    }

    private static Task FulfillAssetAsync(IRoute route, string fileName, string contentType) =>
        route.FulfillAsync(new()
        {
            Path = Path.Combine(AppContext.BaseDirectory, "wwwroot", fileName),
            ContentType = contentType
        });
}
