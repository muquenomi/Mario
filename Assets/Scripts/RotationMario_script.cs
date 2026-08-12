using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationMario_script : MonoBehaviour
{
    [SerializeField] private Transform Transform;

    private void Start()
    {
        /// Ссылка на преобразование объекта
        Transform = GetComponent<Transform>(); 
    }

    /// <summary>
    /// Методы вращения персонажа, когда кликнем на кнопку
    /// </summary>

    public void Rotation_left()
    {
        Transform.rotation = Quaternion.Euler(0f,-90f,0f);
    }

    public void Rotation_right()
    {
        Transform.rotation = Quaternion.Euler(0f, 90f, 0f);
    }

    public void Rotation_forward()
    {
        Transform.rotation = Quaternion.Euler(0f, 0f, 0f);
    }

    public void Rotation_back()
    {
        Transform.rotation = Quaternion.Euler(0f, -180f, 0f);
    }
}
