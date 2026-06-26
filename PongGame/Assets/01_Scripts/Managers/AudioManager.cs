using UnityEngine;
using UnityEngine.Serialization;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Music Clips")] 
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public AudioClip winnerMusic;

    [Header("Volume Settings")] 
    public float normalVolume = 1.0f;
    public float pausedVolume = 0.2f;

    [Header("Sound Effects")] 
    public AudioClip leftPaddleHit;
    public AudioClip rightPaddleHit;
    public AudioClip ballBounce;
    public AudioClip ballOutOfBounds;
    
    private AudioSource audioSource;
    private AudioSource sfxSource;
    

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        Sources();
    }


    void Sources()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.volume = normalVolume;
        audioSource.playOnAwake = false;
        
                
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.volume = normalVolume;
        sfxSource.playOnAwake = false;
    }

    
    void Start()
    {
        PlayMenuMusic();
    }
    
    
    public void PlayMenuMusic()
    {
        if (menuMusic == null) return;

        
        if (audioSource.clip == menuMusic && audioSource.isPlaying) return;

        audioSource.clip   = menuMusic;
        audioSource.volume = normalVolume;
        audioSource.Play();
    }

    
    public void PlayGameMusic()
    {
        if (gameMusic == null) return;

        if (audioSource.clip == gameMusic && audioSource.isPlaying) return;

        audioSource.clip   = gameMusic;
        audioSource.volume = normalVolume;
        audioSource.Play();
    }


    public void PlayWinnerMusic()
    {
        if (winnerMusic == null) return;
        
        audioSource.clip = winnerMusic;
        audioSource.volume = normalVolume;
        audioSource.Play();
    }


    public void PlayLeftPaddleHit()
    {
        if (leftPaddleHit == null) return;
        
        sfxSource.PlayOneShot(leftPaddleHit);
    }


    public void PlayRightPaddleHit()
    {
        if (rightPaddleHit == null) return;
        
        sfxSource.PlayOneShot(rightPaddleHit);
    }


    public void PlayBallBounce()
    {
        if (ballBounce == null) return;
        
        sfxSource.PlayOneShot(ballBounce);
    }


    public void PlayBallOutOfBounds()
    {
        if (ballOutOfBounds == null) return;
        
        sfxSource.PlayOneShot(ballOutOfBounds);
    }


    public void PauseGameMusic()
    {
        audioSource.volume = pausedVolume;
    }


    public void ResumeGameMusic()
    {
        audioSource.volume = normalVolume;
    }


    public void StopGameMusic()
    {
        audioSource.Stop();
        sfxSource.Stop();
    }
}