using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Класс для создания таблицы лучших результатов
public class HighScoreTable : MonoBehaviour
{
    public  List<int> results = new List<int>(); //Приватное статическое поле со списком целых чисел

    // Метод для добавления результатов в таблицу
    public  void AddResult()
    {
        int newResult = PlayerPrefs.GetInt("Record", Time_script.Best_Time);
        if (!results.Contains(newResult))
        {
            results.Add(newResult);
            results.Sort();
            if (results.Count > 6)
            {
                results.RemoveAt(6);
            }
        }
    }

    // Метод для получения конкретного результата из таблицы
    public  int GetResult(int resultPos)
    {
        if (resultPos < results.Count)
        {
            return results[resultPos];
        }
        else
        {
            return 0;
        }
    }
}