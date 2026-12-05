using UnityEngine;

public class Animal : MonoBehaviour
{
    public virtual void MakeSound()
    {
        Debug.Log("Animal sound");
    }
}
