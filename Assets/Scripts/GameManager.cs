using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum Gamestate
{
    menu,
    inGame,
    Dead,
    Pause
}
public enum InGameState
{
    cinematic,
    playerControl,
    target
}
public class GameManager : MonoBehaviour
{
    public bool FadeInInThisScene=false;
    public static GameManager SharedInstance;
    public Gamestate CurrentGamestate = Gamestate.inGame;
    public InGameState CurrentPlayerState = InGameState.playerControl;
    public string objectText;
    public persistanceData persistance;
    private void Awake()
    {
        if (SharedInstance == null)
        {
            SharedInstance = this;
        }
      
       persistance = Resources.Load<persistanceData>("persistanceData");
            
        

    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ChangeGameState(Gamestate newGameState)
    {
        CurrentGamestate = newGameState;
    }
    public void ChangePlayerState(InGameState newGameState)
    {
        CurrentPlayerState = newGameState;
    }
}
