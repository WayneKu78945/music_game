using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    public Rigidbody2D notePrefab;
    public HitZone hitZone;

    public MusicManager musicManager;

    public Note.Direction direction = Note.Direction.Down;
    public NoteData[] chart;

    private int noteIndex = 0;
    private float distance;

    void Start()
    {
        distance = Vector2.Distance(
            transform.position,
            hitZone.transform.position
        );

        // 依照生成時間排序
        System.Array.Sort(chart, (a, b) =>
            GetSpawnTime(a).CompareTo(GetSpawnTime(b))
        );
    }

    double GetSpawnTime(NoteData data)
    {
        return data.hitTime - distance / data.speed;
    }

    void SpawnNote(NoteData data)
    {
        // Debug.Log(
        //     gameObject.name +
        //     " | SongTime: " + musicManager.SongTime +
        //     " | HitTime: " + data.hitTime
        // );
        // 生成新的音符
        Rigidbody2D newNote = Instantiate(
            notePrefab,
            transform.position,
            Quaternion.identity
        );

        Note noteScript = newNote.GetComponent<Note>();
        noteScript.moveDirection = direction;
        noteScript.speed = data.speed;
        noteScript.hitTime = data.hitTime;
        noteScript.musicManager = musicManager;
        noteScript.targetPosition = hitZone.transform.position;

        // 將音符加入對應 HitZone 的佇列
        hitZone.RegisterNote(newNote);
    }

    void Update()
    {
        if (!musicManager.IsReady)
            return;

        if (musicManager.SongTime < 0)
            return;

        double songTime = musicManager.SongTime;

        // 檢查是否需要生成新的音符
        while (
            noteIndex < chart.Length &&
            songTime >= GetSpawnTime(chart[noteIndex])
        )
        {
            SpawnNote(chart[noteIndex]);
            noteIndex++;
        }
    }
}