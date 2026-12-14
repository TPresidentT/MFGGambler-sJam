using UnityEngine;
using UnityEngine.SceneManagement;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager instance;

    [HideInInspector] public int[] upgradeLevels = new int[4];
    [SerializeField] private UpgradeData[] allUpgrades;
    [HideInInspector] public UpgradeData[] upgradeChoices = new UpgradeData[3];

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void SetUpgradeChoices()
    {
        for (int i = 0; i < upgradeChoices.Length; i++)
        {
            upgradeChoices[i] = allUpgrades[Random.Range(0, allUpgrades.Length)];
        }
    }

    public void ApplyUpgrade(int upgradeChoice)
    {
        UpgradeData upgradeToApply = upgradeChoices[upgradeChoice];
        int upgradeIndex = -1;

        switch (upgradeToApply.upgradeType)
        {
            case UpgradeType.Health: upgradeIndex = 0; break;
            case UpgradeType.Damage: upgradeIndex = 1; break;
            case UpgradeType.FireRate: upgradeIndex = 2; break;
            case UpgradeType.ProjectileCount: upgradeIndex = 3; break;
        }
        upgradeLevels[upgradeIndex] += upgradeToApply.levelIncrease;

        GameManagerGeneral.currentRound += 1;
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); Debug.Log("Load scene");
    }
}
