using System.Collections.Generic;
using Assets.Classes.Scripts;
using Classes.Scripts;
using NUnit.Framework;
using UnityEngine;

public class GameManagerClass : MonoBehaviour
{
    


    public List<BaseEnemy> Enemyes;

    [SerializeField] private GameObject treasyrePrefab;

    private void Start()
    {
        BaseEnemy.OnTreasureSpaun += OnTreasureSpaun;
        
        
      


        for (int i = 0; i < Enemyes.Count; i++)
        {
            // i = 0
            //i = 1
            // i = 2
            Enemyes[i].Move(5);
            Enemyes[i].Attack();
            Enemyes[i].Patrol();
            
            //Enemyes[i].HP = 5;
        }
        
        
    }

    private void OnTreasureSpaun(int count, Vector3 position)
    {
        Debug.Log($"Treasure spaun count: {count}, position: {position}");
        
        var treasure = Instantiate(treasyrePrefab,position,Quaternion.identity).GetComponent<Treasure>();

        treasure.SpawnTreasure(count);
    }
    
   
}
