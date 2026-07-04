using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using static Player;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] Rigidbody2D rb_2d;
    [SerializeField] float jumpHeight = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponentInParent<Player>();
        rb_2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player.isGround && Input.GetKeyDown(KeyCode.Space) && !player.isStationary)
            Jumping();

    }
    void Jumping()
    {
        player.isGround = false;
        player.ChangeState(en_PlayerAnimation.Jump);
        rb_2d.AddForce(jumpHeight * Vector2.up, ForceMode2D.Impulse);
    }
}
