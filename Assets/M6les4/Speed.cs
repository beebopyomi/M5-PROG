using UnityEngine;

public class Speed : MonoBehaviour
{
    private float fixedDeltaTime;
    void awake()
    {
        fixedDeltaTime = Time.fixedDeltaTime;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void faster()
    {
        Time.timeScale += 0.5f;
        Time.fixedDeltaTime = fixedDeltaTime * Time.timeScale;
    }
    public void slower()
    {
        Time.timeScale -= 0.2f;
        Time.fixedDeltaTime = fixedDeltaTime * Time.timeScale;
    }
}
