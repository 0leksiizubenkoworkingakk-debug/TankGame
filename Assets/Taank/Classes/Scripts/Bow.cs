using UnityEngine;

namespace Classes.Scripts
{
    public class Bow : Weapon, IDamageble
    {
        [SerializeField] private int _Strength;
       
        public int Strength {get => _Strength;  set => _Strength = value;}
        
        
        public void Damage(int damage)
        {
            Strength--;
            Debug.Log($"<color=#0000FF>Назва Зброї, пошкоджуємо на {1}, звлишилося міцьності {Strength}</color>");
        }

        /*public override void Attack()
        {
            Debug.Log($"<color=#000FFF>Назва Зброї {Name}</color>");
            base.Attack();
            
        }*/
    }
}