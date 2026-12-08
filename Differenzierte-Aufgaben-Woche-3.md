# Alternative Aufgaben für Woche 3

*C# Grundlagen · OSZ IMT*

Sie entwickeln während der gesamten Woche genau dasselbe Projekt weiter. Beginnen Sie mit einer Kopie Ihres lauffähigen Woche-2-Projekts. Jede Aufgabe nennt den Ausgangspunkt, die konkrete Änderung, einen Test und den verbindlichen Endzustand. Alte Blöcke werden ersetzt und nicht zusätzlich stehen gelassen.

**Differenzierung:** Alle bearbeiten denselben Pflichtweg. Nutzen Sie die abrufbaren Hilfen nur bei Bedarf. Freiwillige Erweiterungen beginnen erst nach dem jeweiligen Pflichtziel und sind keine Voraussetzung für Prüfungen oder Abgabe.

| **Arbeitsregel** | **Bedeutung** |
| --- | --- |
| Ein Projektstand | Keine neuen Übungsprojekte zwischen den Aufgaben anlegen. |
| Ersetzen | Alte Parallelarrays, Würfelmethoden oder Kampfblöcke nach erfolgreichem Ersatz entfernen. |
| Testcode | Kurz ausführen, Ergebnis prüfen und vor der nächsten Aufgabe wieder entfernen. |
| Keine Doppelwerte | Jeder Zustand besitzt am Ende genau eine zuständige Klasse. |
| Sicherung | Vor größeren Umbauten eine lauffähige Kopie anlegen. |

## 3.0 Den Woche-2-Stand sichern

**Ausgangspunkt:** Ihr Kryptaspiel aus Woche 2 startet und beendet einen Kampf.

**Arbeitsauftrag:**

1. Legen Sie eine Kopie des Projekts unter einem neuen Namen für Woche 3 an.
2. `Starten` Sie die Kopie einmal unverändert und prüfen Sie, ob ein Kampf endet.
3. Entfernen Sie nur auskommentierte Fehlversuche und bereits erledigten Testcode.
4. Behalten Sie die laufende Version als Rückfallebene.

**Prüfen:** Notieren Sie die fünf zentralen Gegnerwerte aus dem bisherigen Parallelarray: Name, LP, Rüstung, Angriffsbonus und Schadenswürfel.

**Fertig, wenn:** die Woche-3-Kopie lauffähig ist und die Ausgangswerte bekannt sind.

**Kursbezug:** Übergang aus Kapitel 2; Vorbereitung für Kapitel 3.1.

## 3.1 Zwei Wächter als Objekte

**Ausgangspunkt:** Gegnerdaten liegen noch in einzelnen Variablen oder Parallelarrays.

**Arbeitsauftrag:**

1. Legen Sie `Gegner.cs` mit der Klasse `public class Gegner` an.
2. Ergänzen Sie zunächst die öffentlichen Felder Name und `Lebenspunkte` mit sinnvollen Startwerten.
3. Ergänzen Sie `public void ErhalteSchaden(int schaden)` und begrenzen Sie die LP mit Math.Max bei 0.
4. Erzeugen Sie in `Main` einen Goblin und ein Skelett mit zwei getrennten `new Gegner()`-Aufrufen.
5. Benennen Sie beide und fügen Sie nur dem Skelett 5 Schaden zu.
6. Geben Sie Name und LP beider Objekte beschriftet aus.

**Prüfen:** Der Goblin behält 10 LP; nur das Skelett verliert 5 LP.

**Fertig, wenn:** zwei unabhängige Objekte existieren und der Punktoperator für Feld und Methode verwendet wird.

**Abrufbare Hilfe:** Bauplan: `Gegner g = new Gegner();` erzeugt genau ein Objekt. Für zwei unabhängige Wächter wird `new` zweimal benötigt.

**Freiwillig nach dem Pflichtziel:** Erzeugen Sie einen dritten Gegner und erklären Sie in einem Satz Klasse, Objekt und Member.

**Kursbezug:** Kapitel 3.1, Quest 3.1.

## 3.2 Lebenspunkte kapseln

**Ausgangspunkt:** Gegner besitzt noch öffentliche Felder.

**Arbeitsauftrag:**

1. Ersetzen Sie Name vorläufig durch `public string Name { get; set; }`.
2. Ersetzen Sie `Lebenspunkte` durch `public int Lebenspunkte { get; private set; } = 10;`.
3. Ergänzen Sie `Ruestungswert`, `AngriffsBonus` und `SchadensWuerfel` zunächst als automatische Properties mit get und set.
4. Ändern Sie `ErhalteSchaden` so, dass nur positive Werte wirken und LP nie negativ werden.
5. Versuchen Sie kurz `goblin.Lebenspunkte = 50;`, lesen Sie den Compilerhinweis und entfernen Sie die Zeile wieder.

**Prüfen:** `ErhalteSchaden(4)`, `ErhalteSchaden(100)` und `ErhalteSchaden(-3)` nacheinander ausführen und die LP nach jedem Aufruf ausgeben.

**Fertig, wenn:** alle Kampfwerte lesbar sind, nur Gegner seine LP setzen darf und das Projekt wieder kompiliert.

**Abrufbare Hilfe:** `private set` schützt nur das Setzen von außen; innerhalb der Klasse darf `ErhalteSchaden` die Property weiterhin ändern.

**Kursbezug:** Kapitel 3.2, Quest 3.2.

## 3.3 Vollständige Gegner erzeugen

**Ausgangspunkt:** Gegnerwerte werden nach `new Gegner()` noch einzeln gesetzt.

**Arbeitsauftrag:**

1. Schreiben Sie den Konstruktor `public` `Gegner(string name, int lebensPunkte, int ruestungswert, int angriffsBonus, int schadensWuerfel)`.
2. Setzen Sie darin alle fünf Properties.
3. Sichern Sie einen leeren Namen als „Unbekannter Gegner“ und Start-LP mit `Math.Max(1, lebensPunkte)` ab.
4. Entfernen Sie die öffentlichen Setter von Name und den drei übrigen Kampfwerten.
5. Ersetzen Sie die alten Erzeugungs- und Zuweisungszeilen durch zwei vollständige Konstruktoraufrufe.

**Prüfen:** Erzeugen Sie testweise einen Gegner mit leerem Namen und −5 LP; erwartet werden „Unbekannter Gegner“ und 1 LP. Entfernen Sie dieses Testobjekt danach.

**Fertig, wenn:** Goblin und Skelett direkt nach `new` vollständig und gültig sind und keine nachträglichen Einzelzuweisungen benötigen.

**Abrufbare Hilfe:** Ein Konstruktor heißt wie die Klasse und hat keinen Rückgabetyp. `public void Gegner(...)` wäre eine normale Methode.

**Freiwillig nach dem Pflichtziel:** Benennen Sie einen Parameter kurz wie die Property und testen Sie die Unterscheidung mit `this`.

**Kursbezug:** Kapitel 3.3, Quest 3.3.

## Prüfungsstopp 1 – Die Baupläne der Wächter

Beginnen Sie die Prüfung erst, wenn Sie Klasse, Objekt, Member, Property, Kapselung, Konstruktor und `this` ohne Projekt erklären können. Während der Prüfung gelten die im Kurs genannten Regeln ohne Hilfsmittel.

## 3.4 Die öffentliche Schnittstelle festlegen

**Ausgangspunkt:** Der Konstruktor stellt gültige Gegner her; `Lebenspunkte` sind geschützt.

**Arbeitsauftrag:**

1. Markieren Sie nur die Member `public`, die Spiel später wirklich verwenden muss.
2. Erstellen Sie `private void BegrenzeLebenspunkte()` und rufen Sie die Methode nach einer LP-Änderung in `ErhalteSchaden` auf.
3. Ergänzen Sie `public bool IstBesiegt()`, das bei 0 LP `true` zurückgibt.
4. Versuchen Sie kurz, `BegrenzeLebenspunkte` aus `Main` aufzurufen, und entfernen Sie den ungültigen Aufruf danach.

**Prüfen:** `ErhalteSchaden` bis 0 ausführen und `IstBesiegt()` beschriftet ausgeben.

**Fertig, wenn:** die öffentliche Schnittstelle klein ist und interne Hilfen von außen nicht erreichbar sind.

**Abrufbare Hilfe:** `Program` benötigt Properties zum Lesen sowie `ErhalteSchaden`, `IstBesiegt` und später `WuerfleSchaden`. Die Begrenzung ist ein internes Detail.

**Kursbezug:** Kapitel 3.5, Quest 3.4.

## 3.5 Würfellogik an einen Ort verschieben

**Ausgangspunkt:** Die Würfelmethoden stehen noch in `Program`; Gegner kennt seinen Schadenswürfel.

**Arbeitsauftrag:**

1. Legen Sie `Wuerfel.cs` mit `public static class Wuerfel` an.
2. Verschieben Sie `Wuerfeln`, W20 und `AttributAuswuerfeln` aus `Program` in diese Klasse.
3. Ersetzen Sie jeden alten Aufruf durch einen Aufruf über `Wuerfel`.
4. Ergänzen Sie in Gegner `public int WuerfleSchaden()`, das `Wuerfel.Wuerfeln(SchadensWuerfel)` zurückgibt.
5. Entfernen Sie die alten Würfelmethoden aus `Program`.

**Prüfen:** Je drei W20-Werte und Schadenswerte eines W4- sowie eines W6-Gegners ausgeben; alle Ergebnisse müssen in den passenden Bereichen liegen.

**Fertig, wenn:** jede Zufallszahl über `Wuerfel` entsteht und jeder Gegner seinen eigenen Schadenswürfel verwendet.

**Abrufbare Hilfe:** Statisch: `Wuerfel.W20()`. Instanzabhängig: `gegner.WuerfleSchaden()`.

**Kursbezug:** Kapitel 3.6, Quest 3.5.

## 3.6 Wertkopie und Referenzkopie beobachten

**Ausgangspunkt:** Gegner ist ein Referenztyp; die Kampfmethode soll später Objekte erhalten.

**Arbeitsauftrag:**

1. Kopieren Sie eine `int`-Variable, ändern Sie nur die Kopie und geben Sie beide Zahlen aus.
2. Erzeugen Sie einen Gegner, weisen Sie ihn zwei Gegner-Variablen zu und verursachen Sie über die zweite Variable Schaden.
3. Geben Sie die LP danach über beide Variablen aus.
4. Erzeugen Sie anschließend mit einem zweiten `new Gegner(...)` ein unabhängiges Objekt und wiederholen Sie die Änderung.
5. Testen Sie kurz `Gegner? gegnerImRaum = null;` mit einer Prüfung vor dem Memberzugriff und entfernen Sie den Versuch danach.

**Prüfen:** Beschriften Sie die Ausgaben mit „Wertkopie“, „gleiche Referenz“ und „zwei Objekte“.

**Fertig, wenn:** Sie an den Ausgaben erklären können, was bei Werttyp und Klassenvariable kopiert wurde.

**Abrufbare Hilfe:** `Gegner zweiter = erster;` enthält keinen `new`-Aufruf und erzeugt daher kein zweites Objekt.

**Freiwillig nach dem Pflichtziel:** Prüfen Sie die drei Referenzen zusätzlich mit `object.ReferenceEquals`.

**Kursbezug:** Kapitel 3.7, Quest 3.6; `null`-Kurzprobe.

## Prüfungsstopp 2 – Der Spiegel der Instanzen

Beginnen Sie die Prüfung erst, wenn Sie `public`, `private`, Instanzmember, statische Member, Wertkopie, Referenzkopie und `null` ohne Projekt unterscheiden können.

## 3.7 Das Projekt ordnen

**Ausgangspunkt:** `Program.cs`, `Gegner.cs` und `Wuerfel.cs` existieren; die Begriffe `namespace` und `using` wurden noch nicht vereinheitlicht.

**Arbeitsauftrag:**

1. Prüfen Sie, dass jede vorhandene Klasse in der passend benannten Datei liegt.
2. Ergänzen Sie in allen Dateien einheitlich `namespace KryptaSpiel;`.
3. Verwenden Sie bei Bedarf `using System;`; importieren Sie keine eigenen Dateien.
4. Vergleichen Sie testweise `Console.WriteLine(...)` und `System.Console.WriteLine(...)` und behalten Sie danach die einheitliche kurze Form.

**Prüfen:** Das gesamte Projekt übersetzen und starten, nicht einzelne .cs-Dateien isoliert.

**Fertig, wenn:** alle Dateien denselben Namespace verwenden und die bekannten Klassen weiterhin zusammenarbeiten.

**Abrufbare Hilfe:** `namespace` ordnet eigene Typnamen. `using` verkürzt Typnamen aus einem Namespace. Alle Projektdateien werden gemeinsam übersetzt.

**Kursbezug:** Kapitel 3.9, Quest 3.7.

## 3.8 Den Helden in Spieler.cs bündeln

**Ausgangspunkt:** Name, Heldenklasse, drei Attribute und LP liegen noch als lose Variablen in `Program`.

**Arbeitsauftrag:**

1. Legen Sie `Spieler.cs` mit den Properties Name, `HeldenKlasse`, `Staerke`, Geschicklichkeit, Intelligenz, `MaximaleLebenspunkte` und `Lebenspunkte` an.
2. Schreiben Sie den Konstruktor für Name, Klasse und drei Attribute. Setzen Sie maximale und aktuelle LP auf 20.
3. Schützen Sie `Lebenspunkte` mit `private set`.
4. Ergänzen Sie `ErhalteSchaden`, `Heile`, `IstBesiegt` und `ZeigeStatus`. Negative Schadens- und Heilwerte haben keine Wirkung.
5. Ergänzen Sie `AngriffsBonus`, `Ruestungswert` und `WuerfleSchaden` nach den bekannten Formeln.
6. Erzeugen Sie für einen vorläufigen Test je einen Krieger, Schurken und Magier.

**Prüfen:** Hoher Schaden endet bei 0, hohe Heilung bei 20. Krieger nutzt Stärke, Schurke Geschicklichkeit, Magier Intelligenz; Rüstung ist `10 + Geschicklichkeit / 6`.

**Fertig, wenn:** der Spieler seinen Zustand und sämtliche eigenen Kampfwerte selbst schützt beziehungsweise berechnet.

**Abrufbare Hilfe:** Methodenköpfe: `public int AngriffsBonus()`, `public int Ruestungswert()`, `public int WuerfleSchaden()`.

**Kursbezug:** Kapitel 3.10, Quests 3.8–3.10.

## 3.9 Den vollständigen Objektkampf schreiben

**Ausgangspunkt:** Spieler und Gegner besitzen Zustand, Bonus, Rüstung, Schaden und `IstBesiegt`.

**Arbeitsauftrag:**

1. Legen Sie `Spiel.cs` und darin die Klasse Spiel an.
2. Erstellen Sie `private bool Trifft(int w20, int bonus, int ruestung)` mit natürlicher 1, natürlicher 20 und dem Vergleich `w20 + bonus >= ruestung`.
3. Erstellen Sie `private void Kaempfe(Spieler spieler, Gegner gegner)`.
4. Wiederholen Sie Runden, solange beide Objekte leben.
5. Lassen Sie zuerst den Spieler mit W20, eigenem Bonus und eigenem Schaden angreifen.
6. Prüfen Sie direkt danach `gegner.IstBesiegt()` und beenden Sie in diesem Fall die Schleife.
7. Lassen Sie andernfalls den Gegner gegen den Rüstungswert des Spielers angreifen.
8. Geben Sie nach jeder vollständigen Runde beide LP-Stände aus.

**Prüfen:** Setzen Sie nur den jeweiligen W20-Wurf vorübergehend fest: 1 verfehlt trotz hohem Bonus, 20 trifft trotz hoher Rüstung, Gleichstand trifft. Prüfen Sie außerdem einen tödlichen Spielerangriff ohne Gegenangriff.

**Fertig, wenn:** der Kampf mit Sieg oder Niederlage endet, beide Angriffe dieselben Trefferregeln nutzen und ein besiegter Gegner nicht mehr angreift.

**Abrufbare Hilfe:** Gerüst der Schleife: `while (!spieler.IstBesiegt() && !gegner.IstBesiegt())`. Nach dem Spielerangriff folgt die Gegnerprüfung vor jedem Gegenangriff.

**Kursbezug:** Kapitel 3.10, Quests 3.11–3.12.

## 3.10 Spiel koordinieren und Program verkleinern

**Ausgangspunkt:** Der Objektkampf funktioniert mit testweise erzeugten Objekten.

**Arbeitsauftrag:**

1. Ergänzen Sie in Spiel die Methoden `Starten`, `ErstelleSpieler` und die bekannte robuste Methode `LiesZahl`.
2. Würfeln Sie in `ErstelleSpieler` drei Attribute mit `Wuerfel.AttributAuswuerfeln`.
3. Lesen Sie die Klassenwahl 1 bis 3 und erhöhen Sie genau einmal das passende Attribut um 1.
4. Erzeugen und geben Sie das vollständige Spielerobjekt zurück.
5. Erzeugen Sie in `Starten` einen Gegner, starten Sie `Kaempfe` und geben Sie danach Sieg oder Niederlage aus.
6. Vereinfachen Sie `Program.Main` auf `new Spiel()` und `spiel.Starten()`.
7. Entfernen Sie alte Parallelarrays, doppelte Würfelmethoden und lose Kampfvariablen.
8. Führen Sie die sechs Pflichtläufe aus der Tabelle unten durch.

**Prüfen:** Krieger, Schurke und Magier sowie Schaden über 0, Heilung über 20, Sieg und Niederlage testen.

**Fertig, wenn:** `Program` nur noch das Spiel startet und der vollständige Ablauf über fünf passend benannte Dateien funktioniert.

**Abrufbare Hilfe:** Endstruktur: `Program.cs`, `Spiel.cs`, `Spieler.cs`, `Gegner.cs`, `Wuerfel.cs`; überall derselbe Namespace.

**Kursbezug:** Kapitel 3.10, Quests 3.13–3.14; Kapitel 3.14.

| **Lauf** | **Eingriff** | **Erwartung** |
| --- | --- | --- |
| 1 | Zwei Gegner; nur einen verletzen | Zweiter bleibt unverändert. |
| 2 | Schaden über vorhandene LP | LP enden bei 0. |
| 3 | Heilung über das Maximum | LP enden beim Maximum. |
| 4 | Alle drei Klassen | Passendes Attribut bestimmt Angriff. |
| 5 | Kampf bis Sieg | Kein letzter Gegnerangriff. |
| 6 | Kampf bis Niederlage | Kontrolliertes Ende. |

## Prüfungsstopp 3 und Abgabe

Vor „Das Siegel der Objekte“ erklären Sie ohne Vorlage, welche Klasse welchen Zustand schützt, warum `Wuerfel` statisch ist und welche Verantwortung Spiel besitzt. Für die Abgabe laden Sie `Program.cs`, `Spiel.cs`, `Spieler.cs`, `Gegner.cs` und `Wuerfel.cs` hoch; ersatzweise denselben Quelltext als TXT.

## Freiwillige Erweiterungen nach dem Pflichtweg

**A Konstruktorverkettung:** Ergänzen Sie `Gegner(string name) : this(name, 10, 11, 2, 4)` und prüfen Sie, dass die Initialisierung nur im vollständigen Konstruktor steht.

**B Referenzexperiment:** Schreiben Sie eine Methode, die am übergebenen Objekt Schaden verursacht, und eine zweite, die nur ihren lokalen Parameter auf ein neues Objekt setzt. Begründen Sie die unterschiedlichen Außenwirkungen.

**C Eigener Standardgegner:** Begründen Sie Name, LP, Rüstung, Bonus und Schadenswürfel. Jede Konstruktorvariante muss ein vollständiges gültiges Objekt erzeugen.

Diese Erweiterungen gehören nicht zur Pflichtabgabe und nicht zu den regulären Prüfungen. Verwenden Sie weiterhin nur Mittel aus Woche 1 bis 3.

## Vier abrufbare Hilfekarten

Diese letzte Seite kann getrennt ausgegeben werden. Geben Sie nur die Hilfekarte frei, die für den nächsten Arbeitsschritt benötigt wird.

| **Karte** | **Nur bei Bedarf öffnen** |
| --- | --- |
| H1 Konstruktor | `public` `Gegner(string name, int lebensPunkte, int ruestungswert, int angriffsBonus, int schadensWuerfel)` – innerhalb des Rumpfs jede Property genau einmal setzen. |
| H2 Spielergrenzen | Schaden: nur positiv, Untergrenze mit `Math.Max(0, ...)`. Heilung: nur positiv, Obergrenze mit `Math.Min(MaximaleLebenspunkte, ...)`. |
| H3 Treffer | Zuerst Sonderfälle W20 = 1 und W20 = 20 prüfen; erst danach die normale Summe mit `>=` vergleichen. |
| H4 Kampfreihenfolge | Spielerangriff → Gegner besiegt? → gegebenenfalls abbrechen → Gegnerangriff → beide LP ausgeben. |
