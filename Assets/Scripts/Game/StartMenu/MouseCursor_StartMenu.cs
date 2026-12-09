using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseCursor_StartMenu : MonoBehaviour
{
    public static MouseCursor_StartMenu instance;
    public Camera mainCamera;
    public Texture2D starterCursor;
    public Texture2D crossCursor;
    public Texture2D arrowCursor;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        UndestructableGameManager.instance.SetCursorVisibility(true);
        //Cursor.visible = true;
    }
    private void Update()
    {
        transform.position = mainCamera.ScreenToWorldPoint(Input.mousePosition);
    }
    private void Start()
    {
        Vector2 hotSpot = new Vector2(starterCursor.width / 2f, starterCursor.height / 2f);
        Cursor.SetCursor(starterCursor, hotSpot, CursorMode.ForceSoftware);
    }
    public void SetCursor(Texture2D cursor)
    {
        Vector2 hotSpot = new Vector2(cursor.width / 2f, cursor.height / 2f);
        Cursor.SetCursor(cursor, hotSpot, CursorMode.ForceSoftware);
    }
}
