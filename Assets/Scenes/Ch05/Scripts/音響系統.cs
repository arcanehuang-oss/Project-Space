using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSystem : MonoBehaviour
{
    /* 該腳本尚處於施工階段 */
    /* 第一階段已結束，成功實作不重疊播放相同音訊的 PlayOneInstance() 方法 */
    /* 第二階段目標：公開 _audioSource 的所有屬性，並隱藏 _audioSource 本身 */
    /* 第三階段目標：實作音訊淡入淡出功能，並將音訊播放與 UI 過渡效果結合 */

    public static AudioSystem Instance;

    [SerializeField] private AudioClip clip;
    private AudioSource _audioSource;

    // HashSet 不會重複儲存相同的元素，且查詢速度更快；適合用來追蹤正在播放的音訊片段。
    private readonly HashSet<AudioClip> _playingClips = new();

    public static AudioSource AudioSource
    {
        get => Instance != null ? Instance._audioSource : null;
    }

    void Awake()
    {
        if (Instance != null)
        {
            if (Instance != this) Destroy(gameObject);
            return;
        }

        if (clip == null) Debug.LogWarning("AudioSystem: No audio clip assigned in the inspector.", this);

        Instance = this;

        // 遊戲中幾乎所有場景都會用到音訊播放，因此不需要銷毀再重建浪費性能。
        DontDestroyOnLoad(gameObject);

        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.clip = clip;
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
        /* 利用 WaitForSecondsRealtime() 保證即使遊戲暫停或時間縮放被改變，也能準確計算音訊播放時間 */

        _audioSource.PlayOneShot(clip, volumeScale);

        yield return new WaitForSeconds(clip.length);

        _playingClips.Remove(clip);
    }
}