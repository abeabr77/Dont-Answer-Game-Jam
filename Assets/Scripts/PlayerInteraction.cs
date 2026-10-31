using Unity.VisualScripting;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private Camera playerCamera;
    private bool keyInSight;

    private PlayerInventory inventorySystem;
    [SerializeField] private Door keyDoor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCamera = GetComponentInChildren<Camera>();
        inventorySystem = GetComponent<PlayerInventory>();
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;

        Debug.DrawRay(playerCamera.transform.position, playerCamera.transform.forward * 5f, Color.red);
        if (Physics.SphereCast(playerCamera.transform.position, 0.2f, playerCamera.transform.forward, out hit, 0.25f))
        {
            if (hit.collider.name == "Key1" || hit.collider.name == "Key2" || hit.collider.name == "Key3")
            {
                keyInSight = true;
            } else
            {
                keyInSight = false;
            }
        }

        if (Input.GetKeyDown(KeyCode.E) && keyInSight && !inventorySystem.CheckKey())
        {
            inventorySystem.SetKey(hit.collider.gameObject.name, true);
            Destroy(hit.collider.gameObject);
            Debug.Log("Key picked up");
            keyInSight = false;
        }
    }
}
