using UnityEngine;
using System;
using System.Collections.Generic;

public class RouteRecorder : MonoBehaviour
{
    [SerializeField] private float recordInterval = 0.1f;
    [SerializeField] private LapCounter _lapCounter;
    private bool _isRecording = false;
    private float _lastRecordTime;

    public List<RecordedFrame> _recordedFrames;
    private float _startTime;
    private void OnEnable()
    {
        _lapCounter.OnSecondLapStarted += StopRecording;
    }

    private void Start()
    {
        _recordedFrames = new List<RecordedFrame>();
    }

    private void Update()
    {
        if (Time.time >= _lastRecordTime + recordInterval && _isRecording)
        {
            Record();
            _lastRecordTime = Time.time;
        }
    }

    private void Record()
    {
        float recordTime = Time.time - _startTime;
        _recordedFrames.Add(new RecordedFrame
        (
            transform.position,
            transform.rotation,
            recordTime
        ));
        
    }

    public void StopRecording()
    {
        Debug.Log("Stop");
        _isRecording = false;
    }

    public void StartRecording()
    {
        Debug.Log("Recording");
        _recordedFrames.Clear();
        _startTime = Time.time;
        _isRecording = true;
    }

    private void OnDisable()
    {
        _lapCounter.OnSecondLapStarted -= StopRecording;
    }
}