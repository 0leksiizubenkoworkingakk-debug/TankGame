using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int Health { get; protected set; } = 100;

    public void Start()
    {
        int damage = 5;
        int speed = 5;

        Transform _transform = transform;

        Move(speed, transform);
        TakeDamage(damage);
    }
    public void TakeDamage(int damage)
    {
        Health -= damage;
    }
    public void Move(int speed, Transform transform)
    {
        transform.position = transform.position + new Vector3(speed, 0, 0);
    }
}
