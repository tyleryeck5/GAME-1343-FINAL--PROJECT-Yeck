using UnityEngine;

public class Goal : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Goal: " + other.gameObject.name);

        Barrel bs = other.gameObject.GetComponent<Barrel>();
        if (bs)
        {
            LeggingManager.instance.AddScore(bs.barrelScore); 

            Debug.Log("Barrel score: "+ bs.barrelScore);

            Destroy(bs);
        }
    }
}
