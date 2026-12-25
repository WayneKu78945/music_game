using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    public Rigidbody2D notePrefab;
    public HitZone hitZone;

    public float startDelay = 0f;
    public float spawnInterval = 1.5f;
    public Note.Direction direction = Note.Direction.Down;
    public float noteSpeed = 2f;

    void Start()
    {
        InvokeRepeating(
            nameof(SpawnNote),
            startDelay,
            spawnInterval
        );
    }

    void SpawnNote()
    {
        // 生成新的音符
        Rigidbody2D newNote = Instantiate(
            notePrefab,
            transform.position,
            Quaternion.identity
        );

        Note noteScript = newNote.GetComponent<Note>();
        noteScript.moveDirection = direction;
        noteScript.speed = noteSpeed;


        // 將音符加入對應 HitZone 的佇列
        hitZone.RegisterNote(newNote);
    }
}