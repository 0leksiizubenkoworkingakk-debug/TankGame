using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GameManagerClass : MonoBehaviour
{
    


    public List<BaseEnemy> Enemyes;

    private void Start()
    {
        
        
        
      


        for (int i = 0; i < Enemyes.Count; i++)
        {
            // i = 0
            //i = 1
            // i = 2
            Enemyes[i].Move(5);
            Enemyes[i].Attack();
            Enemyes[i].Patrol();
            Enemyes[i].ChangeHP();


            var hp = Enemyes[i].HP;
            //Enemyes[i].HP = 5;
        }
        
        
    }
}
