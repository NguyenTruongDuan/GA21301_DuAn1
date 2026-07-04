using UnityEngine;

public class DamageReceiver : MonoBehaviour
{
    [SerializeField] NightBorne nightBorne;
    private void Awake()
    {
        nightBorne = GetComponent<NightBorne>();
    }
    public void Receiver(int damage)
    {
        nightBorne.en_NB_Current -= damage;
    }
}
