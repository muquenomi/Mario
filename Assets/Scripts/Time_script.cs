using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Time_script : MonoBehaviour
{
    [SerializeField] private float Timer = 0f;
    [SerializeField] public static int Best_Time;
    [SerializeField] private Text Time_text;
    [SerializeField] private Text Best_Time_text;
    void Start()
    {
        Timer = 0f;
        PlayerPrefs.GetInt("Record");
    }

    // Update is called once per frame
    void Update()
    {
        Timer += Time.deltaTime; //Счет реального времени
        Time_text.text = "Time " + Mathf.RoundToInt(Timer); //Вывод времени нахождения в игре
        Best_Time = Mathf.RoundToInt(Timer);
        Best_Time_text.text = "Best time: " + PlayerPrefs.GetInt("Record", Best_Time);
    }

}