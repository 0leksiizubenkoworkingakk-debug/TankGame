using UnityEngine;

namespace Classes.Scripts
{
    public class Sword : Weapon
    {
        public override void Attack()
        {
            Debug.Log($"<color=#0000FF>Назва Зброї {Name}</color>");
            base.Attack();
            
        }
    }
}