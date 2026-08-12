using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController_script : MonoBehaviour
{
    public static float _speed;
    [SerializeField] private Joystick _joystick;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float height = 5;
    [SerializeField] private bool Grounding = true;
    [SerializeField] private Animator animator;
    void Start()
    {
        animator = this.GetComponent<Animator>();
        _speed = 5;
    }

    private void FixedUpdate()
    {
        float horizontal = _joystick.Horizontal * _speed;
        float vertical = _joystick.Vertical * _speed;
        _rigidbody.velocity = new Vector3(horizontal, _rigidbody.velocity.y, vertical);

        if (_joystick.Horizontal != 0 || _joystick.Vertical != 0)
        {
            animator.SetBool("isRunning", true);
            transform.rotation = Quaternion.LookRotation(_rigidbody.velocity);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
    }

    public void Jump_Button()
    {
        if (Grounding == true)
        {
            Vector3 jumpForce = new Vector3 (_rigidbody.velocity.x, height, _rigidbody.velocity.z);
            _rigidbody.AddForce (jumpForce, ForceMode.Impulse);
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