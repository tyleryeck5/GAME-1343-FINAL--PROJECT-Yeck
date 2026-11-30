using UnityEngine;

public class Arrest : MonoBehaviour

    
{
    //public PlayerController player;

    Rigidbody rb;
    
    Vector3 startingLocation;
    
    Quaternion startingRotation;

    void Start()
    { 
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        
    }
   
    private void OnTriggerEnter(Collider other)
    {
        PlayerController pc = other.gameObject.GetComponent<PlayerController>();
        
        if(pc)
        {
            pc.AddArrest();

            pc.Reset();

            //this.RemoveFromWorld();

            return;
        }
    }

   /* public void RemoveFromWorld()
    {
        Destroy(gameObject);
    }*/
}
