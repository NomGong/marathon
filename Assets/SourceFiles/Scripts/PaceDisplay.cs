using System.Collections.Generic;
using UnityEngine;
using TMPro;
using StarterAssets;

public class PaceDisplay : MonoBehaviour
{
    private struct DistanceSample
    {
        public float time;
        public float distance;
    }

    [SerializeField] private ThirdPersonController playerController;
    [SerializeField] private TextMeshProUGUI distanceText;

    private TextMeshProUGUI paceText;
    private CharacterController characterController;
    private readonly List<DistanceSample> distanceSamples = new List<DistanceSample>();

    private float totalDistance;
    private float sampleTimer;
    private float paceDisplayTimer;
    private Vector3 lastPosition;
    private bool hasLastPosition;

    [SerializeField] private float paceWindowSeconds = 60f;
    [SerializeField] private float paceUpdateInterval = 1f;
    [SerializeField] private float minSpeedMps = 0.05f;

    void Awake()
    {
        paceText = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        if (playerController == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                playerController = player.GetComponentInChildren<ThirdPersonController>();
        }

        if (playerController != null)
            characterController = playerController.GetComponent<CharacterController>();

        distanceSamples.Add(new DistanceSample { time = Time.time, distance = 0f });
    }

    void Update()
    {
        TrackDistance();
        RecordDistanceSample();
        UpdateDisplay();
    }

    void TrackDistance()
    {
        if (characterController == null) return;

        Vector3 position = characterController.transform.position;
        if (hasLastPosition)
        {
            Vector3 delta = position - lastPosition;
            delta.y = 0f;
            totalDistance += delta.magnitude;
        }

        lastPosition = position;
        hasLastPosition = true;
    }

    void RecordDistanceSample()
    {
        sampleTimer += Time.deltaTime;
        if (sampleTimer < paceUpdateInterval) return;

        sampleTimer = 0f;
        distanceSamples.Add(new DistanceSample { time = Time.time, distance = totalDistance });

        float cutoff = Time.time - paceWindowSeconds;
        while (distanceSamples.Count > 1 && distanceSamples[0].time < cutoff)
            distanceSamples.RemoveAt(0);
    }

    float GetRollingSpeedMps()
    {
        if (distanceSamples.Count == 0) return 0f;

        DistanceSample oldest = distanceSamples[0];
        float windowDistance = totalDistance - oldest.distance;
        float windowTime = Mathf.Min(Time.time - oldest.time, paceWindowSeconds);

        if (windowTime < 1f) return 0f;

        return windowDistance / windowTime;
    }

    void UpdateDisplay()
    {
        if (distanceText != null)
            distanceText.text = $"DIST {totalDistance / 1000f:F2} km";

        if (paceText == null) return;

        paceDisplayTimer += Time.deltaTime;
        if (paceDisplayTimer < paceUpdateInterval) return;

        paceDisplayTimer = 0f;

        float speedMps = GetRollingSpeedMps();
        if (speedMps < minSpeedMps)
        {
            paceText.text = "PACE 00:00";
            return;
        }

        float secondsPerKm = 1000f / speedMps;
        int totalSeconds = Mathf.RoundToInt(secondsPerKm);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        paceText.text = $"PACE {minutes:D2}:{seconds:D2}";
    }
}
