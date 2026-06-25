using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public TMP_Text playerHPText;
    public TMP_Text enemyHPText;
    public TMP_Text enemyNameText;

    int playerHP = 100;
    int enemyHP = 50;

    int playerDamage = 10;
    int enemyDamage = 5;

    string enemyName = "Enemigo";

    void Start()
    {
        Debug.Log("Encuentro actual: " + GameManager.currentEncounter);
        if (GameManager.currentEncounter == "Enemigos1")
        {
            enemyName = "Death Walkers";
            enemyHP = 40;
            enemyDamage = 6;
        }
        else if (GameManager.currentEncounter == "Enemigos2")
        {
            enemyName = "RotHeads";
            enemyHP = 60;
            enemyDamage = 8;
        }
        else if (GameManager.currentEncounter == "Enemigos3")
        {
            enemyName = "Vesperiones";
            enemyHP = 90;
            enemyDamage = 10;
        }
        else if (GameManager.currentEncounter == "Enemigos4")
        {
            enemyName = "Death Walkers Elite"; // Provisional
            enemyHP = 110;
            enemyDamage = 12;
        }
        else if (GameManager.currentEncounter == "BossFinal")
        {
            enemyName = "Monster Boss";
            enemyHP = 180;
            enemyDamage = 15;
        }
        UpdateUI();
    }

    public void AttackEnemy()
    {
        enemyHP -= playerDamage;

        if (enemyHP < 0)
            enemyHP = 0;

        UpdateUI();

        if (enemyHP <= 0)
        {
            Debug.Log("Victoria");
            GameManager.completedEncounters.Add(GameManager.currentEncounter);
            SceneManager.LoadScene("MapaBosque");
            return;
        }

        EnemyAttack();
    }

    void EnemyAttack()
    {
        playerHP -= enemyDamage;

        if (playerHP < 0)
            playerHP = 0;

        UpdateUI();

        if (playerHP <= 0)
        {
            Debug.Log("Derrota");
            SceneManager.LoadScene("MapaBosque");
        }
    }

    void UpdateUI()
    {
        playerHPText.text = "HP: " + playerHP;
        enemyHPText.text = "HP: " + enemyHP;
        enemyNameText.text = enemyName;
    }
}