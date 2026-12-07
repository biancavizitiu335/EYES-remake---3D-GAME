using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OutlineEnable : MonoBehaviour

{
    public Outline outline;
    public TextMeshProUGUI interactionText;
    [SerializeField] AudioSource lockedDoor;
    [SerializeField] AudioSource openDoor;


    private bool playerNearby = false;
    public bool doorLocked = false;


        void Update()
        {
        if (playerNearby)
        {
            if (doorLocked)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    doorLocked = true;
                    lockedDoor.Play();
                    interactionText.text = "Door is locked";
                }
            }
                else
                {
                    interactionText.text = "Press 'E' to interact";
                }
            }
        }
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                outline.enabled = true;
                interactionText.enabled = true;
                playerNearby = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                outline.enabled = false;
                playerNearby = false;
                interactionText.enabled = false;
            }
        }
}
