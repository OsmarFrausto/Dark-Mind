using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class InterfaceManager : MonoBehaviour
{
    
    public Text text;
    [SerializeField] Image BlackCortine;
    public RectTransform textBox;
    Vector2 textBoxSpeed = Vector2.zero;
    float speed = 0f;
   
    // Start is called before the first frame update
     void Awake()
    {
        
           
            BlackCortine = GameObject.Find("Courtine").GetComponent<Image>();
            textBox = GameObject.Find("texBox").GetComponent<RectTransform>();
           
       
        textBox.transform.position = new Vector2(textBox.transform.position.x,-70f);
        if (GameManager.SharedInstance.FadeInInThisScene)
        {
            BlackCortine.color = new Color(0, 0, 0, 1);
        }
        else
        {
            BlackCortine.color = new Color(0, 0, 0, 0);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.SharedInstance.FadeInInThisScene)
        {
            StartCoroutine(Initialfadein());

        }
        text.text = GameManager.SharedInstance.objectText;
    }
    private void FixedUpdate()
    {
        
    }
    public void fadeout()
    {
        BlackCortine.color = new Color(BlackCortine.color.r, BlackCortine.color.g, BlackCortine.color.b, Mathf.SmoothDamp(BlackCortine.color.a, 1f, ref speed, 0.175f));
       
    }
    public IEnumerator Initialfadein()
    {
        fadein();
        
        yield return new WaitForSeconds(2f);
        GameManager.SharedInstance.FadeInInThisScene = false;

    }
    public void showUp()
    {
            textBox.transform.position = Vector2.SmoothDamp(textBox.transform.position, new Vector2(textBox.transform.position.x, 70f), ref textBoxSpeed, 0.25f);
        

    }
    public void showDown()
    {
        textBox.transform.position = Vector2.SmoothDamp(textBox.transform.position, new Vector2(textBox.transform.position.x, -70f), ref textBoxSpeed, 0.25f);


    }
    public void fadein()
    {
        BlackCortine.color = new Color(BlackCortine.color.r, BlackCortine.color.g, BlackCortine.color.b, Mathf.SmoothDamp(BlackCortine.color.a, 0f, ref speed, 0.5f));
    }
}
