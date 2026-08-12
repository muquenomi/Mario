using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Fall_script : MonoBehaviour
{
    [SerializeField] private Transform _transform;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player") {
            _transform.position = new Vector3(-0.05f, 4.72f, 4.51f);
        }
    }
}
