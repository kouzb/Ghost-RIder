using UnityEngine;
using System.Collections.Generic;

public class GhostPlayer : MonoBehaviour
{
    [SerializeField] private LapCounter _lapCounter;
    [SerializeField] private RouteRecorder _recorder;

    private List<RecordedFrame> playbackFrames;
    private bool _isPlaying = false;
    private float _playbackStartTime;
    private int _currentIndex = 0;
    private float playbackSpeed = 1.0f;

    private void OnEnable()
    {
        Debug.Log("GhostPlayer OnEnable");
        _lapCounter.OnSecondLapStarted += StartPlaying;
    }

    private void Start()
    {
        Debug.Log("GhostPlayer Start");

        if (_recorder != null)
        {
            playbackFrames = _recorder._recordedFrames;
            Debug.Log($"Frames from recorder: {playbackFrames?.Count ?? 0}");
        }
        else
        {
            Debug.LogError("_recorder is null!");
        }
    }

    void Update()
    {
        Debug.Log($"IsPlaying: {_isPlaying}, Data: {playbackFrames?.Count ?? 0}");
        Debug.Log($"Condition check: {_isPlaying && playbackFrames != null && playbackFrames.Count > 1}");

        if (_isPlaying && playbackFrames != null && playbackFrames.Count > 1)
            Play();
    }

    private void Play()
    {
        float elapsed = (Time.time - _playbackStartTime) * playbackSpeed;
        float playbackTime = elapsed + playbackFrames[0].Time;

        int nextIndex = _currentIndex + 1;

        if (nextIndex >= playbackFrames.Count)
        {
            _isPlaying = false;
            Debug.Log("Playback finished");
            return;
        }

        RecordedFrame current = playbackFrames[_currentIndex];
        RecordedFrame next = playbackFrames[nextIndex];

        if (playbackTime >= next.Time)
        {
            _currentIndex = nextIndex;
        }
        else
        {
            float timeDelta = next.Time - current.Time;
            float t = timeDelta > 0 ? (playbackTime - current.Time) / timeDelta : 0;
            t = Mathf.Clamp01(t);

            transform.position = Vector3.Lerp(current.Position, next.Position, t);
            transform.rotation = Quaternion.Slerp(current.Rotation, next.Rotation, t);
        }
    }

    private void StartPlaying()
    {
        Debug.Log("StartPlaying called!");
        _isPlaying = true;
        _currentIndex = 0;
        _playbackStartTime = Time.time;

        if (playbackFrames != null && playbackFrames.Count > 0)
        {
            transform.position = playbackFrames[0].Position;
            transform.rotation = playbackFrames[0].Rotation;
        }
    }

    private void StopPlaying()
    {
        Debug.Log("StopPlaying called!");
        _isPlaying = false;
    }

    private void OnDisable()
    {
        Debug.Log("GhostPlayer OnDisable");

        if (_lapCounter != null)
            _lapCounter.OnSecondLapStarted -= StartPlaying;
    }
}