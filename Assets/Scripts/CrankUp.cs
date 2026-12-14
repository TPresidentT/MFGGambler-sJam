using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public abstract class CrankUp
{
    [SerializeField] private Image crankUpImage;
    public abstract void CrankUpApply();
    public abstract void CrankUpRemove();
}

[Serializable]
public class CrankUpFireRate : CrankUp
{
    private float fireRateMultiplier = 3;
    private PlayerShooting playerShooting;

    public CrankUpFireRate(PlayerShooting playerShooting)
    {
        this.playerShooting = playerShooting;
    }

    public override void CrankUpApply()
    {
        playerShooting.timeBetweenShotsCurrent /= fireRateMultiplier;
    }

    public override void CrankUpRemove()
    {
        playerShooting.timeBetweenShotsCurrent *= fireRateMultiplier;
    }
}

[Serializable]
public class CrankUpProjectileCount : CrankUp
{
    private int baseProjectileCount;
    private PlayerShooting playerShooting;

    public CrankUpProjectileCount(PlayerShooting playerShooting)
    {
        this.playerShooting = playerShooting;
    }

    public override void CrankUpApply()
    {
        playerShooting.projectileCount = playerShooting.projectileCount * 3;
    }

    public override void CrankUpRemove()
    {
        playerShooting.projectileCount = playerShooting.projectileCount / 3;
    }
}