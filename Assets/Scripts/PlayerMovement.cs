using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    public PlayerInput input;
    InputAction moveAction;
    public Transform parkour;
    public Transform head;

    InputAction primaryAction;
    public GameObject startAndStopText;
    public GameObject countdownText;
    public TextMeshProUGUI countdownCounter;
    float countdown = 3f;
    bool isCountingDown = false;

    bool canPauseAndUnpause = true;
    GameManager gameManager = GameManager.instance;
    public GameObject finishedText;
    public TextMeshProUGUI finishedMessage;

    public Canvas selfAdjustingUi;

    bool useMovement = false;
    bool useJoystickControlls = true;
    public float speed = 5f;
    
    void Start()
    {
        useJoystickControlls = gameManager.GetIsControllermovement();
        moveAction = input.actions.FindAction("JoystickControls");
        primaryAction = input.actions.FindAction("PrimaryButton");
    }

    // Update is called once per frame
    void Update()
    {
        if (canPauseAndUnpause)
        {
            if (useMovement)
            {
                Vector2 inputVector;
                if (useJoystickControlls)
                {
                    inputVector = moveAction.ReadValue<Vector2>();
                }
                else
                {
                    inputVector = new(head.forward.x, head.forward.y);
                }
                Vector3 direction = new(inputVector.x, inputVector.y, 1f);
                direction = -speed * Time.deltaTime * direction; // negative speed needed because we move the parkour and not the player
                parkour.position += direction;
            }
            else
            {
                if (isCountingDown)
                {
                    countdown -= Time.deltaTime;
                    if (countdown > 0)
                    {
                        countdownCounter.text = "" + Mathf.RoundToInt(countdown);
                    }
                    else
                    {
                        isCountingDown = false;
                        countdown = 3f;
                        startAndStopText.SetActive(false);
                        countdownText.SetActive(false);
                        useMovement = true;
                    }
                }
            }
        }
    }

    public void StartAndStop()
    {
        if (primaryAction.triggered)
        {
            if (canPauseAndUnpause)
            {
                if (useMovement)
                {
                    useMovement = false;
                    startAndStopText.SetActive(true);
                }
                else
                {
                    isCountingDown = true;
                    countdownText.SetActive(true);
                }
            }
            else
            {
                gameManager.ChangeSceneToMain(true);
            }
        } 
    }

    public void StopMovementOnFinish(bool finish, int coinCount, int goalCount, float goalAverageDistanceToCenter, int obstacleCount)
    {
        useMovement = false;
        canPauseAndUnpause = false;
        startAndStopText.SetActive(false);
        countdownText.SetActive(false);
        string message = "You passed "+goalCount+" Goals\nand\ncollected "+coinCount+" Coins\n\nPress \"A\" / \"X\" / \"Home\" to Return to Menu";
        if (finish)
        {
            message = "You finished the parkour\n\n" + message;
        }
        else
        {
            message = "You hit the ground\n\n" + message;
        }
        finishedMessage.text = message;
        finishedText.SetActive(true);
        gameManager.WriteEntryInFile(useJoystickControlls, finish, coinCount, goalCount, goalAverageDistanceToCenter, obstacleCount);
    }
}
