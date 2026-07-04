using UnityEngine;

public class Dam : MonoBehaviour
{
    [SerializeField] Player player;
    private void Awake()
    {
        player = GetComponentInParent<Player>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
            collision.GetComponentInParent<DamageReceiver>().Receiver(player.damge);
    }
}
