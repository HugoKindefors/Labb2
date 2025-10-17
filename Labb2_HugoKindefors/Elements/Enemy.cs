using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Labb2_HugoKindefors;
namespace Labb2_HugoKindefors.Elements;

public abstract class Enemy : LevelElement
{
    public string Name { get; set; }
    public int HP { get; set; }

    public Dice AttackDice { get; protected set; }
    public Dice DefenceDice { get; protected set; }

    protected LevelData Level { get; private set; }
   
    public Enemy(int x, int y, char symbol, ConsoleColor color, string name, int hp, LevelData level) 
        : base(x, y, symbol, color)
    {
        Name = name;
        HP = hp;
        Level = level;
    }
    public virtual (int dx, int dy) GetMove(Player player, LevelData level)
    {
        return (0, 0);
    }
    public void Move(int x, int y)
    {
        X += x;
        Y += y;
    }
    public abstract void Update();
}
