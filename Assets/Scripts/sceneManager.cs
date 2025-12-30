using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class sceneManager : MonoBehaviour
{
    public static sceneManager sheard;
    playerManagment player;
    public InterfaceManager UI;
    bool isFadeOut=false;
    public SceneField WhereToGo;
    setStartPosition startposition;
    public Scene currentScene,lastScene;
    persistanceData persistance;
    // Start is called before the first frame update
    private void Awake()
    {
        if (sheard==null)
        {
            sheard = this;
        }
        persistance = Resources.Load<persistanceData>("persistanceData");
        startposition = GetComponent<setStartPosition>();
        player = GameObject.Find("player").GetComponent<playerManagment>();
        UI = GameObject.Find("Panel").GetComponent<InterfaceManager>();
        persistance.setCurrentScene(SceneManager.GetActiveScene());
       
    }
    void Start()
    {
        currentScene = SceneManager.GetActiveScene();
       
    }
    private void FixedUpdate()
    {
      
    }
 
    

    
    // Update is called once per frame
    void Update()
    {
        
        WhereToGo = player.doorTarget;
        if (isFadeOut)
        {
            UI.fadeout();
        }
    }
    public void loadScene()
    {
        GameManager.SharedInstance.ChangePlayerState(InGameState.cinematic);
        lastScene = currentScene;
        
        StartCoroutine(delay());
    }
    IEnumerator delay()
    {
        persistance.setLastScene(SceneManager.GetActiveScene());
        yield return new WaitForSeconds(0.5f);
        isFadeOut = true;
        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene(WhereToGo);
        
    }
}
