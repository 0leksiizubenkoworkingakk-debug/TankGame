using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace Classes.Scripts
{
    public class Player : MonoBehaviour
    {
        
        private int _currentWeapon = -1;
        private int _deathCunter = 0;
        
        [SerializeField] private List<Weapon> _weapon;
        
        //[SerializeField] private Button _attack;
        //[SerializeField] private Button _change;
        [SerializeField] private TextMeshProUGUI _counter;

        public void Start()
        {
            BaseEnemy.OnDeath += OnEnemyDeath;
            _counter.text = "Enemy Death Counter = 0";
            //_attack.onClick.AddListener(AttackEnemy);
            //_change.onClick.AddListener(ChangeWeapon);
           
            ChangeWeapon(1);
        }
        

        private void OnEnemyDeath()
        {
            _deathCunter++;
            _counter.text = "Enemy Death Counter = "+ _deathCunter; 
        }

        private void OnDestroy()
        {
           // _attack.onClick.RemoveListener(AttackEnemy);
            //_change.onClick.RemoveListener(ChangeWeapon);
            BaseEnemy.OnDeath -= OnEnemyDeath;
        }

        public void ChangeWeapon(int value)
        {
            value++;
            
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
                     ChangeWeapon(1);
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
                    ChangeWeapon(1);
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

