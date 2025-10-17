using Labb2_HugoKindefors.Elements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Labb2_HugoKindefors; 
public class LevelData
{
    private List<LevelElement> elements = new List<LevelElement>();
    public IReadOnlyList<LevelElement> Elements => elements;

    private readonly HashSet<string> discoveredWallPositions = new HashSet<string>();

    public int PlayerStartX { get; private set; }
    public int PlayerStartY { get; private set; }
    public Player? Player { get; set; }
    public int Width { get; private set; }
    public int Height { get; private set; }
    public void Load(string filename)
    {
        string path = Path.IsPathRooted(filename)
            ? filename
            : Path.Combine(AppContext.BaseDirectory, filename);
        var lines = File.ReadAllLines(path);
        Height = lines.Length;
        Width = lines.Length == 0 ? 0 : lines.Max(l => l.Length);

        for (int y = 0; y < lines.Length; y++)
        {
            for (int x = 0; x < lines[y].Length; x++)
            {
                char c = lines[y][x];

                switch (c)
                {
                    case '#':
                        elements.Add(new Wall(x, y));
                        break;
                    case 'r':
                        elements.Add(new Rat(x, y, this));
                        break;
                    case 's':
                        elements.Add(new Snake(x, y, this));
                        break;
                    case '@':
                        PlayerStartX = x;
                        PlayerStartY = y;
                        break;
                }
            }
        }
    }
    public void DrawAll(Player player)
    {
        const int visionRadius = 5;

        foreach (var element in elements)
        {
            if (element is Wall wall)
            {
                bool within = Distance(player.X, player.Y, wall.X, wall.Y) <= visionRadius;
                if (within)
                {
                    MarkWallDiscovered(wall.X, wall.Y);
                    wall.Draw();
                }
                else if (IsWallDiscovered(wall.X, wall.Y))
                {
                    wall.Draw();
                }
            }
            else if (element is Enemy enemy)
            {
                bool within = Distance(player.X, player.Y, enemy.X, enemy.Y) <= visionRadius;
                if (within)
                {
                    enemy.Draw();
                }
            }
        }
    }

    public void DrawNewlyVisibleWalls(Player player)
    {
        const int visionRadius = 5;
        foreach (var wall in elements.OfType<Wall>())
        {
            bool within = Distance(player.X, player.Y, wall.X, wall.Y) <= visionRadius;
            if (within && !IsWallDiscovered(wall.X, wall.Y))
            {
                MarkWallDiscovered(wall.X, wall.Y);
                wall.Draw();
            }
        }
    }

    public bool IsBlocked(int x, int y)
    {
        foreach (var element in elements)
        {
            if (element.X == x && element.Y == y && element is Wall)
            {
                return true;
            }
        }
        return false;
    }

    public bool IsOccupiedByAny(int x, int y)
    {
        foreach (var element in elements)
        {
            if (element.X == x && element.Y == y)
            {
                return true;
            }
        }
        return false;
    }

    public Enemy? GetEnemyAt(int x, int y)
    {
        foreach (var enemy in elements.OfType<Enemy>())
        {
            if (enemy.X == x && enemy.Y == y) return enemy;
        }
        return null;
    }

    public IEnumerable<Enemy> Enemies()
    {
        return elements.OfType<Enemy>();
    }

    public void RemoveElement(LevelElement element)
    {
        elements.Remove(element);
    }

    private static int Distance(int x1, int y1, int x2, int y2)
    {
        int dx = x1 - x2;
        int dy = y1 - y2;
        double dist = Math.Sqrt(dx * dx + dy * dy);
        return (int)Math.Floor(dist);
    }

    private void MarkWallDiscovered(int x, int y)
    {
        discoveredWallPositions.Add($"{x},{y}");
    }

    private bool IsWallDiscovered(int x, int y)
    {
        return discoveredWallPositions.Contains($"{x},{y}");
    }
}

