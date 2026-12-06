using UnityEngine;

namespace Classes.Scripts
{
    public class Magic : Weapon , ICritical
    {
        
        [SerializeField] private int _CrDamage;
        
        public int CrDamage {get => _CrDamage;  set => _CrDamage = value;}
       
        /* public override void Attack()
        {
            Debug.Log($"<color=#00F0FF>Назва Зброї {Name}</color>");
            base.Attack();
            
        }*/

        
        public void SetCrDamage()
        {
            Debug.Log($"<color=#0000FF>Надаэмо додатковий дэмедж{_CrDamage}</color>");
        }
    }
}