
using UnityEngine;
using System.Collections;

public class Door : MonoBehaviour
{
    public float openAngle = 90f;
    public float openSpeed = 2f;
    public bool isOpen = false;
    public bool inRange = false;
    private bool isAnimating;
    public bool reverse;

    private Quaternion _closedRotation;
    private Quaternion _openRotation;
    private Coroutine _currentCoroutine;
    private DoorTrigger currentTrigger;

    [SerializeField] private ObjectiveManager manager;
    [SerializeField] private AudioSource Audio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _closedRotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && inRange && !isAnimating) {
            if (currentTrigger.isExitDoor)
            {
                Debug.Log("gg");
                manager.CheckIfCorrectKey();
                openAngle = 0;
            } else
            {
                openAngle = 90f;
            }
            if (_currentCoroutine != null)
            {
                StopCoroutine(_currentCoroutine);
            }

            reverse = currentTrigger.reverseRotation;
            SetOpenRotation();
            _currentCoroutine = StartCoroutine(ToggleDoor());

        }
    }

    public void SetCurrentTrigger(DoorTrigger trigger)
    {
        currentTrigger = trigger;
    }

    void SetOpenRotation()
    {
        if (reverse)
        {
            _openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0, -openAngle, 0));
        }
        else
        {
            _openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0, openAngle, 0));
        }
    }

    private IEnumerator ToggleDoor()
    {
        isAnimating = true;
        Quaternion targetRotation = isOpen ? _closedRotation : _openRotation;
        isOpen = !isOpen;

        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * openSpeed);
            yield return null;
        }

        isAnimating = false;
        transform.rotation = targetRotation;
    }

    public void PlayLockedSound()
    {
        Audio.Play();
    }
}
