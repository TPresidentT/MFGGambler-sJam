using UnityEngine;

public class BulletGeneral : MonoBehaviour
{
    public float moveSpeed;
    [HideInInspector] public int bulletDamage;

    private void Update()
    {
        transform.position += transform.right * moveSpeed * Time.deltaTime;
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
