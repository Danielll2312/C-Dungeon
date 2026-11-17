using System;

class Gegner
{
    public string Name = "Unbekannter Gegner";
    public int Lebenspunkte = 10;

    public void ErhalteSchaden(int schaden)
    {
        Lebenspunkte = Math.Max(0, Lebenspunkte - schaden);
    }
}