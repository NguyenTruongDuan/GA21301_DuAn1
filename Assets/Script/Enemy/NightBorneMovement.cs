using UnityEngine;

public class NightBorneMovement : MonoBehaviour
{
    [SerializeField] float start;
    [SerializeField] float end;
    [SerializeField] float space = 0.5f;
    [SerializeField] float speed = 0.5f;
    [SerializeField] Vector2 direction;
    [SerializeField] Animator anim;

    [SerializeField] NightBorne nightBorne;

    void Start()
    {
        this.start = transform.position.x + space;
        this.end = transform.position.x - space;
        this.direction = Vector2.right;
        this.anim = GetComponent<Animator>();
        this.nightBorne = GetComponentInParent<NightBorne>();
    }
    // Update is called once per frame
    void Update()
    {
        if (nightBorne.player != null) ;
        ChangeTarget();
        Move();
    }
    void ChangeTarget()
    {
    }
    /*void ()
    {
        if (transform.position.x >= start)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            this.direction = Vector2.left;
        }  
        else if (transform.position.x <= end)
        {
            this.direction = Vector2.right;
            transform.localScale = new Vector3(1, 1, 1);
        }
    }*/
    void Move()
    {
        transform.Translate(direction * speed * Time.deltaTime);
        nightBorne.ChangeState(en_NightBorneAnimation.Run);
    }
}
