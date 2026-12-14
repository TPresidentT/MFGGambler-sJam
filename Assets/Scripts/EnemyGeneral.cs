using System.Collections;
using UnityEngine;

public class EnemyGeneral : MonoBehaviour
{
    public int healthMaxBase;
    private int healthMax;
    private int healthCurrent;
    private float moveSpeed = 0.75f;
    private bool enemyKilled;
    private Transform playerTransform;
    private SpriteRenderer spriteRenderer;
    new private Rigidbody2D rigidbody;
    private Animator animator;
    private GameManagerGeneral gameManagerGeneral;
    private EnemySpawning enemySpawning;
    [SerializeField] private AudioClip enemyDeath;
    [SerializeField] private GameObject damageNumber;

    private void Awake()
    {
        //Set variables
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        //Functions and coroutines
        SetHealth();
    }

    private void FixedUpdate()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        bool inAttackRange = false;
        if (TryGetComponent<EnemyAttackClose>(out EnemyAttackClose enemyAttackClose)) { inAttackRange = distanceToPlayer <= enemyAttackClose.attackRange; }
        else if (TryGetComponent<EnemyAttackFar>(out EnemyAttackFar enemyAttackFar)) { inAttackRange = distanceToPlayer <= enemyAttackFar.attackRange; }

        Vector3 directionToPlayer = (playerTransform.position - transform.position).normalized;
        if (!inAttackRange)
        {
            //Move towards player
            rigidbody.MovePosition(transform.position + (directionToPlayer * moveSpeed * Time.deltaTime));
        }

        //Face player
        if (directionToPlayer.x > 0) { spriteRenderer.flipX = false; }
        else if (directionToPlayer.x < 0) { spriteRenderer.flipX = true; }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            Destroy(collision.gameObject);
            DamageEnemy(collision.GetComponent<BulletGeneral>().bulletDamage, collision.transform.right);
        }
    }

    public void Initialise(GameObject player, GameManagerGeneral gameManagerGeneralScript, EnemySpawning enemySpawningScript)
    {
        playerTransform = player.transform;
        gameManagerGeneral = gameManagerGeneralScript;
        enemySpawning = enemySpawningScript;

        if (TryGetComponent<EnemyAttackClose>(out EnemyAttackClose enemyAttackShort)) { enemyAttackShort.playerTransform = playerTransform; }
        else if (TryGetComponent<EnemyAttackFar>(out EnemyAttackFar enemyAttackFar))
        {
            enemyAttackFar.playerTransform = playerTransform;
            enemyAttackFar.bulletParent = playerTransform.GetChild(0).GetComponent<PlayerShooting>().bulletParent;
        }
    }

    private void SetHealth()
    {
        float healthMultiplier = 1.25f;
        //float multiplierThisRound = Mathf.Max((float)(GameManagerGeneral.currentRound - 1) * healthMultiplier, 1f);
        float multiplierThisRound = Mathf.Pow(healthMultiplier, GameManagerGeneral.currentRound - 1);
        healthMax = (int)((float)healthMaxBase * multiplierThisRound);
        healthCurrent = healthMax;
    }

    private void DamageEnemy(int bulletDamage, Vector3 knockbackDirection)
    {
        if (healthCurrent - bulletDamage > 0)
        {
            healthCurrent -= bulletDamage;
            animator.SetTrigger("enemyHurt");
            StartCoroutine(KnockbackEnemy(knockbackDirection));
        }
        else
        {
            if (!enemyKilled) { KillEnemy(); }
        }

        //Create damage number
        Transform worldSpaceUI = transform.GetChild(0);
        float textOffsetValue = 0.25f;
        Vector3 textOffset = new Vector3(Random.Range(-textOffsetValue, textOffsetValue), 0f, 0f);
        var newDamageNumber = Instantiate(damageNumber, worldSpaceUI.position + textOffset, transform.rotation, worldSpaceUI);
        newDamageNumber.GetComponent<TMPro.TextMeshProUGUI>().text = bulletDamage.ToString();
    }

    public IEnumerator KnockbackEnemy(Vector3 knockbackDirection)
    {
        float knockbackDistance = 0.25f;
        float knockbackTime = 0.05f;
        Vector3 startPosition = transform.position;
        Vector3 positionAfterKnockback = transform.position + (knockbackDirection * knockbackDistance);

        float timePassed = 0f;

        while (timePassed < knockbackTime)
        {
            yield return null;
            timePassed += Time.deltaTime;
            transform.position = Vector3.Lerp(startPosition, positionAfterKnockback, timePassed / knockbackTime);
        }
    }

    private void KillEnemy()
    {
        enemyKilled = true;
        gameManagerGeneral.IncreaseProgressKills();
        enemySpawning.enemyCount -= 1;
        SoundEffectManager.instance.PlaySoundEffect(enemyDeath, 1f);
        Destroy(gameObject);
    }
}
