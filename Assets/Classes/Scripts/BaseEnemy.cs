using System;
using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    // Инкопсулція
    // Наслідування
    // Поліморфізм
    
    [SerializeField] private int Hp;
    
    public int HP { get => Hp;  private set => Hp = value; }
    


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

    public void ChangeHP()
    {
        //зменшує HP
        Hp--;

        if (Hp == 0)
        {
            Death();
        }
    }



    private void Death()
    {
        //знищує ворога
        
        
        
       
    }
}

