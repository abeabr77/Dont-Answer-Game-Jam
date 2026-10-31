using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private string key;
    private bool hasKey;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetKey(string pickedUpKey, bool keyObtained)
    {
        key = pickedUpKey;
        hasKey = keyObtained;
    }

    public string GetKeyName()
    {
        return key;
    }

    public bool CheckKey()
    {
        return hasKey;
    }

}
