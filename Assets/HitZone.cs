using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections.Generic;

public class HitZone : MonoBehaviour
{
    public Key hitKey = Key.A;

    public float perfectWindow = 0.06f;
    public float goodWindow = 0.18f;
    public float missWindow = 0.5f;
    public ZoneSelector selector;
    public ZoneSelector.Zone zone;

    private Queue<Rigidbody2D> notes = new Queue<Rigidbody2D>();

    // 將新生成的音符加入佇列
    public void RegisterNote(Rigidbody2D note)
    {
        notes.Enqueue(note);
    }

    void Update()
    {
        // 移除已不存在的音符
        while (notes.Count > 0 && notes.Peek() == null)
            notes.Dequeue();

        // 沒有音符就不進行判定
        if (notes.Count == 0)
            return;

        // 取得第一顆待判定音符
        Rigidbody2D note = notes.Peek();

        Vector2 velocity = note.linearVelocity;
        float speed = velocity.magnitude;

        if (speed <= 0)
            return;

        Vector2 displacement =
            note.position - (Vector2)transform.position;

        double offset =
            Vector2.Dot(displacement, velocity.normalized) / speed;

        if (selector != null &&
            selector.currentZone == zone &&
            Keyboard.current != null &&
            Keyboard.current[hitKey].wasPressedThisFrame)
        {
            Judge(offset);
        }
        
        else if (offset >= missWindow)
        {
            Debug.Log("Bad - 未按鍵");
            RemoveNote();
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
        Rigidbody2D note = notes.Dequeue();
        Destroy(note.gameObject);
    }
}