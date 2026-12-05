using UnityEngine;

namespace Classes.Scripts
{
    public class Magic : Weapon
    {
        public override void Attack()
        {
            Debug.Log($"<color=#00F0FF>Назва Зброї {Name}</color>");
            base.Attack();
            
        }
    }
}