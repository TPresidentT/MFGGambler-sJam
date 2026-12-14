using System.Collections;
using UnityEngine;

public class EnemyAttackFar : MonoBehaviour
{
    public float attackRange;
    private float attackCooldown = 3.5f;
    private bool canAttack = true;
    [HideInInspector] public Transform playerTransform;
    [HideInInspector] public Transform bulletParent;
    public GameObject attackProjectile;

    private void Update()
    {
        float distanceFromPlayer = Vector3.Distance(transform.position, playerTransform.position);
        if (distanceFromPlayer <= attackRange && canAttack)
        {
            ShootBullet();
            StartCoroutine(WaitToAttack());
        }
    }

    private void ShootBullet()
    {
        Quaternion bulletDirection = Quaternion.FromToRotation(Vector3.right, (playerTransform.position - transform.position).normalized);
        Instantiate(attackProjectile, transform.position, bulletDirection, bulletParent);
    }

    private IEnumerator WaitToAttack()
    {
        canAttack = false;
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }
}
