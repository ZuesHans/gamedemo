using UnityEngine;

public class BackgroundMusic2D : MonoBehaviour
{
    public string resourcesClipName = "zztdd";
    public float volume = 0.55f;
    public bool loop = true;

    private static BackgroundMusic2D instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureMusicPlayer()
    {
        if (instance != null)
        {
            return;
        }

        GameObject musicObject = new GameObject("BackgroundMusic");
        musicObject.AddComponent<BackgroundMusic2D>();
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        AudioSource audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        AudioClip clip = Resources.Load<AudioClip>(resourcesClipName);
        if (clip == null)
        {
            Debug.LogWarning($"BackgroundMusic2D could not load Resources/{resourcesClipName}.", this);
            return;
        }

        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.loop = loop;
        audioSource.playOnAwake = false;

        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
}
