using UnityEngine;

public class HealItem : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.hearts += 1;
                health.UpdateHealthUI();
                Debug.Log("Healed! Current hearts: " + health.hearts);
            }

            Destroy(gameObject);
        }
    }
}
