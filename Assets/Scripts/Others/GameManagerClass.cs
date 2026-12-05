using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameManagerClass : MonoBehaviour
{
    public List<Weapon> Weapons;

    private void Start()
    {
        for (int i = 0; i < Weapons.Count; i++)
        {
            Weapons[i].Attack();
        }
    }

    //public List<EnemyPolimorph> Enemies;

    //private void Start()
    //{
    //    for (int i = 0; i < Enemies.Count; i++)
    //    {
    //        Enemies[i].Attack();
    //    }
    //}
}
