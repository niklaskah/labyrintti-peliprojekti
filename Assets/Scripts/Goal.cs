using UnityEngine;

public class Goal : MonoBehaviour
{
    public GameUI gameUI;
    public PlayerMovement playerMovement;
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
                gameUI.ShowGameOverWindow(true);
                playerMovement.playerInput.DeactivateInput();
                AudioManager.Instance.PlayGameOverMusic();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
