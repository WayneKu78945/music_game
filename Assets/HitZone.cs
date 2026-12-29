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

    private List<Note> notes = new List<Note>();

    // 將新生成的音符加入佇列
    public void RegisterNote(Rigidbody2D note)
    {
        Note noteScript = note.GetComponent<Note>();

        notes.Add(noteScript);

        notes.Sort((a, b) => a.hitTime.CompareTo(b.hitTime));
    }

    void Update()
    {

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
            RemoveNote();
        }
        
        else if (selector != null &&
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

        if (error < perfectWindow)
            Debug.Log("Perfect: " + error.ToString("F3"));
        else if (error < goodWindow)
            Debug.Log("Good: " + error.ToString("F3"));
        else
            Debug.Log("Bad: " + error.ToString("F3"));

        RemoveNote();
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