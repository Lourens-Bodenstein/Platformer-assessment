using UnityEngine;
using TMPro;

public class SignPost : MonoBehaviour
{
    [Header("UI Reference")]
    public TextMeshProUGUI signBoardText;

    [Header("Message Settings")]
    [TextArea(3, 10)]
    public string message = "This text is on the board!";
    public float displayDuration = 3f;

    private bool isPlayerNearby;

    void Start()
    {
        if (signBoardText != null) signBoardText.text = "";
    }

    void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            ShowText();
        }
    }

    void ShowText()
    {
        signBoardText.text = message;
        CancelInvoke(nameof(ClearText));
        Invoke(nameof(ClearText), displayDuration);
    }

    void ClearText()
    {
        signBoardText.text = "";
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isPlayerNearby = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            ClearText();
        }
    }
}