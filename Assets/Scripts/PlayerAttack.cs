using UnityEngine;


public class PlayerAttack : MonoBehaviour
{
    public BattleManager battleManager;


    public Collider2D swordHitbox;
    public Collider2D heavyswordHitbox;
    public Collider2D enemyCollider;


    public AudioSource audioSource;
    public AudioClip attackSound;
    public AudioClip heavyAttackSound;


    public void Attack1Hit()


    {
        CheckHit(swordHitbox, 100, battleManager.attackEffect, attackSound);
    }

    public void Attack2Hit()
    {


        CheckHit(heavyswordHitbox, 200, battleManager.heavyAttackEffect, heavyAttackSound);
    }


        private void CheckHit(Collider2D hitbox, int damage, ParticleSystem effect, AudioClip sound)
    { 

        if (battleManager.playerHealth <= 0 ||
            battleManager.enemyHealth <= 0)
        {
            return;
        }


        Physics2D.SyncTransforms();


        if (audioSource != null && sound != null)
        {
            audioSource.PlayOneShot(sound);
        }


        if (effect != null)
        {
        effect.transform.position = hitbox.bounds.center;

        effect.Play();
        }

        if (hitbox.Distance(enemyCollider).isOverlapped)
        {
            battleManager.GetHurt(damage);
        }
    }

}