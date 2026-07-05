using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class BattleManager : MonoBehaviour
{
    public TMP_Text playerHPText;
    public TMP_Text enemyHPText;
    public TMP_Text enemyNameText;

    public GameObject damageTextPrefab;
    public Canvas battleCanvas;

    public Slider playerHPBar;
    public Slider enemyHPBar;

    public SpriteRenderer playerSpriteRenderer;
    public SpriteRenderer enemySpriteRenderer;

    public Transform playerBattleTransform;
    public Transform enemyBattleTransform;

    public Sprite deathWalkerSprite;
    public Sprite rotHeadSprite;
    public Sprite vesperionSprite;
    public Sprite fantasmaSprite;
    public Sprite bossSprite;

    public AudioSource audioSource;

    public AudioClip playerAttackSound;
    public AudioClip enemyAttackSound;
    public AudioClip hitSound;
    public AudioClip victorySound;
    public AudioClip defeatSound;

    Vector3 playerOriginalPos;
    Vector3 enemyOriginalPos;

    bool isTurnRunning = false;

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
            enemySpriteRenderer.sprite = deathWalkerSprite;
        }
        else if (GameManager.currentEncounter == "Enemigos2")
        {
            enemyName = "RotHeads";
            enemyHP = 60;
            enemyDamage = 8;
            enemySpriteRenderer.sprite = rotHeadSprite;
        }
        else if (GameManager.currentEncounter == "Enemigos3")
        {
            enemyName = "Vesperiones";
            enemyHP = 90;
            enemyDamage = 10;
            enemySpriteRenderer.sprite = vesperionSprite;
        }
        else if (GameManager.currentEncounter == "Enemigos4")
        {
            enemyName = "Death Walkers Elite"; // Provisional
            enemyHP = 110;
            enemyDamage = 12;
            enemySpriteRenderer.sprite = fantasmaSprite;
        }
        else if (GameManager.currentEncounter == "BossFinal")
        {
            enemyName = "Monster Boss";
            enemyHP = 180;
            enemyDamage = 15;
            enemySpriteRenderer.sprite = bossSprite;
        }
        UpdateUI();

        playerHPBar.maxValue = playerHP;
        playerHPBar.value = playerHP;

        enemyHPBar.maxValue = enemyHP;
        enemyHPBar.value = enemyHP;

        playerOriginalPos = playerBattleTransform.position;
        enemyOriginalPos = enemyBattleTransform.position;
    }
    public void AttackEnemy()
    {
        if (isTurnRunning)
            return;

        StartCoroutine(PlayerTurn());
    }
    IEnumerator PlayerTurn()
    {
        isTurnRunning = true;

        audioSource.PlayOneShot(playerAttackSound);
        yield return StartCoroutine(PlayerAttackAnimation());

        enemyHP -= playerDamage;
        ShowDamageText(playerDamage, enemyBattleTransform);
        if (enemyHP < 0)
            enemyHP = 0;

        UpdateUI();

        StartCoroutine(FlashSprite(enemySpriteRenderer));
        audioSource.PlayOneShot(hitSound);
        yield return StartCoroutine(ShakeTransform(enemyBattleTransform));

        if (enemyHP <= 0)
        {
            Debug.Log("Victoria");

            audioSource.PlayOneShot(victorySound);

            GameManager.completedEncounters.Add(GameManager.currentEncounter);

            yield return new WaitForSeconds(0.5f);

            SceneManager.LoadScene("MapaBosque");

            isTurnRunning = false;
            yield break;
        }

        yield return new WaitForSeconds(0.3f);

        EnemyAttack();

        isTurnRunning = false;
    }
    void EnemyAttack()
    {
        StartCoroutine(EnemyTurn());
    }
    IEnumerator EnemyTurn()
    {
        audioSource.PlayOneShot(enemyAttackSound);
        yield return StartCoroutine(EnemyAttackAnimation());

        playerHP -= enemyDamage;
        if (playerHP < 0)
            playerHP = 0;

        UpdateUI();

        audioSource.PlayOneShot(hitSound);
        yield return StartCoroutine(ShakeTransform(playerBattleTransform));

        if (playerHP <= 0)
        {
            Debug.Log("Derrota");

            audioSource.PlayOneShot(defeatSound);

            yield return new WaitForSeconds(0.5f);

            SceneManager.LoadScene("MapaBosque");
        }
    }
    void UpdateUI()
    {
        playerHPText.text = "HP: " + playerHP;
        enemyHPText.text = "HP: " + enemyHP;
        enemyNameText.text = enemyName;

        playerHPBar.value = playerHP;
        enemyHPBar.value = enemyHP;
    }
    IEnumerator PlayerAttackAnimation()
    {
        Vector3 startPos = playerOriginalPos;

        Vector3 direction = (enemyBattleTransform.position - playerBattleTransform.position).normalized;
        Vector3 attackPos = enemyBattleTransform.position - direction * 1.2f;

        float moveSpeed = 27f;

        while (Vector3.Distance(playerBattleTransform.position, attackPos) > 0.01f)
        {
            playerBattleTransform.position = Vector3.MoveTowards(
                playerBattleTransform.position,
                attackPos,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        yield return new WaitForSeconds(0.18f);

        while (Vector3.Distance(playerBattleTransform.position, startPos) > 0.01f)
        {
            playerBattleTransform.position = Vector3.MoveTowards(
                playerBattleTransform.position,
                startPos,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        playerBattleTransform.position = startPos;
    }
    IEnumerator EnemyAttackAnimation()
    {
        Vector3 startPos = enemyOriginalPos;

        Vector3 direction = (playerBattleTransform.position - enemyBattleTransform.position).normalized;
        Vector3 attackPos = playerBattleTransform.position - direction * 1.2f;

        float moveSpeed = 22f;

        while (Vector3.Distance(enemyBattleTransform.position, attackPos) > 0.01f)
        {
            enemyBattleTransform.position = Vector3.MoveTowards(
                enemyBattleTransform.position,
                attackPos,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        yield return new WaitForSeconds(0.18f);

        while (Vector3.Distance(enemyBattleTransform.position, startPos) > 0.01f)
        {
            enemyBattleTransform.position = Vector3.MoveTowards(
                enemyBattleTransform.position,
                startPos,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        enemyBattleTransform.position = startPos;
    }
    IEnumerator ShakeTransform(Transform target)
    {
        Vector3 originalPos = target.position;

        float duration = 0.15f;
        float strength = 0.08f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-strength, strength);
            float y = Random.Range(-strength, strength);

            target.position = originalPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        target.position = originalPos;
    }
    IEnumerator FlashSprite(SpriteRenderer spriteRenderer)
    {
        Color originalColor = spriteRenderer.color;

        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.08f);

        spriteRenderer.color = originalColor;
    }
    IEnumerator PlayerHitAnimation()
    {
        playerBattleTransform.position += Vector3.left * 0.25f;

        yield return new WaitForSeconds(0.08f);

        playerBattleTransform.position = playerOriginalPos;
    }
    void ShowDamageText(int damage, Transform target)
    {
        GameObject textObj = Instantiate(damageTextPrefab, battleCanvas.transform);

        RectTransform rect = textObj.GetComponent<RectTransform>();

        rect.position = Camera.main.WorldToScreenPoint(target.position + new Vector3(0f, 0.8f, 0));

        TMP_Text text = textObj.GetComponent<TMP_Text>();
        text.text = "-" + damage.ToString();

        Destroy(textObj, 0.8f);
    }
}