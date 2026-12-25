using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class ZoneSelector : MonoBehaviour
{
    public enum Zone
    {
        Up,
        Down,
        Left,
        Right,
        center
    }

    public Vector2 centerPosition = new Vector2(0, 0);

    public Zone currentZone = Zone.center;

    public Vector2 upPosition = new Vector2(0, 2);
    public Vector2 downPosition = new Vector2(0, -2);
    public Vector2 leftPosition = new Vector2(-2, 0);
    public Vector2 rightPosition = new Vector2(2, 0);
    

    void Start()
    {
        Debug.Log("Here we go");
        SetZone(currentZone);
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            SetZone(Zone.Up);

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            SetZone(Zone.Down);

        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
            SetZone(Zone.Left);

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
            SetZone(Zone.Right);
    }

    void SetZone(Zone zone)
    {
        currentZone = zone;

        switch (zone)
        {
            case Zone.Up:
                transform.position = upPosition;
                break;

            case Zone.Down:
                transform.position = downPosition;
                break;

            case Zone.Left:
                transform.position = leftPosition;
                break;

            case Zone.Right:
                transform.position = rightPosition;
                break;
        }
    }
}