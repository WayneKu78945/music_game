using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections.Generic;

public class HitZone : MonoBehaviour
{
    public Key hitKey = Key.A;

    public float perfectWindow = 0.06f;
    public float goodWindow = 0.18f;
    public float missWindow = 0.2f;
    public ZoneSelector selector;
    public ZoneSelector.Zone zone;
    public Color pressedColor = new Color(0.1f, 0.75f, 1f, 1f);

    private List<Note> notes = new List<Note>();

    private SpriteRenderer spriteRenderer;
    private Color normalColor;
    private ScoreManager scoreManager;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        normalColor = spriteRenderer.color;
        scoreManager = FindAnyObjectByType<ScoreManager>();
    }

    // 目前選到這一區且按住按鍵時，格子變色
    void UpdateHighlight()
    {
        bool pressed = selector != null &&
                       selector.currentZone == zone &&
                       Keyboard.current != null &&
                       Keyboard.current[hitKey].isPressed;

        spriteRenderer.color = pressed ? pressedColor : normalColor;
    }

    // 將新生成的音符加入佇列
    public void RegisterNote(Rigidbody2D note)
    {
        Note noteScript = note.GetComponent<Note>();

        notes.Add(noteScript);

        notes.Sort((a, b) => a.hitTime.CompareTo(b.hitTime));
    }

    void Update()
    {
        UpdateHighlight();

        notes.RemoveAll(note => note == null);

        // while (notes.Count > 0 && notes.Peek() == null)
        //     notes.Dequeue();

        // 沒有音符就不進行判定
        if (notes.Count == 0)
            return;

        Note noteScript = notes[0];

        double offset =
            noteScript.musicManager.SongTime - noteScript.hitTime;


        if (offset >= missWindow)
        {
            Debug.Log("Bad - 未按鍵");
            Report(ScoreManager.Judgment.Miss);
            RemoveNote();
        }
        
        // 太早按（音符還沒進入判定範圍）直接忽略，音符保留
        else if (offset > -missWindow &&
                selector != null &&
                selector.currentZone == zone &&
                Keyboard.current != null &&
                Keyboard.current[hitKey].wasPressedThisFrame)
        {
            Judge(offset);
        }
    }

    void Judge(double offset)
    {
        double error = Math.Abs(offset);

        ScoreManager.Judgment judgment =
            error < perfectWindow ? ScoreManager.Judgment.Perfect :
            error < goodWindow ? ScoreManager.Judgment.Good :
            ScoreManager.Judgment.Bad;

        Debug.Log(judgment + ": " + error.ToString("F3"));
        Report(judgment);

        RemoveNote();
    }

    void Report(ScoreManager.Judgment judgment)
    {
        if (scoreManager != null)
            scoreManager.Register(judgment, transform);
    }

    void RemoveNote()
    {
        Note note = notes[0];

        // Debug.Log(
        // "HitTime: " + note.hitTime +
        // " | SongTime: " + note.musicManager.SongTime +
        // " | Distance: " + Vector2.Distance(
        //     note.transform.position,
        //     transform.position
        //     )
        // );

        notes.RemoveAt(0);

        Destroy(note.gameObject);
    }
}