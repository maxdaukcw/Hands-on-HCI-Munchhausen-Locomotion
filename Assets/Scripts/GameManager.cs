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
            Directory.CreateDirectory(Application.streamingAssetsPath + "/Munchhausen_Entry_Logs/");
            string dateAndTime = System.DateTime.Now.ToString().Replace(':', '_').Replace('.', '_').Replace(' ', '-');
            filePath = Application.streamingAssetsPath + "/Munchhausen_Entry_Logs/" + dateAndTime + ".txt";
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
            string message = System.DateTime.Now.ToLongTimeString() + ":\n";
            if (controllerMovement)
            {
                message += "Input Mode: Controller\n";
            }
            else
            {
                message += "Input Mode: Head Movement\n";
            }
            if (finish)
            {
                message += "Finished\n";
            }
            else
            {
                message += "Not Finished\n";
            }
            message += "Coins: " + coinCount + "\nGoals: " + goalCount + "\nAverage Distance to Goal Center: " + goalAverageDistanceToCenter + "\nObstacles: " + obstacleCount + "\n";
            File.AppendAllText(filePath, message);
        }
        else
        {
            Debug.Log("Would Write Entry");
        }
    }
}
