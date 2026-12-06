using UnityEngine;

public class Goal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent<PlayerMovement>(out PlayerMovement player))
            {
                Debug.Log("Viktorii");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
