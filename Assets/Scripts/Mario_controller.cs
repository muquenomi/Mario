using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Mario_controller : MonoBehaviour
{
    public static float speed = 6.0f;
    private Rigidbody rb;

    public Button forwardButton;
    public Button backButton;
    public Button leftButton;
    public Button rightButton;
    [SerializeField] private bool Grounding = true;
    [SerializeField] private float height = 5f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        forwardButton.onClick.AddListener(() => Movement(Vector3.forward));
        backButton.onClick.AddListener(() => Movement(Vector3.back));
        leftButton.onClick.AddListener(() => Movement(Vector3.left));
        rightButton.onClick.AddListener(() => Movement(Vector3.right));
    }

    private void Movement(Vector3 direction)
    {
        Vector3 movement = direction;
        rb.velocity = movement * speed ;
    }

    public void Jump_Button()
    {
        if (Grounding == true)
        {
            Vector3 jumpForce = new Vector3(rb.velocity.x, height, rb.velocity.z);
            rb.AddForce(jumpForce, ForceMode.Impulse);
            Grounding = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            Grounding = true;
        }
    }
}