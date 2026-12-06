using UnityEngine;

public class Zombie : Enemy, IInteractable
{
    public override void Attack()
    {
        Debug.Log("Zombie growls!");
    }
    public void Interact()
    {
        Debug.Log("Zombie interact");
    }
}
