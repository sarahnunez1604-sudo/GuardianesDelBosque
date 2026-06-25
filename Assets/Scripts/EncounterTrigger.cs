using UnityEngine;
using UnityEngine.SceneManagement;

public class EncounterTrigger : MonoBehaviour
{
    public string encounterName = "Enemigos1";
    public bool requiresAllStars = false;

    void Start()
    {
        if (GameManager.completedEncounters.Contains(encounterName))
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (requiresAllStars && !HasAllStars())
            {
                Debug.Log("Necesitas derrotar a los 4 enemigos antes de enfrentar al Boss.");
                return;
            }

            Debug.Log("Encuentro iniciado: " + encounterName);

            GameManager.currentEncounter = encounterName;

            SceneManager.LoadScene("Combate");
        }
    }

    bool HasAllStars()
    {
        return GameManager.completedEncounters.Contains("Enemigos1")
            && GameManager.completedEncounters.Contains("Enemigos2")
            && GameManager.completedEncounters.Contains("Enemigos3")
            && GameManager.completedEncounters.Contains("Enemigos4");
    }
}