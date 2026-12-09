using UnityEngine;

public class EnemySlotLink : MonoBehaviour
{
    public int id;
    public EnemyManager manager; // atual (child)

    public void SetManager(EnemyManager newManager)
    {
        manager = newManager;
        manager.id = id;
    }
}