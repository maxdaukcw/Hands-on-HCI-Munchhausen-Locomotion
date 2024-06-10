using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannonball : MonoBehaviour
{
    int coinCount = 0;
    int goalCount = 0;
    public PlayerMovement movementScript;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        string tag = other.tag;
        Debug.Log(tag);
        switch (tag)
        {
            case "Coin":
                coinCount++;
                break;

            case "Goal":
                goalCount++;
                break;

            case "Ground":
                movementScript.StopMovementOnFinish(false, coinCount, goalCount);
                break;

            case "Final Goal":
                movementScript.StopMovementOnFinish(true, coinCount, goalCount);
                break;

            default:
                break;
        }
    }
}
