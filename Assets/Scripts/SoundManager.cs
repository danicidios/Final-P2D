
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    private AudioSource audioSource;
    private AudioLibrary audioLibrary;

    [SerializeField] private Slider sfxSlider;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            audioSource = GetComponent<AudioSource>();
            audioLibrary = GetComponent<AudioLibrary>();

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void Play(string soundName)
    {
        if (Instance == null)
            return;

        AudioClip audioClip =
            Instance.audioLibrary.GetRandomClip(soundName);

        if (audioClip != null)
        {
            Instance.audioSource.PlayOneShot(audioClip);
        }
    }

    void Start()
    {
        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.AddListener(OnValueChanged);
        }
    }

    public static void SetVolume(float volume)
    {
        if (Instance != null)
        {
            Instance.audioSource.volume = volume;
        }
    }

    public void OnValueChanged(float volume)
    {
        SetVolume(volume);
    }
}
