using System;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    public void Awake()
    {
        ParticipantsReference.obj_player = this.gameObject;
    }
    // Main Methods
    public void Start()
    {
        cam_obj = transform.Find("camera").gameObject; // Every character should have a child "camera"
        InitializePhysics(); 
    }
    public void Update()
    {
        Look();
        Physics();
    }

    // Stats
    public enum STAT { SPEED, FOCUS, STICKY };
    public int[] stats = new int[3];

    // Controls
    public Vector2 Controls_Horizontal()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector2 result = new Vector2(x, y).normalized;
        return result;
    }

    public float sensitivity = 1.5f;
    public Vector2 look_amt = new Vector2();
    public GameObject cam_obj;
    public Vector2 Controls_Look()
    {
        float x = Input.GetAxisRaw("Mouse X");
        float y = Input.GetAxisRaw("Mouse Y");
        Vector2 result = new Vector2(x, y);
        return result;
    }

    public bool Controls_Jump()
    {
        bool result = Input.GetKeyDown(KeyCode.Space);
        return result;
    }

    


    // Physics
    public Rigidbody rb;
    public enum PHYSMOD { SHARP, LOOSE, STUCK, AIR };
    public PHYSMOD physicsMode;
    public bool grounded = false; // Depends on if stuck/grounded
    public PHYSMOD last_ground_mode;

    public float walk_speed = 3;
    public float jump_height = 1;

    // used in rb.AddForce commands
    public float ratio_walk = 1;
    public float ratio_jump = 5;
    public float ratio_air = 0.5f;

    // Will unstuck a bad jump
    public float timer_enterAir = 0;
    

    public void InitializePhysics()
    {
        // Enable Physics
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        // Physics Settings
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        
        physicsMode = PHYSMOD.SHARP;
        Air_Enter();
    }

    public float GetWalkSpeed()
    {
        float result = walk_speed;
        // NOT DONE YET -- Late Stage Development
        return result; // Should mainly be interpreted as m/s
    }

    public void Physics()
    {

        switch (physicsMode)
        {
            case PHYSMOD.SHARP:
                Phys_Sharp();
                break;
            case PHYSMOD.LOOSE:
                Phys_Loose();
                break;
            case PHYSMOD.STUCK:
                Phys_Stuck();
                break;
            case PHYSMOD.AIR:
                Phys_Air();
                break;
        }

        timer_enterAir = Mathf.Clamp(timer_enterAir - Time.deltaTime, 0, Mathf.Infinity);
    }

    public void Phys_Sharp()
    {
        // Calculate Motion
        Vector2 horizontal = Controls_Horizontal();
        float vertical = rb.velocity.y;

        Vector3 motion = new Vector3(0, vertical, 0);
        motion += transform.TransformDirection(new Vector3(horizontal.x, 0, horizontal.y)) * walk_speed;
        

        bool do_jump = Controls_Jump() /*&& grounded*/;

        // Apply Motion
        rb.velocity = motion;
        if (do_jump) Jump_Body();
    }

    public void Phys_Loose()
    {
        // Calculate Motion
        Vector2 horizontal = Controls_Horizontal() * ratio_walk;
        Vector3 motion = new Vector3(horizontal.x, 0, horizontal.y) * walk_speed;
        bool do_jump = Controls_Jump() && grounded;

        // Apply Motion
        rb.AddRelativeForce(motion);
        if (do_jump) Jump_Body();


        // Corrections
        Vector3 correction_horizontal = rb.velocity;
        correction_horizontal.y = 0;
        correction_horizontal = Vector3.ClampMagnitude(correction_horizontal, walk_speed);
        correction_horizontal.y = rb.velocity.y;

        rb.velocity = correction_horizontal;
    }

    public void Phys_Stuck()
    {
        // Settings 
        rb.constraints = RigidbodyConstraints.FreezeAll;
        bool do_jump = Controls_Jump();


        if (do_jump)
        {
            // Revert Settings
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            Jump_Camera();
        }
    }

    public void Phys_Air()
    {
        // Calculate Motion
        bool stuck = Mathf.Abs(rb.velocity.y) < 0.001f && timer_enterAir == 0; // A spaghetti fix for Phys_Sharp ruining an AddForce 

        Vector2 horizontal = Controls_Horizontal() * ratio_walk;
        Vector3 motion = new Vector3(horizontal.x, 0, horizontal.y) * walk_speed * ratio_air;

 
        // Apply Motion
        rb.AddRelativeForce(motion);
        if (stuck) Air_Exit();


        // Corrections
        Vector3 correction_horizontal = rb.velocity;
        correction_horizontal.y = 0;
        correction_horizontal = Vector3.ClampMagnitude(correction_horizontal, walk_speed);
        correction_horizontal.y = rb.velocity.y;

        rb.velocity = correction_horizontal;
    }

    public void Jump_Body()
    {
        // Calculate Motion
        float amt = jump_height * ratio_jump;
        Vector3 motion = Vector3.up * amt;

        // Apply Motion
        rb.AddForce(motion, ForceMode.VelocityChange);
        Air_Enter();
    }

    public void Jump_Camera()
    {
        // Calculate Motion
        float amt = jump_height * ratio_jump;
        float motion_blend = .50f;

        Vector3 motion_1 = cam_obj.transform.forward * (amt * (1 - motion_blend));
        Vector3 motion_2 = Vector3.up * (amt * motion_blend);

        // Apply Motion
        rb.AddForce(motion_1 + motion_2, ForceMode.VelocityChange);
        Air_Enter();
    }

    public void Air_Enter()
    {
        if (physicsMode == PHYSMOD.AIR) return;

        timer_enterAir = .05f; // A spaghetti fix for Phys_Sharp ruining an AddForce 
        grounded = false;

        if(physicsMode != PHYSMOD.STUCK) last_ground_mode = physicsMode;
        physicsMode = PHYSMOD.AIR;
    }
    
    public void Air_Exit()
    {
        grounded = true;
        physicsMode = last_ground_mode;
    }


    // Looking 
    public void Look()
    {
        if (Time.timeScale == 0) return;
        // Calculate Motion
        Vector2 axis = Controls_Look();
        look_amt += new Vector2(axis.y, axis.x) * sensitivity;
        look_amt.x = Math.Clamp(look_amt.x, -90, 90);

        Vector3 cam_eulers = transform.eulerAngles;
        cam_eulers.x = -look_amt.x;


        // Apply Motion
        transform.eulerAngles = new Vector3(0, look_amt.y, 0);
        cam_obj.transform.eulerAngles = cam_eulers;
    }

    // Collision Events
    public void OnCollisionEnter(Collision data)
    {
        if(Game.master.g_state != Game.G_STATE.PLAYING) return;
        switch (data.transform.tag)
        {
            case "Ground":
                Air_Exit();
                break;
            case "Sticky":
                physicsMode = PHYSMOD.STUCK;
                break;
        }
    }

    public void OnTriggerEnter(Collider data)
    {
        if(Game.master.g_state != Game.G_STATE.PLAYING) return;
        switch (data.tag)
        {
            case "Marker":
                OnMarkerTouch(data.GetComponent<Marker>());
                break;
            case "Threat":
                Debug.Log("Player was captured -- GAME OVER");
                data.GetComponent<Threat>().enabled = false;


                Game.master.EndGame();
                enabled = false;
                break;
        }
    }
    
    public void OnMarkerTouch(Marker m)
    {
        if(Game.master.g_state != Game.G_STATE.PLAYING) return;

        // The game sees what marker the player is on
        Game.master.progresses[(int)Game.PARTICIPANT_ID.Player] = m.index;
        Game.master.LogMarkerEntry(false, m.index);

        Threat t_script = ParticipantsReference.obj_threat.GetComponent<Threat>();

        // threat is confused if player escapes the area they're in
        if(t_script.marker_occupying == m)
            ParticipantsReference.obj_threat.GetComponent<Threat>().StartConfusion();
        
        
    }
    public void OnCollisionExit(Collision data)
    {
        if(Game.master.g_state != Game.G_STATE.PLAYING) return;
        switch(data.transform.tag)
        {
            case "Ground":
                Air_Enter();
                break;
            case "Sticky":
                Air_Enter();
                break;
        }
    }


}
