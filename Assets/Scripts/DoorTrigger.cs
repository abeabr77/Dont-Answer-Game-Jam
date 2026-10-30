using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    public Door door;
    public bool reverseRotation;
    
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
        Debug.Log("hit");
        door.inRange = true;
        door.SetCurrentTrigger(this);
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("out");
        door.inRange = false;
        door.SetCurrentTrigger(null);
    }
}
