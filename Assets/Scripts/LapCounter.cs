using UnityEngine;
using System;

public class LapCounter : MonoBehaviour
{
    [SerializeField] private GhostPlayer _ghostPlayer;
    public event Action OnSecondLapStarted; 

    private int lapCount = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<RouteRecorder>(out RouteRecorder routeRecorder))
        {
            lapCount++;
           
            if (lapCount == 1)
            {
                routeRecorder.StopRecording();
                _ghostPlayer.gameObject.SetActive(true);
                OnSecondLapStarted?.Invoke();
            }
        }
    }
}