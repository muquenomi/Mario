using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ToGetCoins_script : MonoBehaviour
{
    [SerializeField] private int Coins_Count = 0;
    [SerializeField] private Text Coins_text;
    [SerializeField] private Transform _transform;

    private void Start()
    {
        _transform = GetComponent<Transform>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Coin")
        {
            Destroy(other.gameObject);
            Coins_Count++;
            Coins_text.text = Coins_Count.ToString();
        }

        if (Coins_Count == 9)
        {
            SceneManager.LoadScene(4);
        }

        if (other.gameObject.tag == "Grib")
        {
            Destroy(other.gameObject);
            Mario_controller.speed += 2f;
            _transform.localScale = new Vector3 (_transform.localScale.x + 0.3f, _transform.localScale.y + 0.3f, _transform.localScale.z + 0.3f);
        }
    }
}
