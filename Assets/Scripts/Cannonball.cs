using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannonball : MonoBehaviour
{
    int coinCount = 0;
    int goalCount = 0;
    public PlayerMovement movementScript;

    public Transform centerEye;
    public Transform cannonball;
    public Transform center;
    public BoxCollider colliderVolume;
    public float centerEyeToHeadDistance = 0.2f;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 tipOfHead = centerEye.position + (centerEye.position - cannonball.position).normalized * centerEyeToHeadDistance;
        Vector3 middle = cannonball.position + (tipOfHead - cannonball.position ) / 2f;
        Vector3 cannonballToTip = tipOfHead - cannonball.position;
        float colliderLength = cannonballToTip.magnitude;
        colliderVolume.size = new Vector3(0.5f, colliderLength, 0.5f);
        center.SetPositionAndRotation(middle,  Quaternion.FromToRotation(cannonball.position, cannonballToTip));
    }

    private void OnTriggerEnter(Collider other)
    {
        string tag = other.tag;
        switch (tag)
        {
            case "Coin":
                coinCount++;
                other.gameObject.SetActive(false);
                break;

            case "Goal":
                goalCount++;
                other.enabled = false;
                break;

            case "Ground":
                movementScript.StopMovementOnFinish(false, coinCount, goalCount);
                break;

            case "Final Goal":
                other.enabled = false;
                movementScript.StopMovementOnFinish(true, coinCount, goalCount);
                break;

            default:
                break;
        }
    }
}
