
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Unity.Cinemachine;
using System.Collections;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    [Header("Checkpoint")]
    [SerializeField] private Transform startingRespawnPoint;

    [Header("Camera")]
    [SerializeField] private CinemachineBrain cinemachineBrain;

    [Header("Screen Effect")]
    [SerializeField] private Volume globalVolume;
    [SerializeField] private float fadeDuration = 1.2f;
    [SerializeField] private float deathDuration = 3f;
    [SerializeField] private float deathSaturation = -65f;

    private Vector3 lastCheckpointPosition;
    private float lastCameraRotation;

    private ColorAdjustments colorAdjustments;
    private float normalSaturation;
    private float normalExposure;

    private bool isRespawning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (startingRespawnPoint != null)
        {
            lastCheckpointPosition = startingRespawnPoint.position;
            lastCameraRotation = startingRespawnPoint.eulerAngles.y;
        }
    }

    private void Start()
    {
        WorldStateManager.Instance.SaveWorldState();

        if (globalVolume != null)
        {
            globalVolume.profile.TryGet(out colorAdjustments);

            if (colorAdjustments != null)
            {
                normalSaturation = colorAdjustments.saturation.value;
                normalExposure = colorAdjustments.postExposure.value;
            }
        }

        if (cinemachineBrain == null)
            Debug.LogError("Cinemachine Brain is not assigned!");
    }

    public void SetCheckpoint(Vector3 position, float cameraRotation)
    {
        if (isRespawning)
            return;

        lastCheckpointPosition = position;
        lastCameraRotation = cameraRotation;

        WorldStateManager.Instance.SaveWorldState();

        Debug.Log("Checkpoint Saved: " + position);
    }

    public void PlayerFell()
    {
        if (isRespawning)
            return;

        isRespawning = true;

        if (cinemachineBrain != null)
            cinemachineBrain.enabled = false;

        StartCoroutine(FallAndRespawn());
    }

    private IEnumerator FallAndRespawn()
    {
        yield return StartCoroutine(
            ChangeScreenEffect(deathSaturation, normalExposure, fadeDuration)
        );

        float remainingTime = Mathf.Max(0f, deathDuration - fadeDuration);

        yield return new WaitForSecondsRealtime(remainingTime);

        RespawnPlayer();

        if (cinemachineBrain != null)
            cinemachineBrain.enabled = true;

        yield return StartCoroutine(
            ChangeScreenEffect(normalSaturation, normalExposure, fadeDuration)
        );

        isRespawning = false;
    }

    private IEnumerator ChangeScreenEffect(
        float targetSaturation,
        float targetExposure,
        float duration)
    {
        if (colorAdjustments == null)
            yield break;

        float startSaturation = colorAdjustments.saturation.value;
        float startExposure = colorAdjustments.postExposure.value;
        float timer = 0f;

        if (duration <= 0f)
        {
            colorAdjustments.saturation.value = targetSaturation;
            colorAdjustments.postExposure.value = targetExposure;
            yield break;
        }

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(timer / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            colorAdjustments.saturation.value =
                Mathf.Lerp(startSaturation, targetSaturation, t);

            colorAdjustments.postExposure.value =
                Mathf.Lerp(startExposure, targetExposure, t);

            yield return null;
        }

        colorAdjustments.saturation.value = targetSaturation;
        colorAdjustments.postExposure.value = targetExposure;
    }

    public void RespawnPlayer()
    {
        WorldStateManager.Instance.RestoreWorldState();

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.position = lastCheckpointPosition;
            rb.rotation = Quaternion.Euler(
                0f,
                lastCameraRotation,
                0f
            );
        }
        else
        {
            player.transform.position = lastCheckpointPosition;
            player.transform.rotation = Quaternion.Euler(
                0f,
                lastCameraRotation,
                0f
            );
        }

        Debug.Log("Player Respawned!");
    }
}
