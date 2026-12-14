using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    private float distanceFromPlayer = 0.2f;
    private Vector3 blasterOffset;

    //Damage variables
    private int bulletDamageBase = 1;
    private int bulletDamage;

    //Fire rare variables
    private float timeBetweenShotsBase = 0.15f;
    private float timeBetweenShots;
    [HideInInspector] public float timeBetweenShotsCurrent;
    private float fireRateMultiplier = 0.9f;

    //Projectile count variables
    private int projectileCountBase = 1;
    [HideInInspector] public int projectileCount;

    private bool canShoot = true;
    private Vector3 directionToMouse;
    private Transform player;
    public Transform bulletParent;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject playerBullet;
    [SerializeField] private EnemySpawning enemySpawning;
    [SerializeField] private AudioClip playerShoot;

    private void Start()
    {
        SetUpgradableValues();

        //Set variables
        blasterOffset = new Vector3(0f, -0.25f, 0f);
        timeBetweenShotsCurrent = timeBetweenShots;
        player = transform.parent;
        spriteRenderer = GetComponent<SpriteRenderer>();

        //Functions and coroutines
        StartCoroutine(WaitToShootBullet());
    }

    private void Update()
    {
        //Set weapon position
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 0));
        mouseWorldPosition.z = 0;
        directionToMouse = (mouseWorldPosition - (player.transform.position + blasterOffset)).normalized;
        transform.position = (player.transform.position + blasterOffset) + (directionToMouse * distanceFromPlayer);

        //Set weapon direction
        float angle = Mathf.Atan2(directionToMouse.y, directionToMouse.x) * Mathf.Rad2Deg;
        if (Mathf.Abs(angle) > 90) { spriteRenderer.flipY = true; }
        else { spriteRenderer.flipY = false; }
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void SetUpgradableValues()
    {
        bulletDamage = bulletDamageBase + UpgradeManager.instance.upgradeLevels[1];
        timeBetweenShots = timeBetweenShotsBase * (Mathf.Pow(fireRateMultiplier, UpgradeManager.instance.upgradeLevels[2]));
        projectileCount = projectileCountBase + UpgradeManager.instance.upgradeLevels[3];
    }

    private IEnumerator WaitToShootBullet()
    {
        yield return new WaitForSeconds(timeBetweenShotsCurrent);
        if (canShoot) { ShootBullet(); }
        else { StartCoroutine(WaitToShootBullet()); }
    }

    private void ShootBullet()
    {
        if (enemySpawning.enemyCount > 0)
        {
            float rotationChange = 5f;
            float startChange = (projectileCount - 1) * -(rotationChange / 2);

            for (int i = 0; i < projectileCount; i++)
            {
                float angleToMouse = Mathf.Atan2(directionToMouse.y, directionToMouse.x) * Mathf.Rad2Deg;
                float thisRotationChange = startChange + (rotationChange * i);
                Quaternion bulletDirection = Quaternion.Euler(0, 0, angleToMouse + thisRotationChange);

                var newBullet = Instantiate(playerBullet, transform.position, bulletDirection, bulletParent);
                newBullet.GetComponent<BulletGeneral>().bulletDamage = bulletDamage;
            }
            SoundEffectManager.instance.PlaySoundEffect(playerShoot, 0.5f);
        }

        StartCoroutine(WaitToShootBullet());
    }

    public IEnumerator StopShooting(float timeToStop)
    {
        canShoot = false;
        yield return new WaitForSeconds(timeToStop);
        canShoot = true;
    }
}
