using System.Collections;
using UnityEngine;

public class PlayerDead : MonoBehaviour
{
    [Header("General References")]
    public GameObject CanvasUI;
    public AudioSource source;
    public AudioClip heartbeatSlow;
    public AudioClip heartbeatFast;
    public AudioClip flatlineSound;
    public AudioClip horrorStinger;
    public PauseMenu pauseMenu;
    public PlayerCam playerLook;
    public Flashlight flashlightController;

    [Header("Game Over Events")]
    public GameEvent onGameOver;

    [Header("Fade Effect")]
    public CanvasGroup fadePanel;
    public float fadeSpeed = 1.5f;

    [HideInInspector] public bool playerIsDead = false;

    private bool fainted = false;
    private float heartbeatTimer = 0f;
    private float heartbeatInterval = 1f;

    void Start()
    {
        if (fadePanel != null)
            fadePanel.alpha = 0f;

        // Optional: initial heartbeat
        if (heartbeatSlow != null)
            source.PlayOneShot(heartbeatSlow);
    }

    void Update()
    {
        if (playerIsDead || fainted) return;

        // Optional heartbeat pacing effect to simulate anxiety rising as sanity falls
        heartbeatTimer += Time.deltaTime;
        heartbeatInterval = Mathf.Lerp(1.2f, 0.4f, Mathf.Clamp01(heartbeatTimer / 60f));

        if (heartbeatTimer >= heartbeatInterval)
        {
            heartbeatTimer = 0f;
            source.PlayOneShot(heartbeatFast);
        }
    }

    // This method is triggered by SanityManager's onPlayerDeath event
    public void TriggerFaintDeath(Component sender, object data)
    {
        if (!playerIsDead && !fainted)
            StartCoroutine(FaintAndDie());
    }

    IEnumerator FaintAndDie()
    {
        fainted = true;
        Debug.Log("🫀 Player fainted due to complete sanity loss...");

        // Stop normal gameplay
        playerLook.enabled = false;
        flashlightController.flashlightIsOn = false;
        CanvasUI.SetActive(false);

        // Fast heartbeat before collapse
        for (int i = 0; i < 3; i++)
        {
            source.PlayOneShot(heartbeatFast);
            yield return new WaitForSeconds(0.4f);
        }

        // Fade screen to black
        if (fadePanel != null)
        {
            float t = 0f;
            while (fadePanel.alpha < 1f)
            {
                fadePanel.alpha = Mathf.Lerp(0f, 1f, t);
                t += Time.deltaTime * fadeSpeed;
                yield return null;
            }
        }

        // Flatline + delay before game over
        source.PlayOneShot(flatlineSound);
        yield return new WaitForSeconds(2f);

        playerIsDead = true;

        source.PlayOneShot(horrorStinger);
        pauseMenu.isPaused = true;
        onGameOver.Raise();
    }
}