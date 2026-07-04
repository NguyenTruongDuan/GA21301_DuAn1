using UnityEngine;
using static Player;
using static UnityEditor.Experimental.GraphView.GraphView;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] float inputHorizontal;
    [SerializeField] float speed = 2f;
    [SerializeField] Rigidbody2D rb_2D;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = transform.GetComponentInParent<Player>();
        rb_2D = transform.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player.isStationary || !player.isGround) return;
        this.inputHorizontal = Input.GetAxis("Horizontal");
        AnimMove();
        Direction();
        Move();
    }
    private void Move()
    {
        this.rb_2D.linearVelocity = new Vector2(inputHorizontal * speed, rb_2D.linearVelocity.y);
    }
    void Direction()
    {
        if (this.inputHorizontal > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (this.inputHorizontal < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }
    void AnimMove()
    {
        if (inputHorizontal == 0 )
            player.ChangeState(en_PlayerAnimation.Idle);
        else if (inputHorizontal != 0)
            player.ChangeState(en_PlayerAnimation.Run);
    }
}
