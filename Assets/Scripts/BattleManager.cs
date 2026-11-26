using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class BattleManager : MonoBehaviour
{
    public Animator playerAnimator;
    public Animator enemyAnimator;


    public int playerHealth = 1000;
    public int enemyHealth = 2000;


    public TextMeshProUGUI enemyHealthText;
    public GameObject gameOverPanel;


    public Image playerHealthBar;
    public Image enemyHealthBar;


    public ParticleSystem attackEffect;
    public ParticleSystem heavyAttackEffect;


    private void Start()
    {
        playerHealthBar.fillAmount = (float)playerHealth / 1000;
        enemyHealthBar.fillAmount = (float)enemyHealth / 2000;


        enemyHealthText.text = enemyHealth + "/2000";
    }


    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Attack1();
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            Attack2();
        }
    }


    public void Attack1()
    {     
            playerAnimator.SetTrigger("Attack_1");
            attackEffect.Play();
        
        
            if (enemyHealth > 0)
            {
              GetHurt(100);
            }
    }


    public void Attack2()
    {
            playerAnimator.SetTrigger("Attack_2");
            heavyAttackEffect.Play();

            if (enemyHealth > 0)
            {
              GetHurt(200);
            }
    }


    public void GetHurt(int damage)
    {
        enemyHealth -= damage;
        if (enemyHealth <= 0)
        {
            enemyHealth = 0;
            GameOver();
        }
        else
        {
            enemyAnimator.SetTrigger("Hurt");
        }

        enemyHealthText.text = enemyHealth + "/2000";
        enemyHealthBar.fillAmount = (float)enemyHealth /2000;
    }


    public void GameOver()
    {
        enemyAnimator.SetBool("Death", true);
        gameOverPanel.SetActive(true);
    }
}