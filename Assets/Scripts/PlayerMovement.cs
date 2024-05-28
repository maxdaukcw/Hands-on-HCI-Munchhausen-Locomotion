using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public PlayerInput input;
    InputAction moveAction;
    public Transform parkour;
    public Transform head;

    bool useMovement = true;
    bool useJoystickControlls = true;
    public float speed = 5f;
    // Start is called before the first frame update
    void Start()
    {
        useJoystickControlls = GameObject.FindGameObjectWithTag("Game Manager").GetComponent<GameManager>().getIsControllermovement();
        moveAction = input.actions.FindAction("JoystickControls");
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
    }
}
