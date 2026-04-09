using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class EndingControllerScript : MonoBehaviour
{
    [Header("Video & Scene Setup")]
    // Drag the 'End-video-player' GameObject here.
    public VideoPlayer videoPlayer;

    // Drag the GameObject that contains the table, lights, etc.
    public GameObject sceneContentContainer;

    [Header("Behavior Settings")]
    // How long to display the scene before the video starts (in seconds).
    public float sceneDisplayDuration = 5f;

    public string nextSceneName = ""; // Optional: Scene to load after the video finishes.

    private bool isTransitioning = false;

    void Start()
    {
        // Set up the cursor for menu interaction.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 1. *Initial State:* Make sure the main scene content is VISIBLE immediately.
        if (sceneContentContainer != null)
        {
            sceneContentContainer.SetActive(true);
        }

        // 2. Initial Video State: Ensure the video player is HIDDEN/disabled at the start.
        if (videoPlayer != null)
        {
            videoPlayer.gameObject.SetActive(false);
            // Start the timer to play the video.
            StartCoroutine(AutoStartVideo());
        }
        else
        {
            // THIS IS THE LINE CAUSING YOUR ERROR!
            Debug.LogError("VideoPlayer is not assigned on " + gameObject.name + ". Cannot start video timer.");
        }
    }

    IEnumerator AutoStartVideo()
    {
        Debug.Log($"Scene visible. Waiting for {sceneDisplayDuration} seconds before starting video.");

        // Wait for the specified duration while the scene is visible.
        yield return new WaitForSeconds(sceneDisplayDuration);

        // Check if we are already transitioning (e.g., if Update skipped it).
        if (isTransitioning) yield break;

        StartVideoTransition();
    }

    void StartVideoTransition()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        // 1. *HIDE THE SCENE CONTENT* (The table, lights, etc.)
        if (sceneContentContainer != null)
        {
            sceneContentContainer.SetActive(false);
        }

        // 2. *SHOW AND PLAY THE VIDEO*
        videoPlayer.gameObject.SetActive(true);
        videoPlayer.Play();
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        // Unsubscribe the event.
        vp.loopPointReached -= OnVideoEnd;

        // Stop the video player and hide it.
        vp.Stop();
        vp.gameObject.SetActive(false);

        // 3. *LOAD THE NEXT SCENE*
        LoadNextScene();
    }

    void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            Debug.Log("Video finished. Loading scene: " + nextSceneName);
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.Log("Video finished. No next scene specified.");
            // If no next scene, you might want to enable content again or just wait.
        }
    }

    void Update()
    {
        // Optional: allow player to skip the video playback once it has started.
        if (videoPlayer != null && videoPlayer.isPlaying && Input.anyKeyDown)
        {
            // Trigger the end logic immediately.
            OnVideoEnd(videoPlayer);
        }
    }
}