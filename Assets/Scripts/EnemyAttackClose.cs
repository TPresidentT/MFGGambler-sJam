using System.Collections;
using UnityEngine;

public class EnemyAttackClose : MonoBehaviour
{
    public float attackRange;
    private float attackCooldown = 3.5f;
    private bool canAttack = true;
    [HideInInspector] public Transform playerTransform;
    private Animator animator;

    private void Awake()
    {
        //Set variables
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        float distanceFromPlayer = Vector3.Distance(transform.position, playerTransform.position);
        if (distanceFromPlayer <= attackRange && canAttack && !playerTransform.GetComponent<PlayerHealth>().damageInvulnerability)
        {
            playerTransform.GetComponent<PlayerHealth>().DamagePlayer();
            animator.SetTrigger("enemyAttack");
            StartCoroutine(WaitToAttack());
        }
    }

    private IEnumerator WaitToAttack()
    {
        canAttack = false;
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }
}
