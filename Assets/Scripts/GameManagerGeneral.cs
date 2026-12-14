using System.Collections;
using UnityEngine;

public class GameManagerGeneral : MonoBehaviour
{
    public static int currentRound;
    private int progressKillsBase = 20;
    [HideInInspector] public int progressKillsNeeded;
    private int progressKillsCurrent;
    private float progressKillsMultiplier = 1.35f;
    private float timeToCrankUpMax = 25f;
    private float timeToCrankUpCurrent;
    private float crankUpDuration = 5f;
    private bool crankUpInProgress;
    private bool levelWinInProgress;
    private CrankUp[] allCrankUps;
    private SetUserInterface setUserInterface;
    [SerializeField] private AudioClip crankUp;

    private void Awake()
    {
        //Set variables
        if (currentRound <= 0) { currentRound = 1; }
        progressKillsNeeded = (int)((float)progressKillsBase * Mathf.Pow(progressKillsMultiplier, currentRound - 1));
        PlayerShooting playerShooting = GetComponent<EnemySpawning>().player.transform.GetChild(0).GetComponent<PlayerShooting>();
        allCrankUps = new CrankUp[] { new CrankUpFireRate(playerShooting), new CrankUpProjectileCount(playerShooting) };
        setUserInterface = GetComponent<SetUserInterface>();
    }

    private void Update()
    {
        if (!crankUpInProgress)
        {
            timeToCrankUpCurrent += Time.deltaTime;
            GetComponent<SetUserInterface>().SetCrankUpProgressUI(timeToCrankUpCurrent, timeToCrankUpMax);
        }

        if (timeToCrankUpCurrent >= timeToCrankUpMax) { StartCoroutine(RandomCrankUp()); }
    }

    public void IncreaseProgressKills()
    {
        progressKillsCurrent += 1;
        setUserInterface.SetProgressKillsUI(progressKillsCurrent);

        if (progressKillsCurrent >= progressKillsNeeded && !levelWinInProgress) { StartCoroutine(LevelWin()); }
    }

    private IEnumerator RandomCrankUp()
    {
        timeToCrankUpCurrent = 0;
        crankUpInProgress = true;

        int crankUpToApply = Random.Range(0, allCrankUps.Length);
        allCrankUps[crankUpToApply].CrankUpApply();
        SoundEffectManager.instance.PlaySoundEffect(crankUp, 1f);

        float crankUpTimeCurrent = 0;
        while (crankUpTimeCurrent < crankUpDuration)
        {
            yield return null;
            crankUpTimeCurrent += Time.deltaTime;
            setUserInterface.SetCrankUpProgressUI((crankUpDuration - crankUpTimeCurrent), crankUpDuration);
        }
        allCrankUps[crankUpToApply].CrankUpRemove();
        crankUpInProgress = false;
    }

    private IEnumerator LevelWin()
    {
        levelWinInProgress = true;

        Time.timeScale = 0.15f;
        yield return new WaitForSecondsRealtime(2.25f);

        Time.timeScale = 0;
        UpgradeManager.instance.SetUpgradeChoices();
        setUserInterface.SetUpgradesUI(UpgradeManager.instance.upgradeChoices);
    }

    public void UpgradeSelectButton(int buttonSelected)
    {
        UpgradeManager.instance.ApplyUpgrade(buttonSelected);
    }
}
