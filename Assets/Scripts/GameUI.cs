using UnityEngine;

public class GameUI : MonoBehaviour
{
    public GameObject victoryWindow;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void ShowGameOverWindow(bool show)
    {
        victoryWindow.SetActive(show);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
