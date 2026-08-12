using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy_pos_script : MonoBehaviour
{
    public Vector3 Pos1, Pos2;
    private Vector3 targetPosition;
    [SerializeField] private float enemy_speed = 10;

    void Start()
    {
        targetPosition = Pos2; // Начнем с движения к Pos2
    }

    void Update()
    {
        if (transform.position == Pos1)
        {
            targetPosition = Pos2;
        }
        else if (transform.position == Pos2)
        {
            transform.position = Pos1;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, Time.deltaTime * enemy_speed);
    }
}
