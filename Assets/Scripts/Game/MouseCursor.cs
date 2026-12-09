using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseCursor : MonoBehaviour
{
    public static MouseCursor instance;
    public Texture2D starterCursor;
    public Texture2D blackCrossCursor;
    public Texture2D whiteCrossCursor;
    public Texture2D arrowCursor;
    
    public float resetCursorCooldown = .5f;
    private float resetCursorCountdown;
    private void Awake() {
        if (instance == null){
            instance = this;
        }
    }
    private void Update()
    {
        transform.position = new Vector3(PlayerController.instance.mousePos.x, PlayerController.instance.mousePos.y, transform.position.z);
    }
    private void Start() {
        Vector2 hotSpot = new Vector2(starterCursor.width / 2f, starterCursor.height / 2f);
        Cursor.SetCursor(starterCursor, hotSpot, CursorMode.ForceSoftware);
    }

    private void LateUpdate()
    {
        resetCursorCountdown += Time.deltaTime;
        if(resetCursorCountdown >= resetCursorCooldown && !Game_Manager.instance.isPaused && !PlayerManager.instance.isDead)
        {
            SetCursor(blackCrossCursor);
        }
        OnPointingEnemy();
    }
    private void OnPointingEnemy()
    {
        if (!Game_Manager.instance.isPaused)
        {
            Vector2Int cell = SpatialPartition2D.Instance.GetCell(transform.position);
            if (SpatialPartition2D.Instance.enemyGrid.ContainsKey(cell) && SpatialPartition2D.Instance.enemyGrid[cell].Count>0 && !PlayerManager.instance.isDead)
            {

            
                    SetCursor(whiteCrossCursor);
                    resetCursorCountdown = 0;
            

            }

        }
    }

  
    public void SetCursor(Texture2D cursor){
        Vector2 hotSpot = new(cursor.width / 2f, cursor.height / 2f);
        Cursor.SetCursor(cursor, hotSpot, CursorMode.ForceSoftware);
    }

    
}
