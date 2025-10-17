using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb2_HugoKindefors.Elements;

public abstract class LevelElement
{
    public int X { get; protected set; }
    public int Y { get; protected set; }
    public char Symbol { get; protected set; }
    public ConsoleColor Color { get; protected set; }

    public LevelElement(int x, int y, char symbol, ConsoleColor color)
    {
        X = x;
        Y = y;
        Symbol = symbol;
        Color = color;

    }

    public void Draw()
    {
        Console.SetCursorPosition(X, Y);
        Console.ForegroundColor = Color;
        Console.Write(Symbol);
        Console.ResetColor();
    }

       
}

