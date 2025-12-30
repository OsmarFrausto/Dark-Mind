using UnityEngine;
using System.Timers;
using System.Collections;
using System.Collections.Generic;

public class playerManagment : MonoBehaviour
{
    Camera mainCamera;
    [HideInInspector]public CinematicManager MovieManager;
    Rigidbody2D rb2;
    [HideInInspector]public InterfaceManager interfaceManager;
    public Transform mueble;
    public Transform save;
     public Transform startPosition;
    [SerializeField] cameraManagement Camera;
    InfoManager objectTargeted;
    string ObjectTexted = "Default";
    public float Speed = 10f;
    bool enableTarget = false;
    float speed = 10f;
    public bool playCinematic=false;
    bool shrink;
    bool isTouchingTheExit=false;
    public CinematicSelecter selection;
    
    Animator doorAnimator;
    public SceneField doorTarget;
    // Start is called before the first frame update

    private void Awake()
    {
       
        save = GameObject.Find("player").GetComponent<Transform>();
        rb2 = this.GetComponent<Rigidbody2D>();
        interfaceManager = GameObject.Find("Panel").GetComponent<InterfaceManager>();
        MovieManager = GameObject.Find("GameManager").GetComponent<CinematicManager>();
        startPosition = GameObject.Find("playerStartPosition").GetComponent<Transform>();
         
    }



    void Start()
    {
        this.transform.position = new Vector3(startPosition.transform.position.x, startPosition.transform.position.y, this.transform.position.z);

    }

    // Update is called once per frame
    void Update()
    {
       


        if (shrink)
        {
            targetObject();

        }
        else
        {
            untargetObject();
        }
        if (GameManager.SharedInstance.CurrentPlayerState != InGameState.cinematic && GameManager.SharedInstance.CurrentGamestate == Gamestate.inGame)
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                if (isTouchingTheExit == true)
                {
                    
                    //TODO: Change scene
                    Debug.Log("Activate animation");
                    doorAnimator.SetBool("Open", true);
                    sceneManager.sheard.loadScene();
                }
                if (enableTarget)
                {

                    if (GameManager.SharedInstance.CurrentPlayerState == InGameState.playerControl)
                    {
                        GameManager.SharedInstance.ChangePlayerState(InGameState.target);
                        Camera.target = mueble;
                        shrink = true;



                        rb2.linearVelocity = new Vector2(0, rb2.linearVelocity.y);

                    }
                    else if (GameManager.SharedInstance.CurrentPlayerState == InGameState.target)
                    {
                        GameManager.SharedInstance.ChangePlayerState(InGameState.playerControl);
                        Camera.target = save;


                        shrink = false;
                    }
                }
            }
        }
    }
    
    private void FixedUpdate()
    {
        if (playCinematic)
        {
            MovieManager.StartCinematic(selection.cinematicTriggering);
            
        }
       

        if (GameManager.SharedInstance.CurrentGamestate == Gamestate.inGame && GameManager.SharedInstance.CurrentPlayerState == InGameState.playerControl) {
            if (Input.GetKey(KeyCode.D))
            {
                rb2.linearVelocity = new Vector2(Speed, rb2.linearVelocity.y);
            }
            else
            {
                rb2.linearVelocity = new Vector2(0, rb2.linearVelocity.y);
            }

            if (Input.GetKey(KeyCode.A))
            {
                rb2.linearVelocity = new Vector2(-Speed, rb2.linearVelocity.y);
            }
        }
        else
        {
            rb2.linearVelocity= new Vector2(0f, rb2.linearVelocity.y);
        }



    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Door"))
        {
            isTouchingTheExit = true;
            doorAnimator=collision.GetComponent<Animator>();
            doorTarget = collision.GetComponent<doorManager>().SceneTarget;

        }
        if (collision.tag == "CinematicTriger")
        {
            selection = collision.GetComponent<CinematicSelecter>();
            collision.GetComponent<BoxCollider2D>().enabled=false;
            //cinematicTrigger.enabled = false;
            MovieManager.RestartTimer();
            playCinematic = true;

        }

        if (collision.tag == "See")
        {
            objectTargeted = collision.GetComponent<InfoManager>();
            ObjectTexted = objectTargeted.Text;
            mueble = collision.transform;
            enableTarget = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {


        if (collision.CompareTag("Door"))
        {
            isTouchingTheExit = false;
            

        }
        if (collision.tag == "See")
        {

            enableTarget = false;
        }
    }
    public void targetObject()
    {

        GameManager.SharedInstance.objectText = ObjectTexted;
        Camera.CamSettings.orthographicSize = Mathf.SmoothDamp(Camera.CamSettings.orthographicSize, 8f, ref speed, 0.5f);
        interfaceManager.showUp();
        Camera.offsetY = 3f; ;
        
    }
    public void untargetObject()
    {
        Camera.offsetY = 6f;
        interfaceManager.showDown();
        
        Camera.CamSettings.orthographicSize = Mathf.SmoothDamp(Camera.CamSettings.orthographicSize, 9f, ref speed, 0.5f);
    }
    public void turnOffTrigger()
    {
        
    }
       


}

