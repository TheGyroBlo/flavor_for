using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelNavigator : MonoBehaviour
{
    public string LevelName;
    public void Start()
    {
        // So Game.cs has time to populate the object's name before executing
        Invoke("Execute", 0.2f);
    }
    
    public void Execute()
    {
        Debug.Log("Opening level: " + LevelName);
        SceneManager.LoadScene(LevelName);
        Destroy(this.gameObject);
    }
}
