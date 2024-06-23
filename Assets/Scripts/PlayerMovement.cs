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
    readonly GameManager gameManager = GameManager.instance;
    public GameObject finishedText;
    public TextMeshProUGUI finishedMessage;

    public Canvas selfAdjustingUi;

    bool useMovement = false;
    bool useJoystickControlls = true;
    public float speed = 5f;

    public float degreeOfMotion = 60f;
    float magicNumber = 3f;
    float magicEquation = 0.866f;

    float movementTimer = 0f;

    public AudioSource audioSource;
    public AudioClip failureSound;

    bool playCannonShotSound = true;
    public AudioSource cannonShotSource;

    public enum Finish
    {
        finished, ground, boundary, quit
    }
    
    void Start()
    {
        useJoystickControlls = gameManager.GetIsControllermovement();
        speed *= gameManager.GetSecretSpeedFactor();
        moveAction = input.actions.FindAction("JoystickControls");
        primaryAction = input.actions.FindAction("PrimaryButton");
        CalculateMagicNumbers();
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
                    inputVector = moveAction.ReadValue<Vector2>() * magicEquation; // calculation *magicEquation needed to scale input to degreeOfMotion° field of motion
                }
                else
                {
                    inputVector = new(Mathf.Clamp(head.forward.x, -magicEquation, magicEquation), Mathf.Clamp(head.forward.y, -magicEquation, magicEquation)); //input is clamped within degreeOfMotion° field of motion
                }
                Vector3 direction = new(inputVector.x, inputVector.y, 1f);
                direction = -speed * Time.deltaTime * direction; // negative speed needed because we move the parkour and not the player
                parkour.position += direction;
                movementTimer += Time.deltaTime;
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
                        audioSource.Play();
                        if (playCannonShotSound)
                        {
                            cannonShotSource.Play();
                            playCannonShotSound = false;
                        }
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
                    audioSource.Stop();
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

    public void StopMovementOnFinish(Finish finish, int coinCount, int goalCount, float goalAverageDistanceToCenter, int obstacleCount, float obstacleTime, float boundaryTime)
    {
        useMovement = false;
        canPauseAndUnpause = false;
        startAndStopText.SetActive(false);
        countdownText.SetActive(false);
        audioSource.Stop();
        string message = "You passed "+goalCount+" Goals\nand\ncollected "+coinCount+" Coins\n\nPress \"A\" / \"X\" / \"Home\" to Return to Menu";
        bool finished = false;
        switch (finish)
        {
            case Finish.finished:
                message = "You finished the parkour\n\n" + message;
                finished = true;
                break;

            case Finish.ground:
                message = "You hit the ground\n\n" + message;
                break;

            case Finish.boundary:
                message = "You left the parkour\n\n" + message; 
                break;

            default:
                break;
        }
        if (!finished)
        {
            audioSource.clip = failureSound;
            audioSource.loop = false;
            audioSource.PlayDelayed(0.25f);
        }
        finishedMessage.text = message;
        finishedText.SetActive(true);
        gameManager.WriteEntryInFile(useJoystickControlls, finish, coinCount, goalCount, goalAverageDistanceToCenter, obstacleCount, obstacleTime, boundaryTime, movementTimer);
    }

    public bool IsMoving()
    {
        return useMovement;
    }

    void CalculateMagicNumbers()
    {
        magicNumber = 180 / degreeOfMotion;
        magicEquation = Mathf.Sqrt(magicNumber) / 2;
    }
}
