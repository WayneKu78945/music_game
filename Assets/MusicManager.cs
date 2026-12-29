using UnityEngine;

public class MusicManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public AudioSource music;
    public float leadIn = 3f;

    private double startTime;

    public bool IsReady { get; private set; }

    public double SongTime =>
        AudioSettings.dspTime - startTime;
    void Start()
    {
        startTime = AudioSettings.dspTime + leadIn;

        music.PlayScheduled(startTime);

        IsReady = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
