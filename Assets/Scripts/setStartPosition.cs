using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class setStartPosition : MonoBehaviour
{
    [SerializeField]GameObject[] Doors;
    private persistanceData persistance;
    private void Awake()
    {
        persistance = Resources.Load<persistanceData>("persistanceData");
    }
    private void OnEnable()
    {
        Debug.Log("The script was enable");
       
        moveStartPosition();
        
    }
    // Start is called before the first frame update
    public void moveStartPosition()
    {
        //if (persistanceData.shIns.lastScene!=null) {
             Doors = GameObject.FindGameObjectsWithTag("Door");
             for (int i=0;i<Doors.Length;i++)
             {
           
            if (Doors[i].GetComponent<doorManager>().SceneTarget.SceneName==persistance.lScene)
                 {
                     Debug.Log("Da door is the door:"+i);
                     gameObject.transform.position = new Vector3(Doors[i].GetComponent<Transform>().position.x, transform.position.y,transform.position.z);
                     return;
                 }
             }
            
        //}
    }

    // Update is called once per frame
  
}
