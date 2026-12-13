using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] private KeyBlock keyBlock;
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
                AudioManager.Instance.PlayPickUpSfx();
                keyBlock.Open();
                Destroy(gameObject);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
