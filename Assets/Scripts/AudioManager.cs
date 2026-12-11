using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource music, effects;
    public AudioClip hit, win, loss;
    public void Play(AudioClip clip) => effects.PlayOneShot(clip);
    public void ResetAudio()
    {
        music.Stop();
        effects.Stop();
    }
    public void SetMusic(bool playing)
    {
        if (!playing) music.Pause();
        else if (music.timeSamples > 0) music.UnPause();
        else music.Play();
    }
}
