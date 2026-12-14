using UnityEngine;
using UnityEngine.UI;

public class SetUserInterface : MonoBehaviour
{
    //Player health variables
    [SerializeField] private Sprite heartFull;
    [SerializeField] private Sprite heartEmpty;
    [SerializeField] private Transform playerHealth;

    [SerializeField] private TMPro.TextMeshProUGUI progressKillsText;
    [SerializeField] private Image crankUpProgress;
    [SerializeField] private TMPro.TextMeshProUGUI roundNumberText;

    //Upgrades variables
    [SerializeField] private Transform selectableUpgrades;
    [SerializeField] private Color[] rarityColors;

    private void Awake()
    {
        //Functions and coroutines
        SetProgressKillsUI();
        SetRoundNumberUI();
    }

    public void SetPlayerHealthUI(int healthCurrent, int healthMax)
    {
        for (int i = 0; i < playerHealth.childCount; i++)
        {
            //Show or hide heart
            if (i < healthMax) { playerHealth.GetChild(i).gameObject.SetActive(true); }
            else
            {
                playerHealth.GetChild(i).gameObject.SetActive(false);
                continue;
            }

            //Set heart full or empty
            if (healthCurrent > i) { playerHealth.GetChild(i).GetComponent<Image>().sprite = heartFull; }
            else { playerHealth.GetChild(i).GetComponent<Image>().sprite = heartEmpty; }
        }
    }

    public void SetProgressKillsUI(int progressKillsCurrent = 0)
    {
        progressKillsText.text = "Kills: " + progressKillsCurrent + "/" + GetComponent<GameManagerGeneral>().progressKillsNeeded;
    }

    public void SetCrankUpProgressUI(float timeToPowerupCurrent, float timeToPowerupMax)
    {
        crankUpProgress.fillAmount = timeToPowerupCurrent / timeToPowerupMax;
    }

    public void SetRoundNumberUI()
    {
        roundNumberText.text = GameManagerGeneral.currentRound.ToString();
    }

    public void SetUpgradesUI(UpgradeData[] upgradeChoices)
    {
        for (int i = 0; i < upgradeChoices.Length; i++)
        {
            selectableUpgrades.parent.gameObject.SetActive(true);

            //Set background color
            if (upgradeChoices[i].upgradeRarity == UpgradeRarity.Common) { selectableUpgrades.GetChild(i).GetChild(0).GetComponent<Image>().color = rarityColors[0]; }
            else if (upgradeChoices[i].upgradeRarity == UpgradeRarity.Rare) { selectableUpgrades.GetChild(i).GetChild(0).GetComponent<Image>().color = rarityColors[1]; }
            else { selectableUpgrades.GetChild(i).GetChild(0).GetComponent<Image>().color = rarityColors[2]; }

            selectableUpgrades.GetChild(i).GetChild(1).GetComponent<TMPro.TextMeshProUGUI>().text = upgradeChoices[i].upgradeRarity.ToString();
            selectableUpgrades.GetChild(i).GetChild(2).GetComponent<Image>().sprite = upgradeChoices[i].upgradeIcon;
            selectableUpgrades.GetChild(i).GetChild(3).GetComponent<TMPro.TextMeshProUGUI>().text = upgradeChoices[i].upgradeType.ToString();
            selectableUpgrades.GetChild(i).GetChild(4).GetComponent<TMPro.TextMeshProUGUI>().text = "Increases level of " + upgradeChoices[i].upgradeType + " by " + upgradeChoices[i].levelIncrease + ".";

        }
    }
}