using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;


public class LeggingManager : MonoBehaviour
{ 
    public static LeggingManager instance;
    
    public TextMeshProUGUI BarrelCountField;

    public TextMeshProUGUI ArrestsField;

    public Goal BarGoal;

   // public int ArrestsScore = 0;

    public PlayerController player;

    public int currentScore = 0;
    public int barrelCount = 0;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        currentScore = 0;
        barrelCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        //BarrelCountField.text = "" + BarGoal.score;

        ArrestsField.text = "" + player.arrests;
    }

   /* public void AddArrest(int playerChar)
    {
        if(playerChar == 0) {ArrestsScore++;}
    }*/

    public void AddScore(int value)
    {
        barrelCount++; 
        currentScore += value;  
    }
}


