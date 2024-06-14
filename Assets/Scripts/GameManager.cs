using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool recordData = false;
    private string filePath;
    
    private bool isControllermovement = false;
    private bool isListeningForButtonInput = true;

    public PlayerInput input;
    private InputAction primaryInput;
    private InputAction secondaryInput;
    private InputAction homeInput;

    // Start is called before the first frame update
    void Start()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            DontDestroyOnLoad(this);
            instance = this;
            SetUpFile();
            primaryInput = input.actions.FindAction("PrimaryButton");
            secondaryInput = input.actions.FindAction("SecondaryButton");
            homeInput = input.actions.FindAction("MenuButton");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeSceneToMain(bool external)
    {
        if (external || homeInput.triggered)
        {
            SceneManager.LoadScene(0);
            isListeningForButtonInput = true;
        }
    }

    public void SelectGameMode(bool useControllerMovement)
    {
        if (isListeningForButtonInput && (primaryInput.triggered || secondaryInput.triggered))
        {
            isControllermovement = useControllerMovement;
            isListeningForButtonInput = false;
            SceneManager.LoadScene(1);
        }
    }

    public bool GetIsControllermovement()
    {
        return isControllermovement;
    }

    void SetUpFile()
    {
        if (recordData)
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/Munchhausen_Entry_Logs/");
            string dateAndTime = System.DateTime.Now.ToString().Replace('/', '_').Replace(':', '_').Replace('.', '_').Replace(' ', '-');
            filePath = Application.persistentDataPath + "/Munchhausen_Entry_Logs/" + dateAndTime + ".txt";
            File.Create(filePath);
        }
        else
        {
            Debug.Log("Would Create Entry Log");
        }
    }

    public void WriteEntryInFile(bool controllerMovement, bool finish, int coinCount, int goalCount, float goalAverageDistanceToCenter, int obstacleCount)
    {
        if (recordData)
        {
            string[] message = new string[8];
            message[0] = System.DateTime.Now.ToLongTimeString() + ":";
            if (controllerMovement)
            {
                message[1] = "Input Mode: Controller";
            }
            else
            {
                message[1] = "Input Mode: Head Movement";
            }
            if (finish)
            {
                message[2] = "Finished";
            }
            else
            {
                message[2] = "Not Finished";
            }
            message[3] = "Coins: " + coinCount;
            message[4] = "Goals: " + goalCount;
            message[5] = "Average Distance to Goal Center: " + goalAverageDistanceToCenter;
            message[6] = "Obstacles: " + obstacleCount;
            message[7] = "";
            File.AppendAllLines(filePath, message);
        }
        else
        {
            Debug.Log("Would Write Entry");
        }
    }
}
