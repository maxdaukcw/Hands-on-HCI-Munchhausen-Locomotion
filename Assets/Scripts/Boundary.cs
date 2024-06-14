using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boundary : MonoBehaviour
{
    public float maxTimer = 4f;
    float timer;
    bool isCountingDown = false;

    public GameObject wall;
    public PlayerMovement movement;
    public Cannonball cannonball;

    // Start is called before the first frame update
    void Start()
    {
        timer = maxTimer;
    }

    // Update is called once per frame
    void Update()
    {
        if (isCountingDown && movement.IsMoving())
        {
            timer -= Time.deltaTime;
            movement.countdownText.SetActive(true);
            movement.countdownCounter.text = "Return to Play Area\n" + Mathf.RoundToInt(timer); // easy workaround to display warning
            if (timer <= 0f)
            {
                CountdownTimedOut();
            }
        }
    }

    public void StartCountingDown()
    {
        isCountingDown = true;
    }

    public void StopCountingDown()
    {
        isCountingDown = false;
        timer = maxTimer;
        movement.countdownText.SetActive(false);
    }

    void CountdownTimedOut()
    {
        cannonball.OnRunFinished(PlayerMovement.Finish.boundary);
    }

    public void OnWarningEnter()
    {
        wall.SetActive(true);
    }

    public void OnWarningExit()
    {
        wall.SetActive(isCountingDown);
    }
}
