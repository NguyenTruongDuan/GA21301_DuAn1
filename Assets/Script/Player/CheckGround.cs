using UnityEngine;
using static Player;

public class CheckGround : MonoBehaviour
{
    [SerializeField] Player player;
    private void Start()
    {
        player = GetComponentInParent<Player>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            player.isGround = true;
        }         
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            player.isGround = false;
        }            
    }
}
