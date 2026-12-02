using UnityEngine;

public class Goal : MonoBehaviour
{
    public int barrelScore = 0;

    public int count = 0;

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("Goal: " + other.gameObject.name);

        Barrel bs = other.gameObject.GetComponentInParent<Barrel>();
        if (bs)
        {
            barrelScore+=100;
            count++;
            LeggingManager.instance.AddScore(barrelScore); 

            Debug.Log("Barrel score: "+ barrelScore + " " + "Barrel Count: "+ count);
            Destroy(bs.gameObject);
        }
    }
}
