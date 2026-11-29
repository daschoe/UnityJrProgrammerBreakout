#if UNITY_EDITOR
using UnityEditor;
#endif
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{

    public GameObject userInput;

    private void Awake()
    {
        Data.Instance.LoadData();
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

}
