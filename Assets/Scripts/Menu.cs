#if UNITY_EDITOR
using UnityEditor;
#endif
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] public GameObject userInput;


    private void Awake()
    {
        if (Data.Instance != null)
        {
            Data.Instance.LoadData();
        }
    }

    public void StartGame()
    {
        Data.Instance.SetCurrentPlayer(userInput.GetComponent<TMP_InputField>().text);
        SceneManager.LoadScene(1); // Scene: main
    }

    public void Exit()
    {
        #if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
        #else
            Application.Quit();
        #endif
    }

    public void ShowScores()
    {
        SceneManager.LoadScene(2); // Scene: scores
    }
    
    public void OpenSettings()
    {
        SceneManager.LoadScene(3); // Scene: settings
    }
}
