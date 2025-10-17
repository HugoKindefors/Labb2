using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Labb2_HugoKindefors;

namespace Labb2_HugoKindefors.Elements;
internal class Rat : Enemy
{
    private static Random rnd = new Random();
    public  Rat(int x, int y, LevelData level) 
        : base(x, y ,'r',ConsoleColor.Red, "Rat",10, level)
    {
        AttackDice = new Dice(1, 6, 3);
        DefenceDice = new Dice(1, 6, 1);
    }
    public override void Update()
    {

    }
    public override (int dx, int dy) GetMove(Player player, LevelData level)
    {
        var rand = new Random();
        int dir = rand.Next(4);
        return dir switch
        {
            0 => (0, -1),
            1 => (0, 1),
            2 => (-1, 0),
            3 => (1, 0),
            _ => (0, 0)
        };
    }
}

