using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class enemy_script : MonoBehaviour
{
    [SerializeField] private GameObject[] _hearts = new GameObject[3] ;
    [SerializeField] private int Heart_Count;

    private void Start()
    {
        Heart_Count = 3;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            Heart_Count--;
            switch(Heart_Count)
            {
                case 2:
                    {
                        _hearts[2].SetActive(false);
                        _hearts[1].SetActive(true);
                        _hearts[0].SetActive(true);
                        break;
                    }
                case 1:
                    {
                        _hearts[2].SetActive(false);
                        _hearts[1].SetActive(false);
                        _hearts[0].SetActive(true);
                        break;
                    }
                case 0:
                    {
                        _hearts[2].SetActive(false);
                        _hearts[1].SetActive(false);
                        _hearts[0].SetActive(false);
                        Destroy(collision.gameObject);
                        LoadScene_2();
                        break;
                    }
            }
            
        }
    }

    public void LoadScene_2 ()
    {
        SceneManager.LoadScene(2);
    }
}
