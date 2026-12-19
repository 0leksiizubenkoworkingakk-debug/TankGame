using System;
using Classes.Scripts;
using DefaultNamespace;
using UnityEngine;

public class BaseEnemy : MonoBehaviour, IDamageble
{
    // Инкопсулція
    // Наслідування
    // Поліморфізм
    
    [SerializeField] private int Hp;
    [SerializeField] private int _coin;
    
    public int Strength { get => Hp; set => Hp = value; }
    
    public static Action OnDeath;
    public static Action<int, Vector3> OnTreasureSpaun;

    public void Start()
    {


        Move(10);
        Debug.Log(transform.position);
       
    }


    public virtual void Move(int speed)
    {
       
        /// дії для руху
    }

    public void Attack()
    {
        //може атакувати
    }
    
    public void Patrol()
    {
        //може патрулювати
    }

    



    private void Death()
    {
        //знищує ворога
        OnDeath?.Invoke();
        OnTreasureSpaun?.Invoke(_coin, transform.position);
        Destroy(gameObject);
    }

    public void Damage(int damage)
    {
        //зменшує HP
        Hp = Hp - damage;

        if (Hp <= 0)
        {
            Death();
        }
        
        Debug.Log($"HP == {Hp}");
    }
}

