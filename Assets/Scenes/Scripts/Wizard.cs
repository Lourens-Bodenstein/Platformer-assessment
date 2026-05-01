using UnityEngine;
using TMPro; // Use TMPro if your wizard text is also TextMeshPro

public class Wizard : MonoBehaviour, IInteractable
{
    public TMP_Text wizardSpeechText;
    public int requiredInventory = 1;

    public void Interact()
    {
        // Look for CollManager
        CollManager inventory = FindFirstObjectByType<CollManager>();

        if (inventory != null)
        {
            // Check 'Collections' variable from your CollManager script
            if (inventory.Collections >= requiredInventory)
            {
                wizardSpeechText.text = "Congratulations! You Finished FA2";
                wizardSpeechText.color = Color.green;
            }
            else
            {
                wizardSpeechText.text = "I need " + requiredInventory + " Pineapples!";
                wizardSpeechText.color = Color.red;
            }

            Invoke("ClearText", 3f);
        }
    }

    void ClearText() { wizardSpeechText.text = ""; }
}