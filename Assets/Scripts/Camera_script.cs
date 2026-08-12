using UnityEngine;

public class Camera_script : MonoBehaviour
{
    [SerializeField] private Vector3 offset;
    private Transform _target;
    [SerializeField] private Vector3 offset_Rot;
    /*[SerializeField] private Quaternion targetRotation;*/ // Для хранения целевой ориентации камеры

    private void Start()
    {
        _target = FindFirstObjectByType<ToGetCoins_script>().transform;
        /*targetRotation = Quaternion.Euler(offset_Rot);*/ // Преобразование углов поворота из Vector3 в Quaternion
    }

    private void Update()
    {
        Vector3 newPos = _target.position + offset;
        transform.position = Vector3.Lerp(transform.position, newPos, Time.deltaTime * 15);
        /*transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 15 * Time.deltaTime);*/ // Используем Quaternion.Slerp для плавного поворота
    }
}