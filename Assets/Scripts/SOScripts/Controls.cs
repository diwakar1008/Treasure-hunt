using UnityEngine;

[CreateAssetMenu(fileName = "Controls", menuName = "TreasureHunt/Controls", order = 1)]
public class Controls : ScriptableObject
{
    [Header("Movement")]
    public KeyCode moveUp = KeyCode.W;
    public KeyCode moveDown = KeyCode.S;
    public KeyCode moveLeft = KeyCode.A;
    public KeyCode moveRight = KeyCode.D;

    [Header("Actions")]
    public KeyCode run = KeyCode.LeftShift;
    public KeyCode walk = KeyCode.LeftAlt;
    public KeyCode attack = KeyCode.Mouse0;
    public KeyCode axe = KeyCode.Mouse1;
    public KeyCode jump = KeyCode.Space;
}
