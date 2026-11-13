using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager I { get; private set; }

    [Header("Mixer (có thể bỏ trống, xem ghi chú bên dưới)")]
    [SerializeField] AudioMixer mixer;
    [SerializeField] AudioMixerGroup sfxGroup;

    [Header("Pool")]
    [SerializeField] int poolSize = 16;

    [Header("Clips (kéo thả từ Assets/Project/Music)")]
    public AudioClip laserShoot;
    public AudioClip hitHurt;
    public AudioClip die;
    public AudioClip pickupCoin;
    public AudioClip blipSelect;

    AudioSource[] pool;
    int idx;
    readonly Dictionary<AudioClip, float> lastPlayed = new();

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);

        pool = new AudioSource[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            var go = new GameObject("SFX_" + i);
            go.transform.SetParent(transform);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            if (sfxGroup != null) s.outputAudioMixerGroup = sfxGroup;
            pool[i] = s;
        }
    }

    void Start()
    {
        SetVolume("MasterVol", PlayerPrefs.GetFloat("MasterVol", 0.8f));
        SetVolume("SFXVol",    PlayerPrefs.GetFloat("SFXVol", 0.8f));
    }

    // ---- Hàm gốc ----
    public void Play(AudioClip clip, float volume = 1f, float pitch = 1f,
                     float pitchVar = 0.1f, float minInterval = 0.05f)
    {
        if (clip == null) return;                       // thiếu clip thì bỏ qua, không lỗi
        float now = Time.unscaledTime;
        if (lastPlayed.TryGetValue(clip, out float t) && now - t < minInterval) return;
        lastPlayed[clip] = now;

        var s = pool[idx++ % poolSize];
        s.pitch = pitch + Random.Range(-pitchVar, pitchVar);
        s.PlayOneShot(clip, volume);
    }

    // ---- Hàm ngắn để gọi từ game ----
    public void PlayShoot()       => Play(laserShoot, 0.4f, 1f,   0.12f, 0.03f);
    public void PlayEnemyHit()    => Play(hitHurt,    0.4f, 1.2f, 0.10f, 0.06f);
    public void PlayPlayerHit()   => Play(hitHurt,    0.9f, 0.75f, 0.03f, 0.20f);
    public void PlayEnemyDie()    => Play(die,        0.5f, 1.1f, 0.15f, 0.04f);
    public void PlayPlayerDie()   => Play(die,        1.0f, 0.6f, 0f,    0f);
    public void PlayPickup()      => Play(pickupCoin, 0.35f, 1f,  0.15f, 0.03f);
    public void PlayLevelUp()     => Play(pickupCoin, 0.9f, 1.6f, 0f,    0.2f);
    public void PlayUIHover()     => Play(blipSelect, 0.3f, 1.3f, 0.03f, 0.05f);
    public void PlayUIClick()     => Play(blipSelect, 0.7f, 1f,   0.03f, 0.05f);
    public void PlayCardSelect()  => Play(blipSelect, 0.9f, 0.8f, 0f,    0.1f);

    // ---- Âm lượng ----
    public void SetVolume(string param, float v01)
    {
        v01 = Mathf.Clamp(v01, 0.0001f, 1f);
        if (mixer != null)
            mixer.SetFloat(param, Mathf.Log10(v01) * 20f);
        else if (param == "MasterVol")
            AudioListener.volume = v01;                 // phương án không cần mixer
    }
}