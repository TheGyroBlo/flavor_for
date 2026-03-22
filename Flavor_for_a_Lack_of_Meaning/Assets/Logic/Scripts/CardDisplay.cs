using UnityEngine;

public class CardDisplay : MonoBehaviour
{
    public Canvas holder;

    public void Start()
    {
        // References
        holder = transform.GetChild(0).GetComponent<Canvas>();

        for(int i = 0; i < 10; i++)
        {
            float r = Random.Range(0f,1f);
            float g = Random.Range(0f,1f);
            float b = Random.Range(0f,1f);
            SetCardColor(i, new Color(r, g, b, 1f));
        }
    }

    public void Update()
    {
        float speed = 360 * Time.deltaTime;
        Vector3 original = holder.transform.localEulerAngles;
        float y = holder.transform.localEulerAngles.y + speed;
        original.y = y;
        SetRotation(original);
    }

    public void Show()
    { holder.enabled = true; }

    public void Hide() { holder.enabled = false; }

    public GameObject GetCardSlot(int index)
    {
        return holder.transform.GetChild(index).gameObject;
    }
    public GameObject GetCardBody(int index)
    {
        return GetCardSlot(index).transform.GetChild(0).gameObject;
    }
    public void SetCardColor(int index, Color c)
    {
        Renderer r = GetCardBody(index).GetComponent<Renderer>();
        r.material.color = c;
    }

    public void SetRotation(Vector3 eulers)
    {
        holder.transform.localEulerAngles = eulers;
    }
}
