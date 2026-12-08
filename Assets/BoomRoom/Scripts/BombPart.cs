// goes on every wire, button, the dial, and the start and 
// restart buttons, and tells the GameManager which one was used
// Jacob Bianco
using UnityEngine;

public enum PartType { Wire, Button, Dial, Start, Restart }

// Put this on anything on the bomb you can click or point at
public class BombPart : MonoBehaviour
{
    public PartType type;
    public int number;
    public GameManager game;

    public void Use()
    {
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
