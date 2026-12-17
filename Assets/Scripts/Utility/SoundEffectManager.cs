using UnityEngine;
using UnityEngine.Audio;

public class SoundEffectManager : MonoBehaviour
{
    public static SoundEffectManager inst;

    public AudioSource SoundEffectObject;

    public void PlaySoundClip(AudioClip clip, Transform location, float volume)
    {
        AudioSource src = Instantiate(SoundEffectObject, location.position, Quaternion.identity);
        src.clip = clip;
        src.volume = volume;
        src.Play();
        float length = clip.length;
        Destroy(src.gameObject, length);
    }

    void Awake()
    {
        inst = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
