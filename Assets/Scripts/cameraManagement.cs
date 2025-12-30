using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraManagement : MonoBehaviour
{
    public Transform target,startCamPosition;
     Vector3 speed = Vector3.zero;
    public float offsetY=10f;
    public Camera CamSettings;
    public void Awake()
    {
        CamSettings = GetComponent<Camera>();
        
        target = GameObject.Find("player").GetComponent<Transform>();
        startCamPosition = GameObject.Find("cameraStartPosition").GetComponent<Transform>();
        
    // Start is called before the first frame update
    
    }
    void Start()
    {
        this.transform.position = new Vector3(startCamPosition.transform.position.x, startCamPosition.transform.position.y, this.transform.position.z);
    }
    // Update is called once per frame

    void FixedUpdate()
    {
        this.transform.position = Vector3.SmoothDamp(this.transform.position, new Vector3(target.transform.position.x,target.transform.position.y+(offsetY),this.transform.position.z), ref speed, 0.5f);
    }
}
