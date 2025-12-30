using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum cinematicName
{
    testCinematic,
    enteringTheHouse
}
public class CinematicManager : MonoBehaviour
{
    bool startTimer=false;
    [SerializeField]float timer=0;
    cinematicName Cinematic;
    playerManagment player;
    
    // Start is called before the first frame update
    private void Awake()
    {
        player = GameObject.Find("player").GetComponent<playerManagment>();   
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    public void Update()
    {
       
        if (startTimer)
        {
            timer += Time.deltaTime;
        }
    }
    public void RestartTimer()
    {
        timer = 0;
    }
    public void StartCinematic(cinematicName cinematicSelected)
    {
        GameManager.SharedInstance.ChangePlayerState(InGameState.cinematic);
        
        startTimer = true;
        if (cinematicSelected == cinematicName.testCinematic) {
            testCinematic();
        }
        if (cinematicSelected == cinematicName.enteringTheHouse)
        {
            enteringTheHouse();
        }
    }
    void endCinematic()
    {
       
        startTimer = false;
        player.playCinematic = false;
        GameManager.SharedInstance.ChangePlayerState(InGameState.playerControl);

    }
    void testCinematic()
    {
        
        if (timer >= 0)
        {
            player.transform.position = new Vector2(player.transform.position.x+0.1f,player.transform.position.y);
        }
        //endcinematic
        if (timer >= 2f)
        {
            endCinematic();
        }
    }
    void enteringTheHouse()
    {
        if (timer>=0)
        {
            //No haga nda
        }
        if (timer >= 1f && timer<=3f)
        {
            player.transform.position = new Vector2(player.transform.position.x - 0.2f, player.transform.position.y);

        }
        if (timer >=4 && timer<=5) {

          
        }
        if (timer >= 5f)
        {
            endCinematic();
        }
    }
}
