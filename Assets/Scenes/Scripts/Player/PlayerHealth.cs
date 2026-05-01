using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int hearts = 3;
    public TMP_Text healthDisplay;
    public bool isInvincible = false;
    public float invincibilityDuration = 1.5f;

    void Start()
    {
        UpdateHealthUI(); // Show health as soon as the game starts
    }

    public void TakeDamage(int damage)
    {
        // 1. Check if the player is already "dead" (0 hearts)
        if (hearts <= 0)
        {
            ReloadLevel();
            return;
        }

        if (isInvincible) return;

        // 2. Reduce health
        hearts -= damage;
        UpdateHealthUI();
        Debug.Log("Hearts remaining: " + hearts);

        // 3. Handle the transition to 0 hearts
        if (hearts <= 0)
        {
            hearts = 0;
            Debug.Log("Out of hearts! Next hit will restart the level.");
        }
        else
        {
            StartCoroutine(BecomeInvincible());
        }
    }

    public void UpdateHealthUI()
    {
        if (healthDisplay != null)
        {
            healthDisplay.text = "Hearts: " + hearts.ToString();
        }
    }

    void ReloadLevel()
    {
        // Get the name of the current active scene and reload it
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    private IEnumerator BecomeInvincible()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }
}