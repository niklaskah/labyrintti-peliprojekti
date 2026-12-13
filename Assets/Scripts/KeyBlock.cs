using System.Collections;
using UnityEngine;

public class KeyBlock : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void Open() {
        StartCoroutine(OpenDoor());
    }
    public IEnumerator OpenDoor()
    {
        yield return new WaitForSeconds(0.3f);
        AudioManager.Instance.PlayDoorOpenSfx();
        Destroy(gameObject);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
