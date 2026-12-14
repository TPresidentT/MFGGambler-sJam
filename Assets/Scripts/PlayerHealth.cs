using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    private int healthMaxBase = 3;
    private int healthMax;
    private int healthCurrent;
    private float invulnerabilityDuration = 3f;
    [HideInInspector] public bool damageInvulnerability;
    private Animator animator;
    private PlayerMovement playerMovement;
    private PlayerShooting playerShooting;
    [SerializeField] private SetUserInterface setUserInterface;
    [SerializeField] private AudioClip playerHurt;
    [SerializeField] private AudioClip playerDeath;

    private void Awake()
    {
        SetUpgradableValues();

        //Set variables
        healthCurrent = healthMax;
        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
        playerShooting = transform.GetChild(0).GetComponent<PlayerShooting>();

        //Functions and coroutines
        setUserInterface.SetPlayerHealthUI(healthCurrent, healthMax);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet") && !damageInvulnerability)
        {
            Destroy(collision.gameObject);
            DamagePlayer();
        }
    }

    private void SetUpgradableValues()
    {
        healthMax = healthMaxBase + UpgradeManager.instance.upgradeLevels[0];
    }

    public void DamagePlayer()
    {
        healthCurrent -= 1;
        StartCoroutine(DamageInvulnerability());
        setUserInterface.SetPlayerHealthUI(healthCurrent, healthMax);

        if (healthCurrent > 0)
        {
            //Set player hurt animation
            animator.SetTrigger("playerHurt");
            playerMovement.StartCoroutine(playerMovement.StopMovement(0.35f));
            playerShooting.StartCoroutine(playerShooting.StopShooting(0.35f));

            SoundEffectManager.instance.PlaySoundEffect(playerHurt, 1f);
        }

        else { StartCoroutine(KillPlayer()); }
    }

    private IEnumerator DamageInvulnerability()
    {
        damageInvulnerability = true;
        yield return new WaitForSeconds(invulnerabilityDuration);
        damageInvulnerability = false;
    }

    private IEnumerator KillPlayer()
    {
        playerMovement.StartCoroutine(playerMovement.StopMovement(Mathf.Infinity));
        playerShooting.StartCoroutine(playerShooting.StopShooting(Mathf.Infinity));

        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(1.25f);

        Time.timeScale = 0.25f;
        animator.SetTrigger("playerDeath");
        SoundEffectManager.instance.PlaySoundEffect(playerDeath, 1f);
        yield return new WaitForSecondsRealtime(1.75f);

        Time.timeScale = 1f;
        GameManagerGeneral.currentRound = 1;

        //Reset upgrades
        UpgradeManager upgradeManagerInstance = UpgradeManager.instance;
        for (int i = 0; i < upgradeManagerInstance.upgradeLevels.Length; i++) { upgradeManagerInstance.upgradeLevels[i] = 0; }

        SceneManager.LoadScene(0);
    }
}
