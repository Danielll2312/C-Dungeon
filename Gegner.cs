using System;

public class Gegner
{
    public string name {get; private set;}
    public int Lebenspunkte {get; private set;}
    private int Ruestungswert {get; set;} 
    private int Angriffsbonus {get; set;} 
    private int SchadensWuerfel {get; set;}

    public void ErhalteSchaden(int schaden)
    {
        schaden = Math.Max(0, schaden);
        Lebenspunkte -= schaden;
        BegrenzeLebenspunkte();
    }

    private void BegrenzeLebenspunkte()
    {
        Lebenspunkte = Math.Max(0, Lebenspunkte);
    }

    public bool IstBesiegt()
    {
        return Lebenspunkte <= 0;
    }

    public Gegner(string name,int lebensPunkte, int ruestungswert, int angriffsbonus, int schadensWuerfel)
    {
        this.name = name;
        Lebenspunkte = Math.Max(1, lebensPunkte);
        Ruestungswert = ruestungswert;
        Angriffsbonus = angriffsbonus;
        SchadensWuerfel = schadensWuerfel;
    }
}