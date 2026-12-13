using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;




namespace Assets.Classes.Scripts
{
    public class Treasure : MonoBehaviour
    {


        [SerializeField] private List<GameObject> _treasure;


        public void SpawnTreasure(int amount)//5
        {
            // for (int i = 0; i < _treasure.Count; i++)
            // {
            //     if (i < amount)
            //     {
            //         _treasure[i].SetActive(true);
            //     }
            //     else
            //     {
            //         _treasure[i].SetActive(false);
            //     }
            // }

            var i = 1; 
            foreach (var coin in _treasure)
            {
                if (i <= amount)
                {
                    coin.SetActive(true);
                }
                else
                {
                    coin.SetActive(false);
                }

                i++;
            }
        }
    }






}