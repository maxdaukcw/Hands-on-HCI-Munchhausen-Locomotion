using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private bool isControllermovement = false;
    private bool isListeningForButtonInput = true;

    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void changeSceneToMain(bool main)
    {
        if(main)
        {
            SceneManager.LoadScene(0);
            Destroy(this.gameObject);
        }
        else
        {
            SceneManager.LoadScene(1);
            isListeningForButtonInput = false;
        }
    }

    public void selectGameMode(bool useControllerMovement)
    {
        if (isListeningForButtonInput)
        {
            isControllermovement = useControllerMovement;
            isListeningForButtonInput = false;
            changeSceneToMain(false);
        }
    }

    public bool getIsControllermovement()
    {
        return isControllermovement;
    }
}
