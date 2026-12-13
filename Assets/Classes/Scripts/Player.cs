using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace Classes.Scripts
{
    public class Player : MonoBehaviour
    {
        
        private int _currentWeapon = -1;
        
        [SerializeField] private List<Weapon> _weapon;
        
        //[SerializeField] private Button _attack;
        [SerializeField] private Button _change;

        public void Start()
        {
            
            
            //_attack.onClick.AddListener(AttackEnemy);
            _change.onClick.AddListener(ChangeWeapon);
            ChangeWeapon();
        }

        private void OnDestroy()
        {
           // _attack.onClick.RemoveListener(AttackEnemy);
            _change.onClick.RemoveListener(ChangeWeapon);
        }

        private void ChangeWeapon()
        {
            _currentWeapon++;
            
             if (_currentWeapon >= _weapon.Count)
             {
                 _currentWeapon = 0;
             }
            
             if (_weapon[_currentWeapon] is IDamageble damageble)
             {
                 if (damageble.Strength <= 0)
                 {
                     _weapon[_currentWeapon].gameObject.SetActive(false);
                     ChangeWeapon();
                 }
             }
             
            
            Debug.Log($"<color=#00FF00>Aктивна зброя  {_weapon[_currentWeapon].Name}</color>");
        }

        public int AttackEnemy()
        {
            var damage = _weapon[_currentWeapon].Attack();
           
            
            
            
            
            if (_weapon[_currentWeapon] is IDamageble damageble)
            {
                damageble.Damage(1);
                
                if (damageble.Strength <= 0)
                {
                    _weapon[_currentWeapon].gameObject.SetActive(false);
                    ChangeWeapon();
                }
            }
            
            if (_weapon[_currentWeapon] is ICritical critical)
            {
                critical.SetCrDamage();
            }
            
            return damage;
        }
    }
}

