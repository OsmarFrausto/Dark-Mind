using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName ="persistanceData",menuName = "Persistance")]
public class persistanceData : ScriptableObject
{
    public Scene lastScene, currentScene;
    public string SceneName,Name,lScene;
    public static persistanceData shIns;
    sceneManager sManager;
    private void OnEnable()
    {
        lScene = null;
    }
    public void setCurrentScene(Scene thisScene)
    {
        currentScene = thisScene;
    }
    public void setLastScene(Scene thisScene)
    {
        
        lastScene = thisScene;
        lScene = lastScene.name;
    }
    public void ChangeNames(string sn,string n)
    {
        SceneName = sn;
        Name = n;
    }
}
