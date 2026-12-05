using UnityEngine;

namespace Classes.Scripts
{
    public class Bow : Weapon
    {
        public override void Attack()
        {
            Debug.Log($"<color=#000FFF>Назва Зброї {Name}</color>");
            base.Attack();
            
        }
    }
}