using UnityEngine;

namespace Classes.Scripts
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField] private int _ID;
        [SerializeField] private string _Name;
        [SerializeField] private int _Damage;
        
        
        
        public int ID {get => _ID; protected set => _ID = value;}
        public string Name {get => _Name; protected set => _Name = value;}
        public int Damage {get => _Damage; protected set => _Damage = value;}

        public virtual int Attack()
        {
            Debug.Log($"<color=#FF0000>Пошкодження ворога  {Damage}</color>");
            return _Damage;
        }
    }
}