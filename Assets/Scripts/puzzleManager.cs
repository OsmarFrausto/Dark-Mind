using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class puzzleManager : MonoBehaviour
{
    // Start is called before the first frame update

    GameObject selecter;
    [SerializeField] Text[] numberText;
    public float width=531f;
    int selection = 0;
    void Awake()
    {
        selecter = GameObject.Find("Selecter");
        
            
        

    }
        
        
    void Start()
    {
        

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            selection++;
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            selection--;
        }
        if (selection < 0)
        {

            selection = 3;
        }
        if (selection > 3)
        {
            selection = 0;
        }
        if (selection == 0)
        {
            selecter.transform.position = new Vector3(width*(1/4)+50f, selecter.transform.position.y, selecter.transform.position.z);
        }
        if (selection == 1)
        {
            selecter.transform.position = new Vector3(150f, selecter.transform.position.y, selecter.transform.position.z);
        }
        if (selection == 2)
        {
            selecter.transform.position = new Vector3(320f, selecter.transform.position.y, selecter.transform.position.z);
        }
        if (selection == 3)
        {
            selecter.transform.position = new Vector3(width*(4/4)-50f, selecter.transform.position.y, selecter.transform.position.z);
        }
        

    }
}

