using UnityEngine;


public class BossProjectile : MonoBehaviour
{
    public float speed = 4f;


    private BattleManager battleManager;
    private Collider2D playerCollider;
    private int damage;
    private bool hasHit;


    public void Initialize(BattleManager manager,
        Collider2D target, Vector2 direction, int attackDamage)
    {
        battleManager = manager;
        playerCollider = target;
        damage = attackDamage;


        GetComponent<Rigidbody2D>().linearVelocity =
            direction.normalized * speed;


        Destroy(gameObject, 6f);
    }


    private void Update()
    {
        if (battleManager != null &&
            (battleManager.playerHealth <= 0 ||
            battleManager.enemyHealth <= 0))
        {
            Destroy(gameObject);
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
       if (other == playerCollider && !hasHit)
        {
            hasHit = true;
            battleManager.PlayerGetHurt(damage);
            Destroy(gameObject);
        }
    }
}