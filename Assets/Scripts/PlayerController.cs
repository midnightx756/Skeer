using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueAmount = 1;
    [SerializeField] float boostSpeed = 30f;
    [SerializeField] float baseSpeed = 20f;
    [SerializeField] float accel = 0f;
     Rigidbody2D rb2d;
    SurfaceEffector2D surfaceEffector2D;
    bool canMove = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindFirstObjectByType<SurfaceEffector2D>();
    }

    // Update is called once per frame
    void Update()
    {
         if(canMove == true ){
            RotatePlayer();
            RespondToBoost();
          }
    }
    
    void RespondToBoost(){
        if(Input.GetKey(KeyCode.A)){
            accel = 0.4f;
        }
        else{
            accel=0f;
        }

        if(Input.GetKey(KeyCode.UpArrow)){
            surfaceEffector2D.speed = boostSpeed + accel*boostSpeed;
        }
        else{
            surfaceEffector2D.speed = baseSpeed + accel*baseSpeed;
        }

    }

    public void DisableControls(){
         canMove = false;
    }
    void RotatePlayer(){
        
        if(Input.GetKey(KeyCode.LeftArrow))
        {
           rb2d.AddTorque(torqueAmount);
        }

        else if(Input.GetKey(KeyCode.RightArrow))
        {
           rb2d.AddTorque(-torqueAmount);
        }        
    }
}
