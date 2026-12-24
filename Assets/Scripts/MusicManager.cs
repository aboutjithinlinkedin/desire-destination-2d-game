using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioClip track1;
    public AudioClip track2;

    void Start()
    {
        PlayTrack(track1); 
    }

    public void PlayTrack(AudioClip newTrack)
    {
        if (musicSource.clip == newTrack) return;

        musicSource.Stop();
        musicSource.clip = newTrack;
        musicSource.Play();
    }

    public void SwitchToTrack2()
    {
        PlayTrack(track2);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SwitchToTrack2();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayTrack(track1); 
        }
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }
}
