using UnityEngine;

public class TestCode : MonoBehaviour
{
    [SerializeField] float inputVertical;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.inputVertical = Input.GetAxis("Vertical");
    }
}
