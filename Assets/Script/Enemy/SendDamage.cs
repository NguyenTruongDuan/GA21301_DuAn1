using UnityEngine;

public class SendDamage : MonoBehaviour
{
    [SerializeField] NightBorne nightBorne;
    private void Start()
    {
        nightBorne = GetComponentInParent<NightBorne>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            nightBorne.player = collision.transform;
        }
    }
}
