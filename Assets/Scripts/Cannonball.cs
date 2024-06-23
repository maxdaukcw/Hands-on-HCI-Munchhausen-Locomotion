using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannonball : MonoBehaviour
{
    int coinCount = 0;
    int goalCount = 0;
    float goalDistanceToCenterSum = 0;
    int obstacleCount = 0;
    bool enteredObstacleThisFrame = false;
    int inNObstacles = 0;
    float obstacleTime = 0f;
    bool leftBoundaryThisFrame = false;
    int isOutsideOfNBoundaries = 0;
    float boundaryTime = 0f;
    public PlayerMovement movementScript;

    public Transform centerEye;
    public Transform cannonball;
    public Transform center;
    public BoxCollider colliderVolume;
    public float centerEyeToHeadDistance = 0.2f;

    public AudioSource audioSource;
    public AudioClip[] audioClips;
    
    // Start is called before the first frame update
    void Start()
    {
        GameManager.instance.cannonball = this;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCollider();
        UpdateTimers();
    }

    private void OnTriggerEnter(Collider other)
    {
        Boundary boundary;
        string tag = other.tag;
        switch (tag)
        {
            case "Coin":
                coinCount++;
                other.gameObject.SetActive(false);
                PlaySound(0);
                break;

            case "Goal":
                goalCount++;
                other.enabled = false;
                goalDistanceToCenterSum += CalculateDistanceToCenter(other.gameObject.transform);
                PlaySound(1);
                break;

            case "Ground":
                OnRunFinished(PlayerMovement.Finish.ground);
                PlaySound(2);
                break;

            case "Final Goal":
                other.gameObject.SetActive(false);
                goalCount++;
                goalDistanceToCenterSum += CalculateDistanceToCenter(other.gameObject.transform);
                OnRunFinished(PlayerMovement.Finish.finished);
                PlaySound(3);
                break;

            case "Obstacle":
                enteredObstacleThisFrame = inNObstacles == 0;
                obstacleCount++;
                inNObstacles++;
                //other.enabled = false;
                PlaySound(4);
                break;

            case "Boundary":
                leftBoundaryThisFrame = isOutsideOfNBoundaries == 0;
                isOutsideOfNBoundaries++;
                boundary = other.gameObject.GetComponentInParent<Boundary>();
                boundary.StartCountingDown();
                break;

            case "Boundary Warning":
                boundary = other.gameObject.GetComponentInParent<Boundary>();
                boundary.OnWarningEnter();
                break;

            default:
                break;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Boundary boundary;
        string tag = other.tag;
        switch (tag)
        {
            case "Obstacle":
                inNObstacles--;
                break;
            
            case "Boundary":
                isOutsideOfNBoundaries--;
                boundary = other.gameObject.GetComponentInParent<Boundary>();
                boundary.StopCountingDown();
                break;

            case "Boundary Warning":
                boundary = other.gameObject.GetComponentInParent<Boundary>();
                boundary.OnWarningExit();
                break;

            default:
                break;
        }
    }

    void UpdateCollider()
    {
        Vector3 tipOfHead = centerEye.position + (centerEye.position - cannonball.position).normalized * centerEyeToHeadDistance;
        Vector3 middle = cannonball.position + (tipOfHead - cannonball.position) / 2f;
        Vector3 cannonballToTip = tipOfHead - cannonball.position;
        float colliderLength = cannonballToTip.magnitude;
        colliderVolume.size = new Vector3(0.5f, colliderLength, 0.5f);
        center.SetPositionAndRotation(middle, Quaternion.FromToRotation(cannonball.position, cannonballToTip));
    }

    void UpdateTimers()
    {
        if (inNObstacles > 0 && !enteredObstacleThisFrame)
        {
            obstacleTime += Time.deltaTime;
        }
        if (isOutsideOfNBoundaries > 0 && !leftBoundaryThisFrame)
        {
            boundaryTime += Time.deltaTime;
        }
        if (enteredObstacleThisFrame)
        {
            enteredObstacleThisFrame = false;
        }
        if (leftBoundaryThisFrame)
        {
            leftBoundaryThisFrame = false;
        }
    }

    public void OnRunFinished(PlayerMovement.Finish finish)
    {
        movementScript.StopMovementOnFinish(finish, coinCount, goalCount, AverageDistanceToCenter(), obstacleCount, obstacleTime, boundaryTime);
    }

    float CalculateDistanceToCenter(Transform goal)
    {
        Vector2 headPosition = new (centerEye.position.x, centerEye.position.y);
        Vector2 goalPosition = new(goal.position.x, goal.position.y);
        Vector2 distance = goalPosition - headPosition;
        return distance.magnitude;
    }

    float AverageDistanceToCenter()
    {
        return goalDistanceToCenterSum / goalCount;
    }

    void PlaySound(int i)
    {
        audioSource.clip = audioClips[i];
        audioSource.Play();
    }
}
