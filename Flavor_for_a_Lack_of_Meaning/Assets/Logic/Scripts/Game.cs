using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Game : MonoBehaviour
{
    public static Game master = null;
    public static SceneRoot root_activeScene;
    public Flavor_UI ui;

    public enum G_STATE {UNKNOWN, MENUS, PLAYING }
    public G_STATE g_state = G_STATE.UNKNOWN;

    public RouletteWheel wheel = new RouletteWheel();
    public GameObject debug_wheel = null;

    public enum CARD { RED, YELLOW, GREEN, ERROR };
    public CARD[] card_array;
    int array_position = 0;
    // static CARD error_card = CARD.ERROR;
    public CARD current_card;



    public enum PARTICIPANT_ID { Player, Threat }

    public int[] locations = { 0, 0 };
    public int[] progresses = { 0, 0 };


    public int combo_progress = 0;
    public int cycles = 0;

    public int score = 0;
    public static int highscore_today = 0;

    // UNITY METHODS
    void Awake()
    {
        if (master == null)
        {
            master = this;
            DontDestroyOnLoad(this.gameObject);
        }

        else if (master != this)
        {
            enabled = false;
        }
    }
    void Start()
    {
        StateInitialize();
    }


    void Update()
    {
        StateActions();
        Controls();
    }


    // Controls
    public void Controls()
    {
        if (Input.GetKeyDown(KeyCode.P) && g_state != G_STATE.MENUS)
            PauseGame();
    }


    // STATE MACHINE

    public void StateInitialize()
    {
        switch(g_state)
        {
            case G_STATE.UNKNOWN:
                Debug.Log("Game.cs Initialize in UNKNOWN");
                g_state = G_STATE.MENUS;
                break;
            case G_STATE.MENUS:
                Debug.Log("Game.cs Initialize In Menus");
                g_state = G_STATE.MENUS;
                break;
            case G_STATE.PLAYING:
                Debug.Log("Game.cs Initialize in Playing");
                debug_wheel = GameObject.CreatePrimitive(PrimitiveType.Cube);
                DontDestroyOnLoad(debug_wheel);
                debug_wheel.transform.position = transform.position;
                current_card = CARD.ERROR;
                MakeCardArray(10); 
                break;
                
        }
    }
    void StateActions()
    {
        switch(g_state)
        {
            case G_STATE.UNKNOWN:
                break;
            case G_STATE.MENUS:
                break;
            case G_STATE.PLAYING:
                wheel.Update();
                UpdateCardArray();
                debug_wheel.transform.eulerAngles = Vector3.up * wheel.state;
                if (Input.GetKeyDown(KeyCode.E))
                    SelectCard();
                break;
        }
    }

    // NAVIGATION FUNCTIONS / GAME LOGIC
    public void FixConfusion()
    {   
        Threat t_script = ParticipantsReference.obj_threat.GetComponent<Threat>();
        Marker area_closest = MarkerReference.marker_array[0];
        Marker area_check;
        Vector3 start = ParticipantsReference.obj_threat.transform.position;
        Vector3 end = area_closest.transform.position;
        float distance_closest = Vector3.Distance(start, end);
        if (area_closest != null) // failed the initial check
        {
            for (int i = 0; i < MarkerReference.marker_array.Length; i++)
            {
                area_check = MarkerReference.marker_array[i];
                end = area_check.transform.position;
                float distance_check = Vector3.Distance(start, end);

                if (distance_check < distance_closest)
                {
                    area_closest = area_check;
                    distance_closest = distance_check;
                }
            }
            // Only solution - Make the threat move to the closest marker
            t_script.marker_occupying = area_closest;
            progresses[(int)PARTICIPANT_ID.Threat] = t_script.marker_occupying.index;
            locations[(int)PARTICIPANT_ID.Threat] = t_script.marker_occupying.index;

            t_script.t_state = Threat.T_STATE.CENTER;
        }
        else
        {
            // The initial check has failed
            Debug.Log("ERROR ERROR - The Threat has not been unconfused");
            t_script.enabled = false;
        }
    }


    // CARD ROULETTE WHEEL
    void SelectCard()
    {
        switch (current_card)
        {
            case CARD.RED:
                // NOT DONE YET
                break;
            case CARD.GREEN:
                // NOT DONE YET
                break;
            case CARD.YELLOW:
                // NOT DONE YET
                break;
            default:
                // Should be CARD.ERROR only, but just in case
                break;
        }

        Debug.Log("Debug [Game.cs]: Selected a " + current_card.ToString() + " card...");
    }

    public bool CheckForPlayer()
    {
        PARTICIPANT_ID player = PARTICIPANT_ID.Player;
        PARTICIPANT_ID threat = PARTICIPANT_ID.Threat;
        int loc_player = locations[(int)player];
        int loc_threat = locations[(int)threat];

        return loc_player == loc_threat;
    }

    public Threat.T_DIRECTION CheckBestDirection()
    {
        // changed this method, assuming that participants
        // are only allowed to travel to the next room in order
        // (going backwards OR forwards)
        int direction = progresses[0] - progresses[1];

        return direction > 0 ? 
            Threat.T_DIRECTION.FORWARD : Threat.T_DIRECTION.BACK;
    }

    void MakeCardArray(int amount)
    {
        if (amount > 359)
            amount = 359; // You're limited to 359 cards (just in case Math.FloorInt0 doesn't work well enough)

        card_array = new CARD[amount];
        for (int i = 0; i < card_array.Length; i++)
        {
            card_array[i] = (CARD)UnityEngine.Random.Range(0, 3);
        }
    }

    void UpdateCardArray()
    {
        array_position = Mathf.FloorToInt((wheel.state / 360f) * (card_array.Length - 1));
        current_card = card_array[array_position];
    }

    public CARD CardArray_GetLeft(int steps)
    {
        int index = array_position;
        for (int i = steps; i > 0; i--)
        {
            index--;
            if (index < 0)
                index = card_array.Length - 1;
        }

        return card_array[index];
    }

    public CARD CardArray_GetRight(int steps)
    {
        int index = array_position;
        for (int i = steps; i > 0; i--)
        {
            index++;
            if (index >= card_array.Length)
                index = 0;
        }

        return card_array[index];
    }

    // Scoring System
    public void AddScore(int amount)
    {
        score += amount;
    }

    public void StartGame()
    {
        g_state = G_STATE.PLAYING;
        StateInitialize();
    }

    public void UnpauseGame()
    {
        Time.timeScale = 1;
        g_state = G_STATE.PLAYING;
        ui.OpenInGame();
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
        g_state = G_STATE.MENUS;
        ui.OpenPause();
    }


    public void RestartGame()
    {
        GameObject g = new GameObject("cmd_toDebug");
        LevelNavigator ln = g.AddComponent<LevelNavigator>();
        ln.LevelName = "OpenGame";
        Destroy(master.ui.gameObject);
        Destroy(master.ui.event_system.gameObject);
        Destroy(master.debug_wheel);
        Destroy(this.gameObject);
    }


    public void EndGame()
    {
        // NOT DONE YET
        // More UI Requred first
        Debug.Log("Game Over...");
        Debug.Log("You scored " + score + " points");

        ui.display_endScore.text = score.ToString();
        ui.display_highScore.text = highscore_today.ToString();
        ui.display_newHighScore.enabled = score >= highscore_today;
        ui.OpenGameOver();
        
        if (score >= highscore_today)
        {
            Debug.Log("You got a new highscore today. Now saving...");
            highscore_today = score;
        }
        

        
    }

    public void TeleportToMarker(bool isThreat, int marker)
    {
        GameObject victim;
        if(isThreat)
            victim = ParticipantsReference.obj_threat;
        else
            victim = ParticipantsReference.obj_player;


        Marker m = MarkerReference.marker_array[marker];
        victim.transform.position = m.transform.position;
    }

    public void LogMarkerEntry(bool isThreat, int marker)
    {

        // Calculating Marker Traversal
        PARTICIPANT_ID p = isThreat ?
            PARTICIPANT_ID.Threat : Game.PARTICIPANT_ID.Player;

        int marker_old = locations[(int) p];
        int marker_new = marker;

        Marker[] arr_ref = MarkerReference.marker_array;
        bool edge_l = marker_old == 0 || marker_new == 0;
        bool edge_r = marker_new == arr_ref.Length - 1 || marker_old == arr_ref.Length - 1;
        int direction;
        int marker_fixed;

        if(edge_l && edge_r)
        {
            Debug.Log("Edge detected");
            direction = marker_old == 0 ? 
                -1 : 1;
            marker_fixed = marker_new;
        }
        else if (marker_new == marker_old)
            return;
        else
        {  
            direction = marker_new - marker_old;
            direction = (int) Mathf.Sign(direction);

            marker_fixed = marker_old + direction;

            // If participant does not hit the next room (IN ORDER)
            // They will be teleported to the room we expected them in
            if(marker_new != marker_fixed)
            {
                Debug.Log($"Room skip from {marker_old} to {marker_new} detected. Now fixing...");
                TeleportToMarker(isThreat, marker_fixed);
            }

        }

        // Room skip detection allows us to track the
        // progress of each participant
        Debug.Log(p.ToString() + $" made a move from {marker_old} to {marker_fixed} and it was detected as {direction}");
        progresses[(int)p] += direction;
        locations[(int) p] = marker_fixed;



        // Calculating Score for move
        if(isThreat) return;

        if(Mathf.Sign(direction) != Mathf.Sign(combo_progress))
        {
            combo_progress = direction;
            cycles = 0;
        }
        else
        {
            combo_progress += direction;   
        }

        score += Mathf.Abs(direction) * Mathf.Abs(combo_progress) * Mathf.Max(1, cycles);

        bool fullCycle = Mathf.Abs(combo_progress) >= arr_ref.Length;
        if(fullCycle)
        {
            combo_progress = direction;
            cycles++;
        }
    }
}

public class RouletteWheel
{
    public const int MAX_STATE = 360;
    public float state = 0;
    public float velocity = 0;
    public float friction = 1;


    public void Update()
    {
        // Controls
        float influence_wheel = 0;
        if (Input.GetAxis("Mouse ScrollWheel") != 0)
        {
            influence_wheel = Input.GetAxis("Mouse ScrollWheel");
        }
        else
        {
            influence_wheel = Input.GetMouseButton(0) ? -1 : 0;
            influence_wheel += Input.GetMouseButton(1) ? 1 : 0;
        }


        // Wheel Physics
        velocity += influence_wheel * 1000 * Time.deltaTime;

        friction = Mathf.Abs(velocity) / 10;
        state += velocity * Time.deltaTime;

        if (Mathf.Abs(velocity) < .33f)
        {
            velocity = 0;
        }
        else
        {
            velocity += Mathf.Sign(velocity) * -1 * friction * Time.deltaTime;
        }


        // Wheel is Cyclic

        if (state > 360)
            state = 0;
        if (state < 0)
            state = 360;
    }
}
