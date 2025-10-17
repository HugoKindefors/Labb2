using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Labb2_HugoKindefors.Elements;

namespace Labb2_HugoKindefors;

 public class GameLoop
{
    private LevelData level;
    private Player player;
    private int hudStartRow;
    private readonly Queue<string> hudLines = new Queue<string>();
    private const int hudMaxLines = 2;

    public void Run()
    {
        level = new LevelData();

        level.Load("Levels/Level1.txt");

        player = new Player(level.PlayerStartX, level.PlayerStartY);
        level.Player = player;
        Console.Clear();
        hudStartRow = level.Height + 1;

        
        level.DrawAll(player);
        player.Draw();

        while (true)
        {

            var key = Console.ReadKey(true).Key;   

            int dx = 0;
            int dy = 0; 

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    dy = -1;
                    break;
                case ConsoleKey.DownArrow:
                    dy = 1;
                    break;
                case ConsoleKey.LeftArrow:
                    dx = -1;
                    break;
                case ConsoleKey.RightArrow:
                    dx = 1;
                    break;
                case ConsoleKey.Escape:
                    return;
            }

            int nextX = player.X + dx;
            int nextY = player.Y + dy;


            if (dx != 0 || dy != 0)
            {
                var enemyAtTarget = level.GetEnemyAt(nextX, nextY);
                if (enemyAtTarget != null)
                {
                    
                    ResolveCombatPlayerFirst(player, enemyAtTarget);
                    if (player.HP <= 0) return; 
                }
                else if (!level.IsBlocked(nextX, nextY) && level.GetEnemyAt(nextX, nextY) == null)
                {
                   
                    Console.SetCursorPosition(player.X, player.Y);
                    Console.Write(' ');
                    player.SetPosition(nextX, nextY);
                }
            }
      
            level.DrawNewlyVisibleWalls(player);

            foreach(var enemy in level.Enemies().ToList())
{
                var (edx, edy) = enemy.GetMove(player, level);
                int nEx = enemy.X + edx;
                int nEy = enemy.Y + edy;

                if (edx == 0 && edy == 0) continue;

                if (nEx == player.X && nEy == player.Y)
                {
                    ResolveCombatEnemyFirst(enemy, player);
                    if (player.HP <= 0) return;
                    continue;
                }

                if (!level.IsBlocked(nEx, nEy) && level.GetEnemyAt(nEx, nEy) == null)
                {
                    Console.SetCursorPosition(enemy.X, enemy.Y);
                    Console.Write(' ');
                    enemy.Move(edx, edy);

                    double dist = Math.Sqrt(Math.Pow(player.X - enemy.X, 2) + Math.Pow(player.Y - enemy.Y, 2));
                    if (dist <= 5.0)
                        enemy.Draw();
                }
            }

            foreach (var e in level.Enemies())
            {
                double dist = Math.Sqrt((player.X - e.X) * (player.X - e.X) + (player.Y - e.Y) * (player.Y - e.Y));
                Console.SetCursorPosition(e.X, e.Y);
                if (dist <= 5.0)
                {
                    e.Draw();
                }
                else
                {
                    Console.Write(' ');
                }
            }

            player.Draw();
        }
        
    }

    private void ResolveCombatPlayerFirst(Player player, Enemy enemy)
    {
        int attack = player.AttackDice.Throw();
        int defence = enemy.DefenceDice.Throw();
        int dmg = Math.Max(0, attack - defence);
        enemy.HP -= dmg;
        LogHud($"Player atk {attack} vs {enemy.Name} def {defence} -> {dmg} dmg");

        if (enemy.HP <= 0)
        {
            level.RemoveElement(enemy);
            Console.SetCursorPosition(enemy.X, enemy.Y);
            Console.Write(' ');
            return;
        }

        int eAttack = enemy.AttackDice.Throw();
        int pDefence = player.DefenceDice.Throw();
        int eDmg = Math.Max(0, eAttack - pDefence);
        player.HP -= eDmg;
        LogHud($"{enemy.Name} atk {eAttack} vs Player def {pDefence} -> {eDmg} dmg");
        if (player.HP <= 0)
        {
            Console.Clear();
            Console.WriteLine("Game Over!");
        }
    }

    private void ResolveCombatEnemyFirst(Enemy enemy, Player player)
    {
        int attack = enemy.AttackDice.Throw();
        int defence = player.DefenceDice.Throw();
        int dmg = Math.Max(0, attack - defence);
        player.HP -= dmg;
        LogHud($"{enemy.Name} atk {attack} vs Player def {defence} -> {dmg} dmg");
        if (player.HP <= 0)
        {
            Console.Clear();
            Console.WriteLine("Game Over!");
            return;
        }

        int pAttack = player.AttackDice.Throw();
        int eDef = enemy.DefenceDice.Throw();
        int pDmg = Math.Max(0, pAttack - eDef);
        enemy.HP -= pDmg;
        LogHud($"Player atk {pAttack} vs {enemy.Name} def {eDef} -> {pDmg} dmg");
        if (enemy.HP <= 0)
        {
            level.RemoveElement(enemy);
            Console.SetCursorPosition(enemy.X, enemy.Y);
            Console.Write(' ');
        }
    }

    private void LogHud(string line)
    {
        while (hudLines.Count >= hudMaxLines) hudLines.Dequeue();
        hudLines.Enqueue(line + $" | Player HP: {player.HP}");
        int row = hudStartRow;
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkBlue;
        for (int i = 0; i < hudMaxLines; i++)
        {
            Console.SetCursorPosition(0, row + i);
            Console.Write(new string(' ', Math.Max(0, level.Width)));
        }
        int idx = 0;
        foreach (var l in hudLines)
        {
            Console.SetCursorPosition(0, row + idx);
            Console.Write(l.Length > level.Width ? l.Substring(0, level.Width) : l);
            idx++;
        }
        Console.ResetColor();
    }
}

