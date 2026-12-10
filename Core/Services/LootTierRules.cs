namespace TerminallyOnlineRpg.Core.Services;


public class LootTierRules()
{
    public static int GetWeaponTier(int swordDamage)
    {
        if (swordDamage <= 20)
        {
            int weaponTier = 1;
            return weaponTier;
        }
        else if (swordDamage <= 32)
        {
            int weaponTier = 2;
            return weaponTier;
        }
        else
        {
            int weaponTier = 3;
            return weaponTier;
        }
    }
    public static int GetArmorTier(int armorDefense)
    {
        if (armorDefense <= 3)
        {
            int armorTier = 1;
            return armorTier;
        }
        else if (armorDefense <= 7)
        {
            int armorTier = 2;
            return armorTier;
        }
        else
        {
            int armorTier = 3;
            return armorTier;
        }
    }
}