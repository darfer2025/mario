using UnityEngine;

public class mario_controller : MonoBehaviour
{
    GameObject mario;
    public Transform marioTransform;
    public Animator Animator;
    float movement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        Animator = GetComponent<Animator>();

        
    }

    // Update is called once per frame
    void Update()
    {
        movement = Input.GetAxis("horizontal");
        if (movement != 0)
        {
            Animator.SetBool("caminando", true);
        }
        else if (movement != 0) {
        {
            Animator.SetBool("caminando", false);
        }
        }
     
    }
}
