using UnityEngine;

public enum PartType { Wire, Button, Dial, Start, Restart }

public class BombPart : MonoBehaviour
{
    public PartType type;
    public int number;
    public GameManager game;
    private float lastUse = -1f;

    public void Use()
    {
        // A trigger press and a poke can happen on the same frame.
        if (Time.time - lastUse < 0.2f) return;
        lastUse = Time.time;
        if (type == PartType.Wire)
        {
            game.CutWire(number);
        }
        else if (type == PartType.Button)
        {
            game.PressButton(number);
        }
        else if (type == PartType.Dial)
        {
            game.CheckDial();
        }
        else if (type == PartType.Start)
        {
            game.StartGame();
        }
        else if (type == PartType.Restart)
        {
            game.RestartGame();
        }
    }

    public void Turn(int direction)
    {
        game.TurnDial(direction);
    }
}
