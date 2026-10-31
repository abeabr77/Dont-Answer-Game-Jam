using System.Collections;
using UnityEngine;

public class Ambience : MonoBehaviour
{
    public AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(PlayAmbience());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator PlayAmbience()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(15f, 75f));

            audioSource.Play();
        }
    }
}
