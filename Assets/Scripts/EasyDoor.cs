using UnityEngine;

public class EasyDoor : MonoBehaviour
{
    public float openAngle = -160f;
    public float openSpeed = 2f;
    public bool isOpen = false;
    public Transform doorRotation;
    public Outline outline;
    public bool playerNearby = false;
     [SerializeField] AudioSource openDoor;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }


    void Start()
    {
        isOpen = false;
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && playerNearby)
        {
            openDoor.Play();
            if (isOpen == false)
            {
            doorRotation.rotation = Quaternion.Euler(doorRotation.eulerAngles + new Vector3(0, openAngle, 0));
            isOpen = true;
            }
            else 
            {
            isOpen = false;
            doorRotation.rotation = Quaternion.Euler(doorRotation.eulerAngles + new Vector3(0, -openAngle, 0));
            }
        }
    }
}
