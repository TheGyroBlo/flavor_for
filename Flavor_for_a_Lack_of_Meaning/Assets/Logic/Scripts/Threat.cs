using JetBrains.Annotations;
using UnityEngine;

public class Threat : MonoBehaviour
{
    public enum T_STATE { CONFUSED, CENTER, COMMANDED, CHASE }
    public T_STATE t_state = T_STATE.CENTER;
    public enum T_DIRECTION { FORWARD, BACK }
    public T_DIRECTION t_direction = T_DIRECTION.FORWARD;
    public bool ignorePlayer = false;

    public float move_speed = 5;

    public float duration_confusion = 3f;
    public float timer_confusion = 0;

    public float threshold_pathingDistance = .03f;

    Rigidbody rb;

    public Marker marker_occupying = null;

    void Awake()
    {
        ParticipantsReference.obj_threat = this.gameObject;
    }

    // Entry Functions
    void Start()
    {
        StartPhysics();

        // Forces it to identify its closest marker first
        Game.master.FixConfusion();
    }

    void Update()
    {
        StateActions();
    }
    
    // Physics
    public void StartPhysics()
    {
        // Enable Physics
        rb = rb == null ? gameObject.AddComponent<Rigidbody>() : rb;

        // Physics Settings
        rb.isKinematic = true;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // Enable Trigger Events
        Collider c = GetComponent<Collider>();
        if (c == null) enabled = false;
        c.isTrigger = true;
    }

    // Navigation Functions
    public GameObject GetObjective()
    {
        GameObject result = null;
        // New Rule: The Threat must make contact
        // with a marker before it can think
        // Im tired... of this
        if (marker_occupying == null)
        {
            StartConfusion();
            return null;
        }
             
        switch(t_state)
        {
            case T_STATE.CENTER:
                return marker_occupying.gameObject;
            case T_STATE.COMMANDED:
                return marker_occupying.gameObject;
            case T_STATE.CHASE:
                return ParticipantsReference.obj_player;
        }
        return result;
    }

    public float GetMoveSpeed()
    {
        float result = move_speed;
        // NOT DONE YET -- Late Stage Development
        return result; // Should mainly be interpreted as m/s
    }

    public float ObjectiveDistance()
    {
        Vector3 end = GetObjective().transform.position;
        Vector3 start = transform.position;
        float distance = Vector3.Distance(start, end);

        return distance;
    }

    public void StartConfusion()
    {
        // Pauses this object. It will decide on a next course of 
        // action when its timer runs out
        //      timer will only work if state is set to T_STATE.CONFUSED
        t_state = T_STATE.CONFUSED;
        timer_confusion = duration_confusion;
    }
    public void MoveTowards(Vector3 target)
    {
        // Calculate Motion
        float delta = GetMoveSpeed() * Time.deltaTime;
        Vector3 motion = Vector3.MoveTowards(transform.position, target, delta);


        // Apply Motion
        transform.position = motion;
    }

    // STATE MACHINE
    public void StateActions()
    {
        if(Game.master != null && Game.master.g_state != Game.G_STATE.PLAYING) return;
        if (timer_confusion == 0 && GetObjective() == null) StartConfusion();

        switch (t_state)
        {
            case T_STATE.CENTER:
                S_Center();
                break;
            case T_STATE.COMMANDED:
                S_COMMANDED();
                break;
            case T_STATE.CHASE:
                S_CHASE();
                break;
            case T_STATE.CONFUSED:
                S_CONFUSED();
                break;
            default:
                StartConfusion();
                break;
        }
    }

    public void S_Center()
    {
        // Calculate Motion
        Vector3 target = GetObjective().transform.position;
        bool exit = ObjectiveDistance() < threshold_pathingDistance;

        // Apply Motion
        MoveTowards(target);

        // Exit Condition:
        //      When the threat reaches the center of its current marker
        if(exit)
            t_state = T_STATE.COMMANDED;
    }

    public void S_COMMANDED()
    {
        // Calculate Motion
        Marker m_script = GetObjective().GetComponent<Marker>();

        Marker.THREAT_COMMAND tc = m_script.command;
        // Flip control to catch the player off guard
        if (t_direction == T_DIRECTION.BACK) 
            tc = m_script.Command_Undo();
        
        Vector3 direction = Vector3.zero;
        switch (tc)
        {
            case Marker.THREAT_COMMAND.FORWARD:
                direction = Vector3.forward;
                break;
            case Marker.THREAT_COMMAND.BACK:
                direction = Vector3.back;
                break;
            case Marker.THREAT_COMMAND.RIGHT:
                direction = Vector3.right;
                break;
            case Marker.THREAT_COMMAND.LEFT:
                direction = Vector3.left;
                break;
            case Marker.THREAT_COMMAND.UP:
                direction = Vector3.up;
                break;
            case Marker.THREAT_COMMAND.DOWN:
                direction = Vector3.down;
                break;
        }
        Vector3 target = transform.position + direction;

        // Apply Motion
        MoveTowards(target);

        // Exit Condition: 
        //      When the threat enters another marker trigger
    }

    public void S_CHASE()
    {
        // Calculate Motion
        Vector3 target = GetObjective().transform.position;


        // Apply Motion
        MoveTowards(target);

        // Exit Condition:
        //      When the player moves out of the same volume as the threat
    }

    public void S_CONFUSED()
    {
        // Calculation
        timer_confusion -= Time.deltaTime;
        bool exit = false;
        if (timer_confusion <= 0)
        {
            timer_confusion = 0;
            exit = true;
        }


        // Exit Condition:
        //      When the confusion timer turns to zero
        if (exit)
        {
            Game.master.FixConfusion();
        }
    }


    // Collision Events
    void OnTriggerEnter(Collider data)
    {
        if(Game.master != null && Game.master.g_state != Game.G_STATE.PLAYING) return;
        switch (data.tag)
        {
            case "Marker":
                OnMarkerTouch(data.GetComponent<Marker>());
                break;
        }
    }

    void OnTriggerExit(Collider data)
    {
         if(Game.master != null && Game.master.g_state != Game.G_STATE.PLAYING) return;
        switch (data.tag)
        {
            case "Marker":
                OnMarkerLeave(data.GetComponent<Marker>());
                break;
        }
    }

    void OnMarkerTouch(Marker m)
    {
        marker_occupying = m;
        Game.master.progresses[(int)Game.PARTICIPANT_ID.Threat] = m.index;

        bool player_found = Game.master.CheckForPlayer();
        // Check if player occupies this zone first
        if (player_found && !ignorePlayer)
        {
            Debug.Log("Started chasing player");
            t_state = T_STATE.CHASE;
        }
        // If not, move to the center of this objective
        else
        {
            if(Game.master != null && !ignorePlayer) 
                t_direction = Game.master.CheckBestDirection();
            t_state = T_STATE.CENTER;
        }

    }
    
    void OnMarkerLeave(Marker m)
    {
        // Prevents Leave events from firing at the wrong time
        if(marker_occupying == m)
        {
            marker_occupying = null;
            StartConfusion();
        }
            
    }
    
}
