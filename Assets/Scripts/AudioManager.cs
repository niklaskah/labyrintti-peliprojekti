using UnityEngine;

public class AudioManager : MonoBehaviour
{

    public static AudioManager Instance;
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip gameplayMusic;
    public AudioClip gameOverMusic;
    public AudioClip doorOpenSfx;
    public AudioClip pickUpSfx;


    public void PlayGameplayMusic()
    {
        musicSource.Stop();
        musicSource.clip = gameplayMusic;
        musicSource.Play();
        musicSource.loop = true;
    }
    public void PlayGameOverMusic()
    {
        musicSource.Stop();
        musicSource.clip = gameOverMusic;
        musicSource.Play();
        musicSource.loop = false;
    }
    public void PlayDoorOpenSfx()
    {
        sfxSource.PlayOneShot(doorOpenSfx);
    }
    public void PlayPickUpSfx()
    {
        sfxSource.PlayOneShot(pickUpSfx);
    }

    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.LogWarning("Not the first instance of this gameobject, destroying");
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioManager.Instance.PlayGameplayMusic();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
