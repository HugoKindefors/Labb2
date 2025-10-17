using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb2_HugoKindefors.Elements;
internal class Snake : Enemy
{
    public Snake(int x, int y, LevelData level)
        : base(x, y, 's', ConsoleColor.Green, "Snake", 25, level)
    {
        AttackDice = new Dice(3, 4, 2);
        DefenceDice = new Dice(1, 8, 5);
    }
    public override void Update()
    {
        
    }
    public override (int dx, int dy) GetMove(Player player, LevelData level)
    {
        int dxToPlayer = player.X - X;
        int dyToPlayer = player.Y - Y;
        double dist = Math.Sqrt(dxToPlayer * dxToPlayer + dyToPlayer * dyToPlayer);

        if (dist > 2.0)
            return (0, 0);

        var options = new (int dx, int dy)[] { (1, 0), (-1, 0), (0, 1), (0, -1) };
        double best = dist;
        int bdx = 0, bdy = 0;

        foreach (var (cdx, cdy) in options)
        {
            int nx = X + cdx;
            int ny = Y + cdy;

            if (level.IsBlocked(nx, ny)) continue; 

            double nd = Math.Sqrt(Math.Pow(player.X - nx, 2) + Math.Pow(player.Y - ny, 2));
            if (nd > best)
            {
                best = nd;
                bdx = cdx;
                bdy = cdy;
            }
        }

        return (bdx, bdy);
    }
}
  
