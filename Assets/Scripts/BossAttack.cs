using UnityEngine;


public class BossAttack : MonoBehaviour
{
    public Collider2D playerCollider;
    public BattleManager battleManager;
    
    
    public float attackRange = 2.5f;
    public float attackInterval = 2f;
    public int attackDamage = 100;


    public BossProjectile projectilePrefab;
    public Transform projectileSpawnPoint;
    public ParticleSystem meleeEffect;


    public AudioSource audioSource;
    public AudioClip meleeSound;
    public AudioClip castSound;


    private Animator animator;
    private Collider2D bossCollider;
    private float timer;


    private void Start()
    {
        animator = GetComponent<Animator>();
        bossCollider = GetComponent<Collider2D>();
    }


    private void Update()
    {
        if (battleManager.playerHealth <=0 ||
            battleManager.enemyHealth <=0)
        {
            return;
        }


        timer += Time.deltaTime;


        if (timer >= attackInterval &&
            animator.GetCurrentAnimatorStateInfo(0).IsName("Idle") &&
            !animator.IsInTransition(0))
        {
            float distance = Vector2.Distance(
                playerCollider.bounds.center,
                bossCollider.bounds.center
                );


            if (distance <= attackRange)
            {
                animator.SetTrigger("Attack");
            }
            else
            {
                animator.SetTrigger("Cast");
            }


            timer = 0f;
        }
    }


    public void MeleeHit()
    {


        if (audioSource != null && meleeSound != null)
        {
            audioSource.PlayOneShot(meleeSound);
        }


        if (meleeEffect != null)
        {
            meleeEffect.Play();
        }


        float distance = Vector2.Distance(
            playerCollider.bounds.center,
            bossCollider.bounds.center
            );


        if (distance <= attackRange)
        {
            battleManager.PlayerGetHurt(attackDamage);
        }
    }


    public void CastProjectile()
    {
        if (battleManager.playerHealth <= 0 ||
            battleManager.enemyHealth <= 0)
        {
            return;
        }


        if (audioSource != null && castSound != null)
        {
            audioSource.PlayOneShot(castSound);
        }


        BossProjectile projectile = Instantiate(
            projectilePrefab,
            projectileSpawnPoint.position,
            Quaternion.identity
            );


        projectile.Initialize(
            battleManager,
            playerCollider,
            Vector2.left,
            attackDamage
            );
    }
}