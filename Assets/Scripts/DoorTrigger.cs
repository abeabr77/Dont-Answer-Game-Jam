using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    public Door door;
    public bool reverseRotation;
    public bool isExitDoor;
    public bool hasCorrectKey;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        door.inRange = true;
        door.SetCurrentTrigger(this);
    }

    private void OnTriggerExit(Collider other)
    {
        door.inRange = false;
        door.SetCurrentTrigger(null);
    }
}
