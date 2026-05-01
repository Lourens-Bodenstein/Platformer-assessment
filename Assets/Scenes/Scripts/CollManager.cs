using UnityEngine;
using TMPro;

public class CollManager : MonoBehaviour
{
    public int Collections;
    public TMP_Text invText;

    void Start()
    {
        invText.text = "Inventory: " + Collections;
    }

    public void ChangeInv(int amount)
    {
        Collections += amount;
        invText.text = "Inventory: " + Collections;
    }
}
