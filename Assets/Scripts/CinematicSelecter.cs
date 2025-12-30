using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CinematicSelecter : MonoBehaviour
{
    CinematicManager CinemaManager;
    public cinematicName cinematicTriggering = cinematicName.testCinematic;
    
   
    private void Awake()
    {
        CinemaManager = GetComponent<CinematicManager>();
        

    }
}
