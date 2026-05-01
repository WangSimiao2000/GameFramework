using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AudioMgr : BaseManager<AudioMgr>
{
    private AudioSource bgmSource;
    private float bgmVolume = 0.5f;
    private List<AudioSource> sfxList = new List<AudioSource>();
    private float sfxVolume = 0.5f;
    private bool sfxIsPlaying = true;

    private AudioMgr()
    {
        MonoMgr.Instance.AddFixedUpdateListener(CleanupFinishedSfx);
    }

    private void CleanupFinishedSfx()
    {
        if (!sfxIsPlaying) return;
        for (int i = sfxList.Count - 1; i >= 0; --i)
        {
            if (!sfxList[i].isPlaying)
            {
                sfxList[i].clip = null;
                PoolMgr.Instance.PushObj(sfxList[i].gameObject);
                sfxList.RemoveAt(i);
            }
        }
    }

    public void PlayBGM(string path)
    {
        if (bgmSource == null)
        {
            var obj = new GameObject("BGMSource");
            GameObject.DontDestroyOnLoad(obj);
            bgmSource = obj.AddComponent<AudioSource>();
        }
        ResMgr.Instance.LoadAsync<AudioClip>(path, (clip) =>
        {
            bgmSource.clip = clip;
            bgmSource.loop = true;
            bgmSource.volume = bgmVolume;
            bgmSource.Play();
        });
    }

    public void StopBGM() { if (bgmSource != null) bgmSource.Stop(); }
    public void PauseBGM() { if (bgmSource != null) bgmSource.Pause(); }

    public void SetBGMVolume(float v)
    {
        bgmVolume = v;
        if (bgmSource != null) bgmSource.volume = v;
    }

    public void PlaySFX(string path, bool isLoop = false, UnityAction<AudioSource> callBack = null)
    {
        ResMgr.Instance.LoadAsync<AudioClip>(path, (clip) =>
        {
            var source = PoolMgr.Instance.GetObj("Sound/SfxSource").GetComponent<AudioSource>();
            source.Stop();
            source.clip = clip;
            source.loop = isLoop;
            source.volume = sfxVolume;
            source.Play();
            if (!sfxList.Contains(source))
                sfxList.Add(source);
            callBack?.Invoke(source);
        });
    }

    public void StopSFX(AudioSource source)
    {
        if (sfxList.Contains(source))
        {
            source.Stop();
            sfxList.Remove(source);
            source.clip = null;
            PoolMgr.Instance.PushObj(source.gameObject);
        }
    }

    public void SetSFXVolume(float v)
    {
        sfxVolume = v;
        foreach (var s in sfxList) s.volume = v;
    }

    public void PauseOrResumeSFX(bool play)
    {
        sfxIsPlaying = play;
        foreach (var s in sfxList)
        {
            if (play) s.Play();
            else s.Pause();
        }
    }

    public void ClearSFX()
    {
        foreach (var s in sfxList)
        {
            s.Stop();
            s.clip = null;
            PoolMgr.Instance.PushObj(s.gameObject);
        }
        sfxList.Clear();
    }
}
