using UnityEngine;

public class Pineapple : MonoBehaviour
{
    public CollManager collManager;
   public void OnTriggerEnter2D(Collider2D collision)
    {
        collManager.ChangeInv(1);
        Destroy(gameObject);
    }
}
