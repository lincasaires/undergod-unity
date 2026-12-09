using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class SpatialPartition2D : MonoBehaviour
{
    public static SpatialPartition2D Instance;
    public const int MaxEnemiesInPartition = 10;

    [Header("Configurações")]
    public float cellSize = 10f;

    // Cada célula contém um conjunto de objetos
    public Dictionary<Vector2Int, HashSet<EnemyManager>> enemyGrid = new();
    public Dictionary<Vector2Int, AudioCellData> audioPoolGrid = new();
    //public Dictionary<Vector2Int, int> audioPoolGrid = new();

    private Transform player;
    private int maxGridDistance = 1000;
    private float cleanupTimer = 0f;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        player = Game_Manager.instance.player.transform;
    }


    private void Update()
    {
        cleanupTimer += Time.deltaTime;
        if (cleanupTimer > 5f)
        {
            cleanupTimer = 0f;
            CleanFarAudioCells();
        }

        foreach (var cell in audioPoolGrid.Values)
        {
            cell.timer += Time.deltaTime;
        }

    }

    public Vector2Int GetCell(Vector2 position)
    {

        int x = Mathf.FloorToInt((position.x + 0.0001f) / cellSize);
        int y = Mathf.FloorToInt((position.y + 0.0001f) / cellSize);

        return new Vector2Int(x, y);
    }


    
    public float test = 115;
    public bool AudioPartitionIsAvailable(Vector2 position)
    {
        Vector2Int newCell = GetCell(position);
        float distanceFromPlayer = Vector2.Distance(position, player.position);
        //Debug.Log("test " + (10 / (distanceFromPlayer / test)) + " dist: " + distanceFromPlayer);
        // Adiciona na nova célula
        if (!audioPoolGrid.ContainsKey(newCell))
            audioPoolGrid[newCell] = new();
        int maxSounds = distanceFromPlayer switch
        {
            < 300 => 10,
            < 700 => 4,
            < 1000 => 1,
            _ => 0,
        };
        if (audioPoolGrid[newCell].qntAudiosPlaying < maxSounds && audioPoolGrid[newCell].timer > 0.1f)
        {


            audioPoolGrid[newCell].timer = 0f;
            audioPoolGrid[newCell].qntAudiosPlaying++;
            return true;

        }
        return false;
    }
    public void RemoveAudioPool(Vector2 position)
    {
        Vector2Int cell = GetCell(position);
        if (audioPoolGrid.ContainsKey(cell))
        {
            audioPoolGrid[cell].qntAudiosPlaying--;
        }
    }


   
    private void CleanFarAudioCells()
    {
        if (player == null) return;

        Vector2Int playerCell = GetCell(player.position);
        int maxCellDistance = Mathf.CeilToInt((maxGridDistance / 2) / cellSize);

        List<Vector2Int> toRemove = new();

        foreach (var kvp in audioPoolGrid)
        {
            if (audioPoolGrid[kvp.Key].qntAudiosPlaying == 0)
            {
                if (Mathf.Abs(kvp.Key.x - playerCell.x) > maxCellDistance ||
                    Mathf.Abs(kvp.Key.y - playerCell.y) > maxCellDistance)
                {
                    toRemove.Add(kvp.Key);
                }

            }
        }

        foreach (var key in toRemove)
        {
            audioPoolGrid.Remove(key);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (enemyGrid != null)
        {

            Gizmos.color = Color.green;

            foreach (var cell in enemyGrid.Keys)
            {
                Vector3 cellWorldPos = new Vector3(cell.x * cellSize, cell.y * cellSize, 0);

                // desenha o contorno do quadrado da célula
                Gizmos.DrawWireCube(cellWorldPos + Vector3.one * (cellSize / 2f), Vector3.one * cellSize);
            }
        }
        if (audioPoolGrid != null)
        {

            Gizmos.color = Color.red;

            foreach (var cell in audioPoolGrid.Keys)
            {
                Vector3 cellWorldPos = new Vector3(cell.x * cellSize, cell.y * cellSize, 0);

                // desenha o contorno do quadrado da célula
                Gizmos.DrawWireCube(cellWorldPos + Vector3.one * (cellSize / 2f), Vector3.one * cellSize);

                GUIStyle style = new();
                style.normal.textColor = Color.black; // cor preta
                style.fontSize = 16;                  // tamanho maior
                style.alignment = TextAnchor.MiddleCenter; // centralizado

                Handles.Label(
                cellWorldPos + Vector3.one * (cellSize / 2f),
                audioPoolGrid[cell].qntAudiosPlaying.ToString(),
                style);





            }
        }
    }

#endif


}
public class AudioCellData
{
    public int qntAudiosPlaying;
    public float timer = 1;
}


