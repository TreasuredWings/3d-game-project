using System.Linq;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager inst;

    [Header("Music Settings")]
    public bool Loop = false;

    [Header("Music List")]
    public AudioClip[] TrackList;

    private AudioSource _audioSrc;
    private int _currentTrack = 0;

    public void PlayTrack(int i)
    {
        if (i >= TrackList.Count()) i = 0;
        _audioSrc.Stop();
        _audioSrc.clip = TrackList[i];
        _audioSrc.Play();
    }

    void Awake()
    {
        if (inst && inst != this)
        {
            Destroy(gameObject);
            return;
        }

        inst = this;
        DontDestroyOnLoad(gameObject);

        _audioSrc = GetComponent<AudioSource>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _audioSrc.clip = TrackList[_currentTrack];
        _audioSrc.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (!_audioSrc.isPlaying)
        {
            if (!Loop) _currentTrack++;
            if (_currentTrack >= TrackList.Count())
            {
                _currentTrack = 0;
            }
            _audioSrc.clip = TrackList[_currentTrack];
            _audioSrc.Play();
        }
    }
}
