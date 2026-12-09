using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Steamworks;

public class AchievementsManager : MonoBehaviour
{
    public static AchievementsManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    //private void Update()
    //{
    //    //if (Input.GetKeyDown(KeyCode.Z))
    //    //{

    //    //    AchievementsManager.instance.TimeAlive(20);
    //    //}
    //}


    public void KilledBoss(int bossIndex)
    {
        switch (bossIndex)
        {
            case 1: UnlockAchievement("BOSS_SLAYER_1");
                break;

            case 2: UnlockAchievement("BOSS_SLAYER_2");
                break;

            case 3: UnlockAchievement("BOSS_SLAYER_3");
                break;

            case 4: UnlockAchievement("BOSS_SLAYER_4");
                break;

            case 5: UnlockAchievement("BOSS_SLAYER_5");
                break;

            case 6: UnlockAchievement("BOSS_SLAYER_6");
                break;

            case 7: UnlockAchievement("BOSS_SLAYER_7");
                break;

            case 8: UnlockAchievement("BOSS_SLAYER_8");
                break;

            case 9: UnlockAchievement("BOSS_SLAYER_9");
                break;

            case 10: UnlockAchievement("BOSS_SLAYER_10");
                break;

            case 11: UnlockAchievement("BOSS_SLAYER_11");
                break;

            case 12: UnlockAchievement("BOSS_SLAYER_12");
                break;

            default:
                break;
        }
    }

    public void QntEnemiesDefeated(int valueInThousands) 
    {
        if (valueInThousands > 10)
        {
            UnlockAchievement("ANGEL_SLAYER_1");
        }



        if (valueInThousands > 40)
        {
            UnlockAchievement("ANGEL_SLAYER_2");
        }


        if (valueInThousands > 80)
        {
            UnlockAchievement("ANGEL_SLAYER_3");
        }

        if (valueInThousands > 160)
        {
            UnlockAchievement("ANGEL_SLAYER_4");
        }
    }

    public void TotalDamageDealt(float valueInBillions)
    {

        if (valueInBillions > 1)
        {
            UnlockAchievement("MONSTER_1");
        }

        if (valueInBillions > 2)
        {
            UnlockAchievement("MONSTER_2");
        }

        if (valueInBillions > 5)
        {
            UnlockAchievement("MONSTER_3");
        }
        if (valueInBillions > 10)
        {
            UnlockAchievement("MONSTER_4");
        }
    }

    public void TotalDamageDealtToBoss(float valueInMillion)
    {

        if (valueInMillion > 10)
        {
            UnlockAchievement("HERETIC_1");
        }
        if (valueInMillion > 20)
        {
            UnlockAchievement("HERETIC_2");
        }
        if (valueInMillion > 80)
        {
            UnlockAchievement("HERETIC_3");
        }
        if (valueInMillion > 120)
        {
            UnlockAchievement("HERETIC_4");
        }
       
    }

    public void TimeAlive(int timeAliveInMinutes)
    {
        if (timeAliveInMinutes >= 10)
        {
            UnlockAchievement("HIGHLANDER_1");
        }
        
        if (timeAliveInMinutes >= 20)
        {
            UnlockAchievement("HIGHLANDER_2");
        }
        if (timeAliveInMinutes >= 30)
        {
            UnlockAchievement("HIGHLANDER_3");
        }
        if (timeAliveInMinutes >= 40)
        {
            UnlockAchievement("HIGHLANDER_4");
        }
    }
    public void UnlockAchievement(string id)
    {
        if (SteamManager.Initialized)
        {

            if (!AchievementIsUnlocked(id))
            {
                Debug.Log("UnlockingAchievement " + id);
                SteamUserStats.SetAchievement(id);
                SteamUserStats.StoreStats();
            }
            else
            {
                Debug.Log("AchievementAlreadyUnlocked");
            }

        }
    }

    private bool AchievementIsUnlocked(string id)
    {
        SteamUserStats.GetAchievement(id, out bool achievementCompleted);
        return achievementCompleted;
    }
}
