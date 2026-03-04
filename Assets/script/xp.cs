using UnityEngine;

public class XpPickup : MonoBehaviour
{
    [SerializeField] int xpAmount = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            player p;
            if (collision.TryGetComponent<player>(out p))
            {
                p.takeexp(xpAmount);
                Destroy(gameObject);
            }
        }
    }
}