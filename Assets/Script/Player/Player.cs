using UnityEngine;
using UnityEngine.Playables;
public enum en_PlayerAnimation
{
    Idle,
    Run,
    Jump,
    Attack
}
public class Player : MonoBehaviour
{
    
    public int playerMaxHp = 100;
    public int damge = 5;
    public int playerCurrent;
    public bool isStationary = false;
    public bool isGround = true;
    [SerializeField]public en_PlayerAnimation currentAnimation { get; private set; }
    private void Awake()
    {
        playerCurrent = playerMaxHp;
        currentAnimation = en_PlayerAnimation.Idle;
    }
    public void ChangeState(en_PlayerAnimation newState)
    {
        if (currentAnimation == newState)
            return;

        currentAnimation = newState;
    }
}
