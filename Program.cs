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

        System.Console.WriteLine("> DIE VERLASSENE KRYPTA <");
        System.Console.WriteLine("-------------------------");
        //Prolog und Vorgeschichte zur Seuchenausbreitung
        System.Console.WriteLine("Sie sind einer der letzten tausend Überlebenden auf der Welt.");
        System.Console.WriteLine("Eine Seuche ist ausgebrochen und hat ihre ganze Familie umgebracht.\n Sie waren schlau genug und vorbereitet und haben in ihrem Bunker mit Konserven und einem Radio gewartet.");
        System.Console.WriteLine("Es sind Monate vergangen bis eine Nachricht im Radio auftauchte und Sie den Anweisungen im Radio folgten\num ein mögliches Gegenmittel zu finden.");
        Console.WriteLine("Sie stehen vor einem verwitterten Steintor, welches mit etwas wie schwarzem Schimmel überzogen ist.\n");

        System.Console.Write("Auf dem Tor steht in rot: ");
        System.Console.WriteLine("\"KEHR UM!\"\n");
        System.Console.WriteLine("In der Hoffnung dort ein Heilmittel zu finden, gehen Sie durch das Tor");
        System.Console.WriteLine("Sie sehen ein helles Licht und zögern kurz...");
        System.Console.WriteLine("Da sie sowieso nichts zu verlieren haben und endlich etwas sinnvolles für die Menschheit machen wollen\n entscheiden Sie sich ins Licht zu laufen");
        System.Console.WriteLine("Ein lauter Knall ertönt und ihre Ohren schmerzen und Sie befinden sich in einem Raum ohne Türen oder Fenster");
        System.Console.WriteLine("Vor Ihnen erscheint eine Art Hologram mit Wörtern und Sie beginnen es zu lesen..\n");
        System.Console.WriteLine("--- AKTUELLER ZUSTAND ---");
        System.Console.WriteLine($"Lebenspunkte: {lebenspunkte}");
        System.Console.WriteLine($"Gold: {gold}");
        System.Console.WriteLine($"Im Dungeon: {imDungeon}");
        System.Console.WriteLine($"Maximallebenspunkte: {maximaleLebenspunkte}\n");
        System.Console.WriteLine("Sie sind verwirrt und probieren das Hologram anzufassen und es erscheint ein neuer Text mit einer Aufforderung\n");
        System.Console.Write("Wie soll Ihr Held heißen?: ");
        string name = Console.ReadLine() ?? "Held";
        if (string.IsNullOrEmpty(name))
        {
            name = "Unbekannter";
        }
        else {name = name.Trim();}
        System.Console.WriteLine($"Guten Tag {name}. Sie besitzen {lebenspunkte} Lebenspunkte und {gold} Gold.\n");
        System.Console.WriteLine("Drei bunte Kristalle reißen sich aus dem Boden und schweben vor ihrem Gesicht, auf den Steinen steht jeweils ein anderes Wort\n");
        System.Console.WriteLine("Wähle aus:\n1 = Nahkämpfer, 2 = Fernkämpfer, 3= Magier");
        
        string klasse = Console.ReadLine() ?? "1";
        int klassenwahl = int.Parse(klasse);
        //Kurze Info bevor man auswählt als Addon?
        if(klassenwahl == 1)
        {
            isNahkampfer = true;
        }
        else if (klassenwahl == 2)
        {
            isFernkampfer = true;
        }
        else if (klassenwahl == 3)
        {
            isMagier = true;
        }


        if (isNahkampfer || isFernkampfer || isMagier)
        {
            klassenAuswahlErfolgt = true;
        }
        else if (!isNahkampfer || !isFernkampfer || !isMagier)
        {
            klassenAuswahlErfolgt = false;
        }

        string klassenname = "";

        if(isNahkampfer)
        {
            klassenname = "Nahkämpfer";
            System.Console.WriteLine("Die bunten Kristalle vibrieren laut und verpuffen,\n es erscheint ein neues Hologram");
            System.Console.WriteLine($"Dein Held {name} gehört der Klasse Nahkämpfer an!");
        }
        else if(isFernkampfer)
        {
            klassenname = "Fernkämpfer";
            System.Console.WriteLine("Die bunten Kristalle vibrieren laut und verpuffen,\n es erscheint ein neues Hologram");
            System.Console.WriteLine($"Dein Held {name} gehört der Klasse Fernkämpfer an!");
        }
        else if(isMagier)
        {
            klassenname = "Magier";
            System.Console.WriteLine("Die bunten Kristalle vibrieren laut und verpuffen,\n es erscheint ein neues Hologram");
            System.Console.WriteLine($"Dein Held {name} gehört der Klasse Magier an!");
        }
        else
        {
            klassenname = "Abenteuerer";
            System.Console.WriteLine("Die bunten Kristalle vibrieren laut und verpuffen,\n es erscheint ein neues Hologram");
            System.Console.WriteLine($"Klasse ungültig! Dein Held {name} wird der Klasse Abenteurer zugeordnet!");
        }

        System.Console.WriteLine("Sie würfeln mit 4 W6 Würfeln.");
        int wurf1 = Random.Shared.Next(1,7);
        int wurf2 = Random.Shared.Next(1,7);
        int wurf3 = Random.Shared.Next(1,7);
        int wurf4 = Random.Shared.Next(1,7);
        System.Console.WriteLine("Ihr niedrigster Wurf wurde entfernt.");

        int niedrigsterWurf = Math.Min(
            Math.Min(wurf1, wurf2), 
            Math.Min(wurf3, wurf4)
        );

        int staerke = wurf1+wurf2+wurf3+wurf4-niedrigsterWurf;
        if (staerke <= 10)
        {
            System.Console.WriteLine($"Sie erhalten zusätzliche Stärke von {staerke}, ziemlich schwach!");
        }
        else
        {
            System.Console.WriteLine($"Sie erhalten zusätzliche Stärke von {staerke}, gut gemacht!");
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
                w20 = Random.Shared.Next(1, 21);
                Console.WriteLine($"W20: {w20}\n");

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
                w20 = Random.Shared.Next(1, 21);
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
                w20 = Random.Shared.Next(1, 21);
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
                    char erstesZeichen = schluesselwort[0];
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
            System.Console.WriteLine($"Ihr {klassenname} {name} besitzt: \n{staerke} Stärke, {lebenspunkte} Lebenspunkte, {gold} Gold und ist im Dungeon: {imDungeon}\n ");
            System.Console.Write($"Eine Katze läuft an Ihnen vorbei. Sie sind verwundert als sie anfängt zu sprechen\nSie bietet einen Heiltrank als Kostprobe an\nDie Katze fragt wie stark der Heiltrank sein soll: ");
            int heilung = int.Parse(Console.ReadLine());
            lebenspunkte = Math.Clamp(lebenspunkte + heilung, 0, maximaleLebenspunkte);
            System.Console.WriteLine($"Lebenspunkte: {lebenspunkte}\nLebenspunkte(Prozent):{(double)lebenspunkte/maximaleLebenspunkte * 100}");
        }                
    }
}
