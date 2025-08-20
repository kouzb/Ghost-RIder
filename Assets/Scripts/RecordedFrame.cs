using UnityEngine;

public class RecordedFrame 
{
    private Vector3 _position;
    private Quaternion _rotation;
    private float _time;

    public Vector3 Position => _position;   
    public Quaternion Rotation => _rotation;
    public float Time => _time;

    public RecordedFrame(Vector3 position, Quaternion rotation, float time)
    {
        _position = position;
        _rotation = rotation;
        _time = time;
    }
}