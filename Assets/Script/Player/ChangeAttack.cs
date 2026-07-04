using UnityEngine;

public class ChangeAttack : MonoBehaviour
{
    [SerializeField] Player player;

    [SerializeField] GameObject attack;

    private void Start()
    {
        player = GetComponentInParent<Player>();
        attack = transform.Find("Attack").gameObject;
        attack.SetActive(false);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z) && player.currentAnimation != en_PlayerAnimation.Attack)
        {
            player.ChangeState(en_PlayerAnimation.Attack);
            player.isStationary = true;
            attack.SetActive(true);
        }
    }
    public void EndAttack()
    {
        attack.SetActive(false);
        player.isStationary = false;
    }
}
