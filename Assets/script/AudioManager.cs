using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const string MuteKey = "GLOBAL_MUTE";

    public bool IsMuted { get; private set; }

    private void Awake()
    {
        // Singleton + DontDestroyOnLoad
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Kaydedilmiş mute durumunu yükle
        IsMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
        ApplyMute(IsMuted);
    }

    public void SetMute(bool mute)
    {
        IsMuted = mute;
        PlayerPrefs.SetInt(MuteKey, mute ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMute(mute);
    }

    private void ApplyMute(bool mute)
    {
        // En basit ve global çözüm:
        // Tüm audio’yu durdurur (AudioSource'lar çalmayı durdurur).
        AudioListener.pause = mute;

        // İstersen sessize alma için bu da eklenebilir:
        // AudioListener.volume = mute ? 0f : 1f;
    }
}