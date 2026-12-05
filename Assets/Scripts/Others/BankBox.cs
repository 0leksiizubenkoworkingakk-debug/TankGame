using UnityEngine;

public class BankBox : MonoBehaviour
{
    public int Gold { get; protected set; } = 100;

    private void Update()
    {
        AddGold(10);
    }
    public void AddGold(int amount)
    {
        Gold += amount;
        //Debug.Log($"Gold = {Gold}");
    }
}
