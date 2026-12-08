
using UnityEngine;

public class KeyCounter : MonoBehaviour
{
    public int keysFound = 0;

    public GameObject endScreen;

    void Start()
    {
        endScreen.SetActive(false);
    }

    public void AddKey()
    {
        keysFound++;

        Debug.Log("Keys found: " + keysFound);

        if (keysFound >= 6)
        {
            endScreen.SetActive(true);
        }
    }
}