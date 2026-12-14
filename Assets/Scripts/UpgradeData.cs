using UnityEngine;

[CreateAssetMenu(fileName = "Upgrade Data", menuName = "Scriptable Objects / Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    public UpgradeType upgradeType;
    public UpgradeRarity upgradeRarity;
    public int levelIncrease;
    public Sprite upgradeIcon;
}

public enum UpgradeType
{
    Health,
    Damage,
    FireRate,
    ProjectileCount
}

public enum UpgradeRarity
{
    Common,
    Rare,
    Legendary
}