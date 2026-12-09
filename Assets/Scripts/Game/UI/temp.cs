using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class temp : MonoBehaviour
{
    private const string filePath = "D:/Desktop/TimersTemp.txt"; // Caminho do arquivo de texto
    private float startTime;

    private void Start() {
        startTime = Time.time;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Verifica se o botão esquerdo do mouse foi clicado
        {
            float currentTime = Time.time - startTime; // Obtém o valor de Time.time
            string dataToSave = currentTime.ToString(); // Converte o valor em string
            Debug.Log(currentTime);

            // Salva o valor no arquivo de texto
            File.AppendAllText(filePath, dataToSave + "\n");
        }
    }
}
