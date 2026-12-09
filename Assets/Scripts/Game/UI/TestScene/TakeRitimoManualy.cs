using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

public class TakeRitimoManualy : MonoBehaviour
{
    public AudioSource audioSource;
    //private float startTime;
    private string filePath;

    private void Start()
    {
        audioSource.time = 90;
        //startTime = Time.time;
        filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "RequiemB.txt");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            //float elapsedTime = Time.time - startTime;
            SaveElapsedTimeToFile(/*elapsedTime*/);
        }
    }

    private void SaveElapsedTimeToFile()
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine(audioSource.time);
                Debug.Log(">" + audioSource.time);
            }

        }
        catch (Exception e)
        {
            Debug.LogError("Error saving elapsed time: " + e.Message);
        }
    }
}
