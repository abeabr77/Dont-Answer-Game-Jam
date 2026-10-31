using UnityEngine;

public class MonsterFace : MonoBehaviour
{
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.LookAt(player.transform.position);
        transform.Rotate(0, 180, 0);
    }
}
