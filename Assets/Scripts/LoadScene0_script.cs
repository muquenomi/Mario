using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene0_script : MonoBehaviour
{
    public void toScene0()
    {
        SceneManager.LoadScene(0); //Загружает сцену меню с индексом 2
    }
}
