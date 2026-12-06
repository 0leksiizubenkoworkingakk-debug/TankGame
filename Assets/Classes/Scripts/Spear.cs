using UnityEngine;

namespace Classes.Scripts
{
    public class Spear : Weapon, IDamageble, ICritical, IRange
    {
        [SerializeField] private int _Strength;
        [SerializeField] private int _CrDamage;
        [SerializeField] private int _Range;
        public int Strength { get => _Strength; set => _Strength = value; }
        public int CrDamage { get => _CrDamage; set => _CrDamage = value; }


        public void Damage(int damage)
        {
            Strength--;
            Debug.Log($"<color=#0000FF>Назва Зброї {Name}, пошкоджуємо на {1}, звлишилося міцьності {Strength}</color>");
        }

        public void Range()
        {
            Debug.Log($"<color=#0000FF>Назва Зброї {Name}, дальність {_Range}</color>");
        }



        /*public override void Attack()
        {
            Debug.Log($"<color=#0000FF>Назва Зброї {Name}</color>");
            base.Attack();

        }*/

        public void SetCrDamage()
        {
            Debug.Log($"<color=#0000FF>Надаэмо додатковий дэмедж{_CrDamage}</color>");
        }
    }
}