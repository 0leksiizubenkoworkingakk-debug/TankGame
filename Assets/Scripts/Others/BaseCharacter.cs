using UnityEngine;

public class BaseCharacter : MonoBehaviour
{
    public int Health { get; protected set; } = 100;
    public string characterName = "Герой";
}
