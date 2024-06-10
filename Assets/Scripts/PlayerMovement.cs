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

    bool useMovement = false;
    bool useJoystickControlls = true;
    public float speed = 5f;
    int pressCounter = 0;
    // Start is called before the first frame update
    void Start()
    {
        useJoystickControlls = GameObject.FindGameObjectWithTag("Game Manager").GetComponent<GameManager>().getIsControllermovement();
        moveAction = input.actions.FindAction("JoystickControls");
        primaryAction = input.actions.FindAction("PrimaryButton");
    }

    // Update is called once per frame
    void Update()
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

    public void StartAndStop()
    {
        if (primaryAction.triggered)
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
        
    }
}
