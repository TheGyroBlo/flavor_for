using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class Flavor_UI : MonoBehaviour
{
    public UnityEngine.EventSystems.EventSystem event_system;
    public Canvas canvas_self;
    public Canvas[] canvases;


    public TMP_Text display_highScore;
    public TMP_Text display_endScore;
    public TMP_Text display_newHighScore;
    void Awake()
    {
        // Find the default event system
        GameObject event_system_new = GameObject.Find("EventSystem");
        if (Game.master.ui == null)
        {
            Game.master.ui = this;
            event_system = event_system_new.GetComponent<UnityEngine.EventSystems.EventSystem>();
            DontDestroyOnLoad(event_system.gameObject);
            DontDestroyOnLoad(this.gameObject);
        }
        else if (Game.master.ui != this)
        {
            if (event_system_new != null)
                Destroy(event_system_new.gameObject);

            Destroy(this.gameObject);
        }

        // If this object wasn't destroyed
        OnFirstLoad();
    }

    void OnFirstLoad()
    {
        // If this object wasn't destroyed
        ReferenceCanvases();

        // Enable the "Menus" screen
        OpenStart();
    }

    void ReferenceCanvases()
    {
        Canvas[] canvases_new = transform.GetComponentsInChildren<Canvas>();
        foreach (Canvas c in canvases_new)
        {
            if (c.gameObject == this.gameObject)
            {
                canvas_self = c;
                continue; // Do not disable the main canvas
            } 
            // Why does GetComponentsInChildren include the parent :sob:
            c.enabled = false;
        }

        canvases = canvases_new;
    }

    public Canvas GetCanvas(string title)
    {
        foreach (Canvas c in canvases)
        {
            if (c.gameObject.name.Equals(title))
            {
                return c;
            }
        }

        return null;
    }

    public void CloseAllScreens()
    {
        foreach (Canvas c in canvases)
        {
            if (c == canvas_self) continue;
            c.enabled = false;
        }
            
    }

    public void OpenScreen(string title)
    {
        CloseAllScreens();
        GetCanvas(title).enabled = true;
    }

    public void OpenStart()
    {
        OpenScreen("Start");
    }

    public void OpenPause()
    {
        OpenScreen("Pause");
    }

    public void OpenGameOver()
    {
        OpenScreen("GameOver");
    }

    public void OpenInGame()
    {
        OpenScreen("InGame");
    }
}
