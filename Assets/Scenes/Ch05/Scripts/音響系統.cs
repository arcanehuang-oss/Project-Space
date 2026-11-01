using System.Collections.Generic;
using UnityEngine;

public class SoundSystem : MonoBehaviour
{
    /* 該腳本尚處於施工階段 */

    public static SoundSystem Instance;

    [SerializeField, Tooltip("音效播放列表，用於管理所有經常播放的音效片段。（註：可序列化字典只適用於 6.6 及以上版本）")]
    private Dictionary<AudioClip, AudioSource> playlist;

    private AudioClip _mutexAudio;

    void Awake()
    {
        Instance = this;

        playlist = new();

        _mutexAudio = null;
    }

    public void AddPlayList(AudioClip audioClip)
    {
        if (!playlist.ContainsKey(audioClip))
        {
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = audioClip;
            audioSource.playOnAwake = false;

            playlist.Add(audioClip, audioSource);
        }
    }

    public void RemovePlayList(AudioClip audioClip)
    {
        if (playlist.ContainsKey(audioClip))
        {
            playlist.Remove(audioClip);
        }
        else
        {
            Debug.LogWarning("AudioClip not found in playlist.", this);
        }
    }

    public void PlayOneInstance(AudioClip audioClip, float volume = 1f, bool isMutex = false)
    {
        if (playlist.ContainsKey(audioClip))
        {
            if (isMutex)
            {
                if (_mutexAudio != null) playlist[_mutexAudio].Pause();
                _mutexAudio = audioClip;
            }

            playlist[audioClip].volume = volume;
            if (!playlist[audioClip].isPlaying) playlist[_mutexAudio].Play();
        }
        else
        {
            Debug.LogWarning("AudioClip not found in playlist.", this);
        }
    }

    public void Pause(AudioClip audioClip)
    {
        if (playlist.ContainsKey(audioClip))
        {
            playlist[audioClip].Pause();
        }
        else
        {
            Debug.LogWarning("AudioClip not found in playlist.", this);
        }
    }

    public void Mute(AudioClip audioClip)
    {
        if (playlist.ContainsKey(audioClip))
        {
            playlist[audioClip].volume = 0f;
        }
        else
        {
            Debug.LogWarning("AudioClip not found in playlist.", this);
        }
    }
}
