using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MarkerReference : MonoBehaviour
{
    public static MarkerReference self;
    public static Marker[] marker_array;
    public int marker_array_length = 0;
    public Marker[] display_marker_array;
    void Awake()
    {
        self = self == null ? this : self;
        if(self != this)
        {
            Destroy(self);
            self = this;
        }

    }
    
    void Start()
    {
        MakeMarkerArray(); // Keep in mind this only happens OnLoad
        display_marker_array = marker_array;
    }
    void MakeMarkerArray()
    {
        // So the Game can access their locations for teleporting people
        GameObject[] markers = GameObject.FindGameObjectsWithTag("Marker");
        // Debug.Log("I see " + markers.Length + " markers");
        marker_array = new Marker[markers.Length];
        int next_index = 0;
        int TRIES = 100;
        while (TRIES > 0)
        {
            foreach (GameObject g in markers)
            {
                Marker match = g.GetComponent<Marker>();
                if (match.index == next_index)
                {
                    marker_array[next_index] = match;
                    next_index++;
                }
            }

            // Debug.Log("Tries--");
            TRIES--;
        }

        // Cancel the search
        // Debug.Log("Search Terminated");
        marker_array = next_index > 0 ? marker_array : new Marker[0];
        marker_array_length = marker_array.Length;
        return;
    }

    public Marker GetMarker(int position)
    {
        return marker_array[position % marker_array.Length];
    }
}
