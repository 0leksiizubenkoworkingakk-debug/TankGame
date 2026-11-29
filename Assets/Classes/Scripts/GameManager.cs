using UnityEngine;

public class GameManagerClass : MonoBehaviour
{
    public BaseEnemy Enemy;
    public FlyEnemy FlyEnemy;

    private void Start()
    {
        Enemy.Move(5);
        Enemy.Attack();
        Enemy.Patrol();
        Enemy.ChangeHP();
        
        
        
        FlyEnemy.Move();
        FlyEnemy.Attack();
        FlyEnemy.Patrol();
        FlyEnemy.ChangeHP();
    }
}
