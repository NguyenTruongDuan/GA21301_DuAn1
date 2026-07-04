using UnityEngine;

public class NightBorneAnimation : MonoBehaviour
{
    [SerializeField] NightBorne nightBorne;
    [SerializeField] Animator anim;
    [SerializeField] en_NightBorneAnimation lastAnimation;
    private void Start()
    {
        nightBorne = GetComponentInParent<NightBorne>();
        anim = GetComponent<Animator>();
    }
    // Update is called once per frame
    void Update()
    {
        if (lastAnimation == nightBorne.currentAnimation)
            return;
        lastAnimation = nightBorne.currentAnimation;
        switch (nightBorne.currentAnimation)
        {
            case en_NightBorneAnimation.Idle:
                anim.SetInteger("State", 0);
                break;
            case en_NightBorneAnimation.Run:
                anim.SetInteger("State", 1);
                break;
            case en_NightBorneAnimation.Attack:
                anim.SetTrigger("Attack");
                break;
        }
    }
}
