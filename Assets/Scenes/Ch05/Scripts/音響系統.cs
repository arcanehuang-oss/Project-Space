using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioSystem : MonoBehaviour
{
    /* 該腳本尚處於施工階段 */
    /* 第一階段已結束，成功實作不重疊播放相同音訊的 PlayOneInstance() 方法 */

    public static AudioSystem Instance;

    private AudioSource _audioSource;
    private readonly HashSet<AudioClip> _playingClips = new();

    public static AudioSource AudioSource
    {
        get => Instance != null ? Instance._audioSource : null;
    }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // 遊戲中幾乎所有場景都會用到音訊播放，因此不需要銷毀再重建浪費性能。
        DontDestroyOnLoad(gameObject);

        _audioSource = GetComponent<AudioSource>();
    }

    public static void Play(ulong delay = 0)
    {
        /* 外部腳本呼叫 Play() 方法時不必再寫成 AudioSystem.Instance?._audioSource.Play(delay); */

        if (Instance != null) Instance._audioSource.Play(delay);
    }

    public static void PlayOneShot(AudioClip clip, float volumeScale = 1f)
    {
        /* 外部腳本呼叫 PlayOneShot() 方法時不必再寫成 AudioSystem.Instance?._audioSource.PlayOneShot(clip, volumeScale); */

        if (Instance != null) Instance._audioSource.PlayOneShot(clip, volumeScale);
    }

    public static void PlayOneInstance(AudioClip clip, float volumeScale = 1f)
    {
        /* 外部腳本呼叫 PlayOneInstance() 方法時不必再寫成 AudioSystem.Instance?.PlayOneInstance_(clip, volumeScale); */

        if (Instance != null) Instance.PlayOneInstance_(clip, volumeScale);
    }

    void PlayOneInstance_(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null) return;

        if (_playingClips.Contains(clip)) return;
        else _playingClips.Add(clip);

        StartCoroutine(TrackPlayback(clip, volumeScale));
    }

    IEnumerator TrackPlayback(AudioClip clip, float volumeScale)
    {
        _audioSource.PlayOneShot(clip, volumeScale);

        yield return new WaitForSecondsRealtime(clip.length);

        _playingClips.Remove(clip);
    }
}