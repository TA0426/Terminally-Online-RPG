namespace TerminallyOnlineRpg.Tests;

using TerminallyOnlineRpg.Core.Services;

public class LootTierRulesTests
{
    [Theory]
    [InlineData(20, 1)]
    [InlineData(21, 2)]
    [InlineData(32, 2)]
    [InlineData(33, 3)]

    public void SwordLootGivesCorrectTier(int swordDamage, int expectedTier) =>
        Assert.Equal(expectedTier, LootTierRules.GetWeaponTier(swordDamage));

    [Theory]
    [InlineData(-4, 1)]
    [InlineData(2, 1)]
    [InlineData(4, 2)]
    [InlineData(7, 2)]
    [InlineData(33, 3)]

    public void ArmorLootGivesCorrectTier(int armorDefense, int expectedTier) =>
        Assert.Equal(expectedTier, LootTierRules.GetArmorTier(armorDefense));
}