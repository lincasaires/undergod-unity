using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public class PrintRitimoTime : MonoBehaviour
{
    // Start is called before the first frame update
    public int qntBeats = 300;
    public float beatTime = 1.1656143759106362312f;
    string filePath;
    void Start()
    {
        filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "RequiemC.txt");
        string resultString = "";
        float currentTime = 0;
        for (int i = 0; i < qntBeats; i++)
        {
            resultString += currentTime.ToString(CultureInfo.InvariantCulture) + "f,";
            currentTime += beatTime;
        }
        Debug.Log(resultString);
        SaveToFile(resultString);
    }

    private void SaveToFile(string stringToWrite)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine(stringToWrite);
            }

        }
        catch (Exception e)
        {
            Debug.LogError("Error saving elapsed time: " + e.Message);
        }
    }


}
