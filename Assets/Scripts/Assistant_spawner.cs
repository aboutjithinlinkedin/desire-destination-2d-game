using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

public class Assistant_spawner : MonoBehaviour
{
    public bool touch = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    { 
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
          Destroy(gameObject);
        }
    }

}
