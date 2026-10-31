using UnityEngine;
using UnityEngine.SceneManagement;

public class ObjectiveManager : MonoBehaviour
{
    private int correctKeyNumber;

    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private DoorTrigger exitDoorTrigger;
    [SerializeField] private Door door;
    [SerializeField] private GameManager manager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        correctKeyNumber = Random.Range(1, 4);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CheckIfCorrectKey()
    {
        if (playerInventory.GetKeyName() == "Key" + correctKeyNumber && playerInventory.CheckKey())
        {
            Debug.Log("Done");
            manager.RestartGame();
        } else
        {
            Debug.Log("wrong key");
            playerInventory.SetKey(null, false);
            door.PlayLockedSound();

        }

    }
   
}
