using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb2_HugoKindefors;
public class Player
{
     public Player(int x, int y)
    {
        X = x;
        Y = y;
        HP = 100;
        AttackDice = new Dice(2, 6, 2);
        DefenceDice = new Dice(2, 6, 0);
    }
    public int X { get; private set; }
    public int Y { get; private set; }
    public int HP { get; set; }
    public Dice AttackDice { get; }
    public Dice DefenceDice { get; }

    public void SetPosition(int x, int y)
    {
        X = x;
        Y = y;
    }
    public void Move(int x, int y)
    {
        X += x;
        Y += y;
    }
 
    public void Draw()
    {
        Console.SetCursorPosition(X, Y);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("@");
        Console.ResetColor();
    }
}
