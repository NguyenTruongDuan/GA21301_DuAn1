using UnityEngine;

public class DetectPlayer : MonoBehaviour
{
    [SerializeField] NightBorne nightBorne;
    private void Start()
    {
        nightBorne = GetComponentInParent<NightBorne>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            nightBorne.player = collision.transform;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            nightBorne.player = null;
        }
    }
}
