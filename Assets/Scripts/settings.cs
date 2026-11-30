using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class settings : MonoBehaviour
{
    public Slider numLines;

    private void Awake()
    {
        if (Data.Instance != null)
        {
            Data.Instance.LoadData();
            numLines.SetValueWithoutNotify(Data.Instance.numLines);
        }
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene(0); // Scene: main
    }

    public void ResetScores()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        // check if file exists
        if ( !File.Exists( path ) )
        {
            Debug.Log( "no " + path + " file exists" );
        }
        else
        {
            Debug.Log( path + " exists, deleting..." );
            File.Delete( path );
        }
    }

    public void ChangeNumLines()
    {
        Data.Instance.SetNumLines((int)numLines.value);
        Data.Instance.SaveData();
    }
}
