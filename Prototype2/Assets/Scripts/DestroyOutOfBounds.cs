using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private float topBound = 30;
    // Update is called once per frame
    void Update() {
    
        if (transform.position.z > topBound) {
            {
                Destroy(gameObject);
            }
        }

    }
    }

