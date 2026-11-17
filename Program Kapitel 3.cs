using System;
using System.Reflection;
using System.Runtime.Intrinsics.Arm;

internal class Program
{
    static void Main(string[] args)
    {
        const int maximaleLebenspunkte = 20;
        int lebenspunkte = maximaleLebenspunkte;
        int gold = 5;
        bool imDungeon = false;
        double anteil = (double)lebenspunkte/maximaleLebenspunkte;
        int prozentLP = (int)(anteil * 100);
        bool isNahkampfer = false;
        bool isFernkampfer = false;
        bool isMagier = false;
        bool klassenAuswahlErfolgt;
        string klassenname = "";
        int staerke = 0;
        int geschicklichkeit = 0;
        int intelligenz = 0;
        int angriffsBonus = 0;


        //Gegner erstellen
        Gegner Goblin = new Gegner();
        Goblin.Name = "Goblin";
        Goblin.Lebenspunkte = 10;
        Console.WriteLine($"Gegner erstellt: {Goblin.Name} mit {Goblin.Lebenspunkte} Lebenspunkten");

        Gegner Skelett = new Gegner();
        Skelett.Name = "Skelett";
        Skelett.Lebenspunkte = 15;
        Skelett.ErhalteSchaden(5); 
        Console.WriteLine($"Gegner erstellt: {Skelett.Name} mit {Skelett.Lebenspunkte} Lebenspunkten");

        Gegner Ork = new Gegner();
        Ork.Name = "Ork";
        Ork.Lebenspunkte = 20;
        Console.WriteLine($"Gegner erstellt: {Ork.Name} mit {Ork.Lebenspunkte} Lebenspunkten");


        string[] gegnerNamen = { "Goblin", "Ork", "Troll" };
        int[] gegnerLebenspunkte = {10, 20, 30};
        int[] gegnerRuestung = {5, 10, 15};

        for (int i = 0; i < gegnerNamen.Length; i++)
        {
            System.Console.WriteLine($"{i+1}. {gegnerNamen[i]}");
        }

        foreach (string gegner in gegnerNamen)
        {
            System.Console.WriteLine(gegner);
        }

        int gegnerIndex = Random.Shared.Next(gegnerNamen.Length);
        string zufallsGegner = gegnerNamen[gegnerIndex];
        int gegnerLP = gegnerLebenspunkte[gegnerIndex];
        int gegnerRuestungWert = gegnerRuestung[gegnerIndex];
        
        ZeigeTitel();
        ZeigeKammer();
        System.Console.WriteLine("--- AKTUELLER ZUSTAND ---");
        System.Console.WriteLine($"Lebenspunkte: {lebenspunkte}");
        System.Console.WriteLine($"Gold: {gold}");
        System.Console.WriteLine($"Im Dungeon: {imDungeon}");
        System.Console.WriteLine($"Maximallebenspunkte: {maximaleLebenspunkte}\n");
        System.Console.WriteLine("Sie sind verwirrt und probieren das Hologram anzufassen und es erscheint ein neuer Text mit einer Aufforderung\n");
        System.Console.Write("Wie soll Ihr Held heißen?: ");
        string name = Console.ReadLine() ?? "Held";
        if (string.IsNullOrWhiteSpace(name))
        {
            name = "Unbekannter";
        }
        else {name = name.Trim();}
        System.Console.WriteLine($"Guten Tag {name}. Sie besitzen {lebenspunkte} Lebenspunkte und {gold} Gold.\n");
        System.Console.WriteLine("Drei bunte Kristalle reißen sich aus dem Boden und schweben vor ihrem Gesicht, auf den Steinen steht jeweils ein anderes Wort\n");
        System.Console.WriteLine("Wähle aus:\n1 = Nahkämpfer, 2 = Fernkämpfer, 3= Magier");
        
        int klassenwahl = LiesZahl(1, 3);

        System.Console.WriteLine("Sie würfeln mit 4 W6 Würfeln.");

        System.Console.WriteLine("Stärke: ");
        staerke = AttributAuswuerfeln();
        System.Console.WriteLine("Geschicklichkeit: ");
        geschicklichkeit = AttributAuswuerfeln();
        System.Console.WriteLine("Intelligenz: ");
        intelligenz = AttributAuswuerfeln();
        if (staerke <= 10)
        {
            System.Console.WriteLine($"Sie erhalten zusätzliche Stärke von {staerke}, ziemlich schwach!");
        }
        else
        {
            System.Console.WriteLine($"Sie erhalten zusätzliche Stärke von {staerke}, gut gemacht!");
        }

        switch(klassenwahl)
        {
            case 1:
                isNahkampfer = true;
                klassenname = "Nahkämpfer";
                staerke++;
                angriffsBonus = BerechneAngriffsBonus(staerke);
                System.Console.WriteLine("Die bunten Kristalle vibrieren laut und verpuffen,\n es erscheint ein neues Hologram");
                System.Console.WriteLine($"Dein Held {name} gehört der Klasse Nahkämpfer an und besitzt {staerke} Stärke und einen Angriffsbonus von {angriffsBonus}!");
                break;
            case 2:
                isFernkampfer = true;
                klassenname = "Fernkämpfer";
                geschicklichkeit++;
                angriffsBonus = BerechneAngriffsBonus(geschicklichkeit);
                System.Console.WriteLine("Die bunten Kristalle vibrieren laut und verpuffen,\n es erscheint ein neues Hologram");
                System.Console.WriteLine($"Dein Held {name} gehört der Klasse Fernkämpfer an und besitzt {geschicklichkeit} Geschicklichkeit und einen Angriffsbonus von {angriffsBonus}!");
                break;
            case 3:
                isMagier = true;
                klassenname = "Magier";
                intelligenz++;
                angriffsBonus = BerechneAngriffsBonus(intelligenz);
                System.Console.WriteLine("Die bunten Kristalle vibrieren laut und verpuffen,\n es erscheint ein neues Hologram");
                System.Console.WriteLine($"Dein Held {name} gehört der Klasse Magier an und besitzt {intelligenz} Intelligenz und einen Angriffsbonus von {angriffsBonus}!");
                break;
            default:
                klassenname = "Abenteurer";
                System.Console.WriteLine("Die bunten Kristalle vibrieren laut und verpuffen,\n es erscheint ein neues Hologram");
                System.Console.WriteLine($"Dein Held {name} gehört der Klasse Abenteurer an!");
                break;
        }


        if (isNahkampfer || isFernkampfer || isMagier)
        {
            klassenAuswahlErfolgt = true;
        }
        else if (!isNahkampfer || !isFernkampfer || !isMagier)
        {
            klassenAuswahlErfolgt = false;
        }

        System.Console.WriteLine("Ihnen stehen 3 Eingänge zur Verfügung. Welchen wählen Sie?");
        Console.WriteLine("1 = Steintor");
        Console.WriteLine("2 = Geheimer Bibliothekseingang");
        Console.WriteLine("3 = Runenpforte");
        Console.Write("Zugang: ");
        
        int zugang = int.Parse(Console.ReadLine() ?? "");
        int w20 = 0;
        int zugangsBonus = 0;

        bool gueltigerZugang = zugang >= 1 && zugang <= 3;

        if (!gueltigerZugang)
        {
            System.Console.WriteLine("Dieser Zugang existiert nicht!");
        }
        else
        {
            imDungeon = true;
            if (zugang == 1)
            {
                System.Console.WriteLine("Sie stemmen sich gegen das schwere Tor.");
                zugangsBonus = staerke;
                w20 = Wuerfel(20);
                Console.WriteLine($"Sie haben einen Würfel geworfen: {w20}\n");

                int gesamtErgebnis = w20 + zugangsBonus;
                bool erfolg;

                if (w20 == 1)
                {
                    erfolg = false;
                    System.Console.WriteLine("Das Tor fällt.... Aber auf Sie... Sie wurden zerquetscht");
                }
                else if (w20 == 20)
                {
                    erfolg = true;
                    System.Console.WriteLine("Das Tor sprengt sich weg, als hätte eine Explosion die Tür getroffen.");
                }
                else
                {
                    erfolg = gesamtErgebnis >= 24;
                    if (erfolg)
                    {
                        System.Console.WriteLine("Das Tor sprengt sich weg, als hätte eine Explosion die Tür getroffen.");
                    }
                    else
                    {
                        System.Console.WriteLine("Das Tor fällt.... Aber auf Sie... Sie wurden zerquetscht");
                    }
                }
                System.Console.WriteLine($"Wurf: {w20}\nBonus: {zugangsBonus}\nGesamtergebnis: {gesamtErgebnis}\n");
                if (!erfolg)
                {
                    lebenspunkte -= 3;
                    System.Console.WriteLine($"Sie haben dadurch 3 Lebenspunkte verloren.!\n");
                }
            }
            else if (zugang == 2)
            {
                System.Console.WriteLine("Sie suchen nach einem Buch um eine Geheimtür zu öffnen.");
                zugangsBonus = staerke;
                w20 = Wuerfel(20);
                Console.WriteLine($"W20: {w20}\n");

                int gesamtErgebnis = w20 + zugangsBonus;
                bool erfolg;

                if (w20 == 1)
                {
                    erfolg = false;
                    System.Console.WriteLine($"Sie haben das Buch nicht gefunden,\n aber das Buch mit scharfen Zähnen hat Sie gefunden");
                }
                else if (w20 == 20)
                {
                    erfolg = true;
                    System.Console.WriteLine($"Sie haben an dem richtigen Buch gezogen\n und es hat sich ein Geheimgang geöffnet.");
                }
                else
                {
                    erfolg = gesamtErgebnis >= 24;
                    if (erfolg)
                    {
                        System.Console.WriteLine($"Sie haben an dem richtigen Buch gezogen\n und es hat sich ein Geheimgang geöffnet.");
                    }
                    else
                    {
                        System.Console.WriteLine($"Sie haben das Buch nicht gefunden,\n aber das Buch mit scharfen Zähnen hat Sie gefunden");
                    }
                }
                System.Console.WriteLine($"Wurf: {w20}\nBonus: {zugangsBonus}\nGesamtergebnis: {gesamtErgebnis}\n");
                if (!erfolg)
                {
                    lebenspunkte -= 3;
                    System.Console.WriteLine($"Sie haben dadurch 3 Lebenspunkte verloren.!\n");
                }
            }
            else if (zugang == 3)
            {
                System.Console.WriteLine("Sie entziffern die Zeichen der Tür.");
                zugangsBonus = staerke;
                w20 = Wuerfel(20);
                Console.WriteLine($"W20: {w20}\n");

                int gesamtErgebnis = w20 + zugangsBonus;
                bool erfolg;

                if (w20 == 1)
                {
                    erfolg = false;
                    System.Console.WriteLine($"Eine Person die aussah wie ein lila Magier,\n hat sie mit seinem Zauberstab abgeworfen.");
                }
                else if (w20 == 20)
                {
                    erfolg = true;
                    System.Console.WriteLine($"Sie haben einen Handstand gemacht und die Zeichen laut vorgelesen,\nDie Tür hat sich geöffnet");
                }
                else
                {
                    erfolg = gesamtErgebnis >= 24;
                    if (erfolg)
                    {
                        System.Console.WriteLine($"Sie haben einen Handstand gemacht und die Zeichen laut vorgelesen,\nDie Tür hat sich geöffnet");
                    }
                    else
                    {
                        System.Console.WriteLine($"Eine Person die aussah wie ein lila Magier,\n hat sie mit seinem Zauberstab abgeworfen.");
                    }
                }
                System.Console.WriteLine($"Wurf: {w20}\nBonus: {zugangsBonus}\nGesamtergebnis: {gesamtErgebnis}\n");
                if (!erfolg)
                {
                    lebenspunkte -= 3;
                    System.Console.WriteLine($"Sie haben dadurch 3 Lebenspunkte verloren.!\n");
                }
            }

            
            if (imDungeon)
            {
                System.Console.Write("Gib eine Inschrift ein: ");
                string eingabe = Console.ReadLine() ?? "";
                string schluesselwort = "Katze";
                eingabe = eingabe.Trim();
                if (string.IsNullOrEmpty(eingabe))
                {
                    System.Console.WriteLine("Ihre Inschrift ist nicht lesbar.");
                }
                else
                {
                    char erstesZeichen = eingabe[0];
                    if (eingabe.Contains(schluesselwort))
                    {
                        System.Console.WriteLine("Die Rune leuchtet: Das Schlüsselwort ist in der Inschrift enthalten.");
                        System.Console.WriteLine($"Erstes Zeichen: {erstesZeichen}");
                        System.Console.WriteLine($"Der Runenruf: {eingabe.ToUpper()}");
                    }
                    else
                    {
                        System.Console.WriteLine("Die Rune bleibt aus: Das Schlüsselwort ist nicht in der Inschrift enthalten.");
                        System.Console.WriteLine($"Erstes Zeichen: {erstesZeichen}");
                        System.Console.WriteLine($"Der Runenruf: {eingabe.ToUpper()}");
                    }  
                }
            }
            System.Console.Write($"Eine Katze läuft an Ihnen vorbei. Sie sind verwundert als sie anfängt zu sprechen\nSie bietet einen Heiltrank als Kostprobe an\nDie Katze fragt wie stark der Heiltrank sein soll: ");
            int heilung = int.Parse(Console.ReadLine());
            lebenspunkte = Math.Clamp(lebenspunkte + heilung, 0, maximaleLebenspunkte);
            System.Console.WriteLine($"\nLebenspunkte: {lebenspunkte}\nLebenspunkte(Prozent):{(double)lebenspunkte/maximaleLebenspunkte * 100}");
            angriffsBonus = BerechneAngriffsBonus(staerke);
            System.Console.WriteLine($"Angriffsbonus: {angriffsBonus}");

            lebenspunkte = FuehreKampfAus(lebenspunkte, angriffsBonus, zufallsGegner, gegnerLP, gegnerRuestungWert);
            if (lebenspunkte > 0)
            {
                Console.WriteLine("Sieg! Sie haben den Gegner besiegt.");
            }
            else
            {
                Console.WriteLine("Niederlage! Sie wurden besiegt.");
            }
        }

        Console.WriteLine("--- ENDSTAND ---");
        ZeigeStatus(name, klassenname, lebenspunkte, staerke, gold, imDungeon, maximaleLebenspunkte);
    }

    static int FuehreKampfAus(int spielerLP, int spielerBonus, string gegnerName, int gegnerLP, int gegnerRuestung)
    {
        Console.WriteLine("Kampf beginnt!");

        System.Console.WriteLine($"Spieler LP: {spielerLP}");
        System.Console.WriteLine($"Spieler Bonus: {spielerBonus}");
        System.Console.WriteLine($"Gegner: {gegnerName}");
        System.Console.WriteLine($"Gegner LP: {gegnerLP}");
        System.Console.WriteLine($"Gegner Rüstung: {gegnerRuestung}");


        while (spielerLP > 0 && gegnerLP > 0)
        {
            System.Console.WriteLine("Spieler greift an!");
            // Zum Testen voruebergehend durch 1 oder 20 ersetzen.
            int w20 = Wuerfel(20);
            Console.WriteLine($"Ihr Wurf: {w20}, Angriffsbonus: {spielerBonus}");

            bool trifft;
            if (w20 == 1)
            {
                trifft = false;
                Console.WriteLine("Natürliche 1: Ihr Angriff verfehlt automatisch.");
            }
            else if (w20 == 20)
            {
                trifft = true;
                Console.WriteLine("Natürliche 20: Ihr Angriff trifft automatisch.");
            }
            else
            {
                int angriffswert = w20 + spielerBonus;
                trifft = angriffswert >= gegnerRuestung;
                Console.WriteLine($"Angriffswert: {angriffswert}, Rüstung: {gegnerRuestung}");
            }

            if (trifft)
            {
                // Beide Seiten verursachen bei einem Angriff einen W6 Schaden.
                int schaden = Wuerfel(6);
                gegnerLP = Math.Max(0, gegnerLP - schaden);
                Console.WriteLine($"Sie treffen {gegnerName} und verursachen {schaden} Schaden.");
            }
            else
            {
                Console.WriteLine("Ihr Angriff verfehlt.");
            }

            if (gegnerLP <= 0)
            {
                Console.WriteLine($"Spieler LP: {spielerLP}, Gegner LP: {gegnerLP}");
                break; // Ein besiegter Gegner greift nicht mehr an.
            }

            int gegnerSchaden = Wuerfel(6);
            spielerLP = Math.Max(0, spielerLP - gegnerSchaden);
            Console.WriteLine($"{gegnerName} greift an und verursacht {gegnerSchaden} Schaden.");
            Console.WriteLine($"Spieler LP: {spielerLP}, Gegner LP: {gegnerLP}");
        }
        return spielerLP;
    }

    static int LiesZahl(int minimum, int maximum)
    {
        while (true)
        {
            string textEingabe = Console.ReadLine() ?? "";
            bool istGültig = int.TryParse(textEingabe, out int code);

            if (istGültig && code >= minimum && code <= maximum)
            {
                System.Console.WriteLine($"Code {code} ist gültig.");
                return code;
            }
            else if (!istGültig)
            {
                System.Console.WriteLine("Code ist keine Zahl");
                Console.Write("Bitte geben Sie eine gültige Zahl ein: ");
                continue;
            }
            else
            {
                System.Console.WriteLine($"Code ist außerhalb vom Bereich {minimum}-{maximum}");
                Console.Write("Bitte geben Sie eine gültige Zahl ein: ");
                continue;
            }
        }
    }

    static void ZeigeTitel()
    {
        System.Console.WriteLine("> DIE VERLASSENE KRYPTA <");
        System.Console.WriteLine("-------------------------");
        //Prolog und Vorgeschichte 
        System.Console.WriteLine("Sie erwachen von einem Schlaf.");
        System.Console.WriteLine("Sie fühlen sich komisch.\n Als sie aus dem Fenster schauten sahen sie einen schwebenden Riss auf der Straße.");
        System.Console.WriteLine("Ohne zu zögern verlassen Sie ihr Haus und nähern sich dem Riss.\n Auf einen Schlag sieht alles anders aus.");
        Console.WriteLine("Sie stehen vor einem verwitterten Steintor, welches mit etwas wie schwarzem Schimmel überzogen ist.\n");

        System.Console.Write("Auf dem Tor steht in rot: ");
        System.Console.WriteLine("\"KEHR UM!\"\n");
        System.Console.WriteLine("In der Hoffnung dass dies nur ein Traum ist und Sie sich \nalles vorstellen, gehen Sie durch das Tor");
        System.Console.WriteLine("Sie sehen ein helles Licht und zögern kurz...\n");
        System.Console.WriteLine("Sie entscheiden Sie sich ins Licht zu laufen");
        System.Console.WriteLine("Ein lauter Knall ertönt und ihre Ohren schmerzen und Sie befinden sich in einem Raum ohne Türen oder Fenster");
        System.Console.WriteLine("Vor Ihnen erscheint eine Art Hologram mit Wörtern und Sie beginnen es zu lesen..\n");
    }

    static void ZeigeKammer()
    {
        Console.WriteLine("Die erste Kammer des Dungeons ist düster und feucht. Sie können kaum etwas erkennen.");
        System.Console.WriteLine("Sie hören das Tropfen von Wasser und kleine, schleifende Schritte in der Dunkelheit.");
        Console.WriteLine("Es zieht ein kalter Luftzug durch die Kammer.");
    }

    static void ZeigeStatus(string name, string heldenklasse, int lebensPunkte, int staerke, int gold, bool imDungeon, int maximaleLebenspunkte)
    {
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Klasse: {heldenklasse}");
        Console.WriteLine($"Lebenspunkte: {lebensPunkte}/{maximaleLebenspunkte}");
        Console.WriteLine($"Stärke: {staerke}");
        Console.WriteLine($"Gold: {gold}");
        Console.WriteLine($"Im Dungeon: {imDungeon}");
    }

    static int Wuerfel(int seiten)
    {
        int ergebnis = Random.Shared.Next(1, seiten + 1);
        return ergebnis;
    }

    static int BerechneAngriffsBonus(int attribut)
    {
        int bonus = attribut / 3;
        return bonus;
    }

    static int AttributAuswuerfeln()
    {
        int sum = 0;
        int minWurf = 7;
        for (int i = 0; i < 4; i++)
        {
            int wurf = Wuerfel(6);
            if (wurf < minWurf)
            {
                minWurf = wurf;
            }
            System.Console.WriteLine($"Wurf {i + 1}: {wurf}");
            sum += wurf;
        }
        Console.WriteLine($"Summe der Würfe: {sum}");
        System.Console.WriteLine($"Kleinster Wurf: {minWurf}");
        sum -= minWurf;
        System.Console.WriteLine($"Ihr kleinster Wurf wurde abgezogen: {sum}");

        return sum;
    }
}
