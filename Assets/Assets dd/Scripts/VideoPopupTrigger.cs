using UnityEngine;
using UnityEngine.Video;

public class VideoPopupTrigger : MonoBehaviour
{
    public GameObject videoUI;
    public VideoPlayer videoPlayer;
    public MusicManager musicManager; 

    private void Start()
    {
        if (videoUI != null)
            videoUI.SetActive(false);

        if (videoPlayer != null)
        {
            videoPlayer.isLooping = false;
            videoPlayer.loopPointReached += OnVideoEnd;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (videoUI != null) videoUI.SetActive(true);

            if (musicManager != null)
                musicManager.musicSource.Stop(); 

            if (videoPlayer != null) videoPlayer.Play();
        }
    }

    private void OnVideoEnd(VideoPlayer vp)
    {
        vp.Pause(); 
    }
}
