using System;

public static class Wuerfel
{
    public static int Wuerfeln(int seiten)
    {
        int ergebnis = Random.Shared.Next(1, seiten + 1);
        return ergebnis;
    }

    public static int W20()
    {
        return Wuerfeln(20);
    }

    public static int AttributAuswuerfeln()
    {
        int sum = 0;
        int minWurf = 7;
        for (int i = 0; i < 4; i++)
        {
            int wurf = Wuerfeln(6);
            if (wurf < minWurf)
            {
                minWurf = wurf;
            }
            Console.WriteLine($"Wurf {i + 1}: {wurf}");
            sum += wurf;
        }
        Console.WriteLine($"Summe der Würfe: {sum}");
        Console.WriteLine($"Kleinster Wurf: {minWurf}");
        sum -= minWurf;
        Console.WriteLine($"Ihr kleinster Wurf wurde abgezogen: {sum}");

        return sum;
    }
}