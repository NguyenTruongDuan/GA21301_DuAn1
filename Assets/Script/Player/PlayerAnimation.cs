using System;
using UnityEngine;
using static Player;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] Animator anim;
    [SerializeField] en_PlayerAnimation lastAnimation;
    private void Start()
    {
        player = GetComponentInParent<Player>();
        anim = GetComponent<Animator>();
    }
    // Update is called once per frame
    void Update()
    {
        if (lastAnimation == player.currentAnimation)
            return;
        lastAnimation = player.currentAnimation;
        switch (player.currentAnimation)
        {
            case en_PlayerAnimation.Jump:
                anim.SetTrigger("Jump");
                break;
            case en_PlayerAnimation.Idle:
                anim.SetInteger("State", 0);
                break;
            case en_PlayerAnimation.Run:
                anim.SetInteger("State", 1);
                break;
            case en_PlayerAnimation.Attack:
                anim.SetTrigger("Attack");
                break;
        }
    }
}
