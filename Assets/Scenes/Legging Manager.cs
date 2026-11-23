using UnityEngine;
using TMPro;


public class LeggingManager : MonoBehaviour
{ 
    public static LeggingManager instance;
    
    public TextMeshProUGUI BarrelCountField;

    public TextMeshProUGUI ArrestsField;

    public Goal BarGoal;

    public int ArrestsScore = 0;

    public PlayerController player;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        //BarrelCountField.text = "" + BarGoal.score;

        ArrestsField.text = ArrestsScore.ToString();
    }

    public void AddArrest(int playerChar)
    {
        if(playerChar == 0) {ArrestsScore++;}
    }
}

