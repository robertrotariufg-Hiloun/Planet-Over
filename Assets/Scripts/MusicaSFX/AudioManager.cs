using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    private AudioSource musicSource;
    private AudioSource ambientSource;
    private AudioSource alarmSource;

    [SerializeField]
    private GameObject SFXPrefab;

    private float musicVolume = 1f;
    private float sfxVolume = 1f;
    private float trackVolume = 1f;   // volumen propio de la pista actual

    private AudioSource uiSource;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;                   // el duplicado no añade nada
        }

        musicSource = gameObject.AddComponent<AudioSource>();
        ambientSource = gameObject.AddComponent<AudioSource>();

        alarmSource = gameObject.AddComponent<AudioSource>();
        alarmSource.spatialBlend = 0f;

        uiSource = gameObject.AddComponent<AudioSource>();
        uiSource.spatialBlend = 0f;
    }

    public void PlayMusic(AudioClip _music, bool _loop = true, float _volume = 1f)
    {
        if (musicSource.clip == _music && musicSource.isPlaying) return;   // misma pista: no reiniciar

        trackVolume = _volume;
        musicSource.clip = _music;
        musicSource.loop = _loop;
        musicSource.volume = trackVolume * musicVolume;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void SetMusicVolume(float _volume)
    {
        musicVolume = _volume;
        musicSource.volume = trackVolume * musicVolume;
    }

    public void PlayAmbientSound(AudioClip _ambient)
    {
        ambientSource.clip = _ambient;
        ambientSource.volume = sfxVolume;
        ambientSource.Play();
    }

    public void StopAmbientSound()
    {
        ambientSource.Stop();
    }

    public void PlaySFX(AudioClip _sfx, Vector3 _position, float _volume = 1f, float _pitch = 1f, bool _loop = false)
    {
        GameObject SFXClone = Instantiate(SFXPrefab, _position, Quaternion.identity);
        AudioSource src = SFXClone.GetComponent<AudioSource>();
        src.clip = _sfx;
        src.loop = _loop;
        src.volume = _volume * sfxVolume;
        src.pitch = _pitch;
        src.Play();
        Destroy(SFXClone, _sfx.length);
    }

    public GameObject PlayAndReturnSFX(AudioClip _sfx, Vector3 _position, float _volume = 1f, float _pitch = 1f, bool _loop = false)
    {
        GameObject SFXClone = Instantiate(SFXPrefab, _position, Quaternion.identity);
        AudioSource src = SFXClone.GetComponent<AudioSource>();
        src.clip = _sfx;
        src.loop = _loop;
        src.volume = _volume * sfxVolume;
        src.pitch = _pitch;
        src.Play();
        if (!_loop)
        {
            Destroy(SFXClone, _sfx.length);
        }
        return SFXClone;
    }

    public void PlayUISFX(AudioClip clip)
    {
        uiSource.PlayOneShot(clip, sfxVolume);
    }

    public void SetSFXVolume(float _volume)
    {
        sfxVolume = _volume;
        ambientSource.volume = _volume;
    }
}