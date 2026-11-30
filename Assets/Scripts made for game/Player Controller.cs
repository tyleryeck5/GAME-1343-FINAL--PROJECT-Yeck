using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerController : MonoBehaviour
{

    public int inputNumber = 0;

    public float moveSpeed = 5;

    public float rotateRate = 180;

    public int arrests = 0;

    InputData input;

    Rigidbody rb;

    Vector3 startingLocation;

    Quaternion startingRotation;
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();

        startingLocation = gameObject.transform.position;

        startingRotation = gameObject.transform.rotation;
    }


    void Update()
    {
        input = InputPoller.reference.GetInput(inputNumber);

        MovePlayer(input.leftStick.y);

        RotatePlayer(input.leftStick.x);
    }

    void MovePlayer(float value)
    {
        if (!rb)
        {
            Debug.LogError(gameObject.name + " has no rigid body, cannot move.");
            return;
        }
        rb.linearVelocity = value * moveSpeed * gameObject.transform.forward;
    }

    void RotatePlayer(float value)
    {
        gameObject.transform.Rotate(Time.deltaTime * value * rotateRate * Vector2.up);
    }
    public void Reset()
    {
       // Instantiate(gameObject.transform.position, gameObject.transform.rotation);

        gameObject.transform.position = startingLocation;

        gameObject.transform.rotation = startingRotation;

        rb.angularVelocity = Vector3.zero;

        rb.linearVelocity = Vector3.zero;
    }
    public void AddArrest()
    {
        arrests++;
    }
}
