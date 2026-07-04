using UnityEngine;

public enum en_NightBorneAnimation
{
    Idle,
    Run,
    Attack
}
public class NightBorne : MonoBehaviour
{

    public EnemyData data;
    public Transform player;
    public int en_NB_Current;
    public bool isStationary = false;
    public en_NightBorneAnimation currentAnimation { get; private set; }
    private void Awake()
    {
        en_NB_Current = data.MaxHp;
        currentAnimation = en_NightBorneAnimation.Idle;
    }
    public void ChangeState(en_NightBorneAnimation newState)
    {
        if (currentAnimation == newState)
            return;

        currentAnimation = newState;
    }
}
