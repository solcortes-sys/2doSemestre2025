using UnityEngine;

public class player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.DrawLine(new Vector3(0, 0, 0), new Vector3(1, 1, 1), Color.red, 100f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
