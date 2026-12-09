using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicAttack 
{

    public BasicAttack(){}
    public enum AttackType
    {
        Up,
        Down,
        Horizontal
    }
    public AttackType currentAttackType = AttackType.Down;

    public void Attack(Animator anim, float x, float y){
        if (x<6f && x>-6f){
            if (y>4f)
                Up_Attack(anim);
            else if (y<-4f)
                Down_Attack(anim); 
            else
                Horizontal_Attack(anim);
        }
        else
             Horizontal_Attack(anim);
    }


    private void Horizontal_Attack(Animator anim){
        anim.SetTrigger("AttackHorizontal");
        currentAttackType = AttackType.Horizontal;

    }

    private void Down_Attack(Animator anim){
        anim.SetTrigger("AttackDown");
        currentAttackType = AttackType.Down;
    }

    private void Up_Attack(Animator anim){
        anim.SetTrigger("AttackUp");
        currentAttackType = AttackType.Up;

    }
}
   
