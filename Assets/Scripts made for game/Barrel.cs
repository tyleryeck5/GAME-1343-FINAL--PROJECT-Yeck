using UnityEngine;

public class Barrel : MonoBehaviour
{
    Vector3 StartingLocation= Vector3.zero;
    Quaternion StartingRotation= Quaternion.identity;

    Rigidbody rb;

    //public int barrelScore = 100; 

    void Start()
    {
        StartingLocation = gameObject.transform.position;
        StartingRotation = gameObject.transform.rotation;
        rb = gameObject.GetComponent<Rigidbody>();
    }

    
}
