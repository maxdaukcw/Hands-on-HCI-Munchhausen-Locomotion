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

    public Cannonball cannonball;

    private float secretSpeedFactor = 1f;
    private InputAction secretInput;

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
            secretInput = input.actions.FindAction("SideBumper");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeSceneToMain(bool external)
    {
        if (homeInput.triggered && SceneManager.GetActiveScene().name == "Level")
        {
            cannonball.OnRunFinished(PlayerMovement.Finish.quit);
        }
        if (external || homeInput.triggered)
        {
            SceneManager.LoadScene(0);
            isListeningForButtonInput = true;
            secretSpeedFactor = 1f;
        }
    }

    public void SelectGameMode(bool useControllerMovement)
    {
        if (isListeningForButtonInput)
        {
            if (secretInput.IsPressed())
            {
                if (primaryInput.IsPressed() && secondaryInput.IsPressed())
                {
                    secretSpeedFactor = 2f;
                } 
            }
            else
            {
                if (primaryInput.triggered || secondaryInput.triggered)
                {
                    isControllermovement = useControllerMovement;
                    isListeningForButtonInput = false;
                    SceneManager.LoadScene(1);
                }
            }
        }
    }

    public bool GetIsControllermovement()
    {
        return isControllermovement;
    }

    public float GetSecretSpeedFactor()
    {
        return secretSpeedFactor;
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

    public void WriteEntryInFile(bool controllerMovement, PlayerMovement.Finish finish, int coinCount, int goalCount, float goalAverageDistanceToCenter, int obstacleCount, float obstacleTime, float boundaryTime, float totalTime)
    {
        string[] message = new string[11];
        message[0] = System.DateTime.Now.ToLongTimeString() + ":";
        if (controllerMovement)
        {
            message[1] = "Input Mode: Controller";
        }
        else
        {
            message[1] = "Input Mode: Head Movement";
        }
        switch (finish)
        {
            case PlayerMovement.Finish.finished:
                message[2] = "Finished";
                break;
            case PlayerMovement.Finish.ground:
                message[2] = "Not Finished (Ground Hit)";
                break;
            case PlayerMovement.Finish.boundary:
                message[2] = "Not Finished (Boundary Left)";
                break;
            case PlayerMovement.Finish.quit:
                message[2] = "Quit";
                break;
            default:
                break;
        }
        message[3] = "Coins: " + coinCount;
        message[4] = "Goals: " + goalCount;
        message[5] = "Average Distance to Goal Center: " + goalAverageDistanceToCenter;
        message[6] = "Obstacles: " + obstacleCount;
        message[7] = "Time spent in Obstacles: " + obstacleTime;
        message[8] = "Time spent outside of Boundary: " + boundaryTime;
        message[9] = "Total Time: " + totalTime;
        message[10] = "";
        if (recordData)
        { 
            File.AppendAllLines(filePath, message);
        }
        else
        {
            Debug.Log("Would Write Entry");
            foreach (string item in message)
            {
                Debug.Log(item);
            }
        }
    }
}
