using UnityEngine;
[System.Serializable]
public class NoteData
{
    public float hitTime;
    [Min(0.01f)]
    public float speed = 2f;
}
