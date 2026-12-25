using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public Animator playerAnimator;
    public Animator enemyAnimator;


    public int playerHealth = 1000;
    public int enemyHealth = 2000;


    public TextMeshProUGUI playerHealthText;
    public TextMeshProUGUI enemyHealthText;


    public GameObject victoryPanel;
    public GameObject defeatPanel;


    public Image playerHealthBar;
    public Image enemyHealthBar;


    public ParticleSystem attackEffect;
    public ParticleSystem heavyAttackEffect;


    private void Start()
    {
        playerHealthBar.fillAmount = (float)playerHealth / 1000;
        enemyHealthBar.fillAmount = (float)enemyHealth / 2000;


        playerHealthText.text = playerHealth + "/1000";
        enemyHealthText.text = enemyHealth + "/2000";



        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);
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


        if (playerHealth <= 0 || enemyHealth <= 0)
        {
            return;
        }


            playerAnimator.SetTrigger("Attack_1");
    }


    public void Attack2()
    {


        if (playerHealth <= 0 || enemyHealth <= 0)
        {
            return;
        }


            playerAnimator.SetTrigger("Attack_2");
    }

        
    public void GetHurt(int damage)
    {


        if (playerHealth <= 0 || enemyHealth <= 0)
        {
            return;
        }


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


    public void PlayerGetHurt(int damage)
    {
        if (playerHealth <= 0)
        {
            return;
        }


        playerHealth -= damage;


        if (playerHealth <= 0)
        {
            playerHealth = 0;
            playerAnimator.SetBool("Death", true);


            GameOver();


        }
        else
        {
            playerAnimator.SetTrigger("Hurt");
        }


        playerHealthText.text = playerHealth + "/1000";
        playerHealthBar.fillAmount = (float)playerHealth / 1000;
    }


    public void GameOver()
    {


        PlayerMovement movement = playerAnimator.GetComponent<PlayerMovement>();


        if (movement != null)
        {
            movement.enabled = false;
        }


        Rigidbody2D rb = playerAnimator.GetComponent<Rigidbody2D>();


        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }


        playerAnimator.SetBool("Running", false);


        if (enemyHealth <= 0)
        {
            enemyAnimator.SetBool("Death", true);

            Invoke(nameof(ShowVictory), 2f);
        }
        else if (playerHealth <= 0)
        {
            Invoke(nameof(ShowDefeat), 2f);
        }
    }


    private void ShowVictory()
    {
        victoryPanel.SetActive(true);
    }


    private void ShowDefeat()
    {
        defeatPanel.SetActive(true);
    }


    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}