using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static Unity.Collections.Unicode;
public class PlayerMoviment : MonoBehaviour
{
    private CharacterController characterController;
    private Animation animatior;
    private Rigidbody rb;
    public Animator animator;
    public float speed = 5f;
    


    private Vector3 moviment;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animatior = GetComponent<Animation>();
    }

    void Update()
    {
        GetInput();
        
    
        if (moviment != Vector3.zero)
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 direcao = new Vector3(horizontal, 0, vertical);
           
    }
}

    private void GetInput()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        moviment = new Vector3(horizontal, 0f, vertical);
    }
    private void FixedUpdate()
    {
        Move();
    }
    private void Move()
    {
        rb.MovePosition(rb.position + moviment * speed * Time.deltaTime);
    }
    
}
