using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb2_HugoKindefors;

public class Dice
{
    private static readonly Random random = new Random();

    public int NumberOfDice { get; }
    public int SidesPerDice { get; }
    public int Modifier { get; }

    public Dice(int numberOfDice, int sidesPerDice, int modifier)
    {
        if (numberOfDice <= 0) throw new ArgumentOutOfRangeException(nameof(numberOfDice));
        if (sidesPerDice <= 0) throw new ArgumentOutOfRangeException(nameof(sidesPerDice));

        NumberOfDice = numberOfDice;
        SidesPerDice = sidesPerDice;
        Modifier = modifier;
    }

    public int Throw()
    {
        int total = 0;
        for (int i = 0; i < NumberOfDice; i++)
        {
            total += random.Next(1, SidesPerDice + 1);
        }
        return total + Modifier;
    }

    public override string ToString()
    {
        var sign = Modifier >= 0 ? "+" : ""; 
        return $"{NumberOfDice}d{SidesPerDice}{sign}{Modifier}";
    }
}
