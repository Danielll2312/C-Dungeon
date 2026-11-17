# Differenzierte Aufgaben – Kapitel 1: Die verlassene Krypta

> Tipp: Vorschau in VS Code mit `Strg+Shift+V` (Mac: `Cmd+Shift+V`) oder nebeneinander mit `Strg+K V`.
> Erledigte Teilaufgaben abhaken: `[ ]` → `[x]`

---

## 🕯️ Quest 1.1 – Das gebrochene Zeichen

- [ ] Legen Sie die klassische Struktur mit der Klasse Program und der Methode Main() an.
- [ ] Geben Sie in Main() den Titel DIE VERLASSENE KRYPTA aus.

```text
DIE VERLASSENE KRYPTA
```

- [ ] Entfernen Sie kurz ein Semikolon, lesen Sie die Fehlermeldung und stellen Sie den lauffähigen Code wieder her.

---

## 📜 Quest 1.2 – Spuren im Nebel

- [ ] Ergänzen Sie unter dem Titel DIE VERLASSENE KRYPTA eine Trennlinie

```text
======================
```

- [ ] und zwei sehr kurze Prolog-Zeilen eigener Vorgeschichte, beispielsweise

```text
Seit hundert Jahren ist das Tor verschlossen
Keine Bewohner des Dorfes wagen sich in seine Nähe.
```

---

## 📜 Quest 1.3 – Die Warnung erwacht

- [ ] Ergänzen Sie den Prolog um zwei weitere Zeilen, wobei Sie nur einmal `Console.WriteLine();` verwenden dürfen (Tipp: Nutzen Sie hierfür den Zeilenumbruch als Escape-Sequenz)
- [ ] Ergänzen Sie das Programm durch die Ausgabe von

```text
Auf dem Tor steht: "Kehr um!"
```

  Stellen Sie mithilfe der Escape-Sequenz sicher, dass "Kehr um!" tatsächlich mit Hochkomma ausgegeben wird.

- [ ] Setzen Sie über den Prolog einen sinnvollen Kommentar.

---

## 🩸 Quest 1.4 – Der Zustandsstein

- [ ] Ergänzen Sie unter Ihrem Prolog die Variablen `gold` (ganze Zahl) sowie `imDungeon` (boolescher Wert).
- [ ] Geben Sie anschließend unter der Überschrift Aktueller Zustand `lebensPunkte`, `gold` und `imDungeon` aus. Beispiel:

```text
--- Aktueller Zustand ---
Gold: 8
Im Dungeon: false
```

---

## 🩸 Quest 1.5 – Das unveränderliche Maß

- [ ] Ergänzen Sie die Konstante `const int maximaleLebensPunkte = 20;` und deklarieren Sie im Anschluss die Variable `lebensPunkte` (ganze Zahl).
- [ ] Initialisieren Sie `lebensPunkte` mit `maximaleLebensPunkte`.
- [ ] Geben Sie die `maximaleLebensPunkte` im Zustand aus:

```text
Maximale Lebenspunkte: 20
```

- [ ] Versuchen Sie kurz, die Konstante zu verändern, und entfernen Sie die fehlerhafte Zeile wieder.

---

## 🗣️ Quest 1.6 – Der Held antwortet

- [ ] Fordern Sie mithilfe von `string name = Console.ReadLine() ?? "";` den Spieler auf, dem Helden einen Namen zu geben.
- [ ] Geben Sie im Anschluss alle Daten des Helden zusammenhängend aus.
- [ ] Geben Sie die Länge des Heldennamens aus.

```text
Name des Helden: Horst
Horst steht mit 20 Lebenspunkten und 8 Gold vor der verlassenen Krypta.
Der Name hat 5 Zeichen.
```

---

## 🪨 Quest 1.7 – Die Kraftanzeige

- [ ] Setzen Sie `lebensPunkte` auf einen Wert, welcher kleiner als `maximaleLebensPunkte` ist.
- [ ] Berechnen Sie, unter Verwendung von explizitem Casting, aus `lebensPunkte` und `maximaleLebensPunkte` zuerst den Anteil als `double` und daraus die ganze Prozentzahl als `int`. Geben Sie die Prozentzahl aus. Beispiel:

```text
Verbleibende LP: 75 %
```

---

## 🪨 Quest 1.8 – Drei Runen im Stein

- [ ] Fordern Sie den Spieler auf, zwischen den Klassen 1 = Krieger, 2 = Schurke und 3 = Magier durch Drücken der entsprechenden Nummer zu wählen.
- [ ] Speichern Sie die Spieler-Eingabe zunächst als Text in der Variable `klassenEingabe`.
- [ ] Wandeln Sie `klassenEingabe` mit `int.Parse()` in einen ganzzahligen Wert um und speichern Sie diesen in einer Variable `klassenWahl`.

---

## Quest 1.9 – Die drei Klassenrunen

- [ ] Um festzustellen, welche Klasse der Spieler gewählt hat, legen Sie drei boolesche Variablen `istKrieger`, `istSchurke`, `istMagier` an. Initialisieren Sie die drei Variablen, indem Sie die Spielerauswahl aus `klassenWahl` mit dem jeweiligen numerischen Wert vergleichen (1 für Krieger, 2 für Schurke und 3 für Magier).
- [ ] Geben Sie die drei Runenzustände aus und testen Sie die Auswahl 2.

```text
Kriegerrune: false
Schurkenrune: true
Magierrune: false
```

---

## Quest 1.10 – Das Siegel erkennt die Wahl

- [ ] Erzeugen Sie einen `bool bekannteKlassenWahl`. Prüfen Sie mithilfe des `||`-Operators, ob eine der Klassen Krieger, Schurke oder Magier ausgewählt wurde, und speichern Sie das Ergebnis in `bekannteKlassenWahl`.
- [ ] Erzeugen Sie mit `!` den umgekehrten Wahrheitswert für eine unbekannte Wahl und speichern Sie diesen in einer Variable `unbekannteKlassenWahl`.

---

## 🛡️ Quest 1.11 – Das Zeichen der Klasse

- [ ] Deklarieren Sie eine Stringvariable `heldenKlasse`.
- [ ] Prüfen Sie mit `if`, `else if` und `else`, welche Klasse gewählt wurde, und speichern Sie die entsprechende Bezeichnung in `heldenKlasse`. Wenn `unbekannteKlassenWahl` wahr ist, soll `heldenKlasse` den Wert `"Abenteurer"` zugewiesen bekommen.
- [ ] Formulieren Sie eine kurze Ausgabe mit Name und Klasse.

```text
Horst betritt den Pfad als Schurke.
```

---

## 🎲 Quest 1.12 – Vier Knochen, drei bleiben

- [ ] Implementieren Sie vier `int`-Variablen (`wurf1`, `wurf2`, `wurf3` und `wurf4`), welche jeweils das Ergebnis eines W6 (Zufallszahl zwischen 1 und 6) speichern.
- [ ] Bestimmen Sie mit `Math.Min()` den niedrigsten der vier Würfe.
- [ ] Ziehen Sie ihn einmal von der Summe der Würfe ab und speichern Sie das Ergebnis in der Variablen `staerke`.
- [ ] Geben Sie alle Würfe, den gestrichenen Wurf und die Stärke aus.

```text
Würfe: 5, 2, 6, 3
Gestrichen: 2
Stärke: 14
```

---

## 🧿 Quest 1.13 – Ein Wurf zu früh

Übernehmen Sie den vorbereiteten Zugangsversuch in Ihre bisherige **Program.cs**. Der Block enthält bewusst einen logischen Fehler.

```csharp
Console.WriteLine("1 = Steintor");
Console.WriteLine("2 = Mauerspalt");
Console.WriteLine("3 = Runenpforte");
Console.Write("Zugang: ");

int zugang = int.Parse(Console.ReadLine() ?? "");

int w20 = Random.Shared.Next(1, 21);
Console.WriteLine($"W20: {w20}");
```

- [ ] Starten Sie den Block mit Zugang 1 und danach mit der nicht vorhandenen Auswahl 9.
- [ ] Benennen Sie die beiden Zeilen, die erst nach einer gültigen Auswahl ausgeführt werden dürften. Korrigiert wird der Block in Quest 1.14.

---

## 🧿 Quest 1.14 – Der richtige Pfad

- [ ] Speichern Sie in einer booleschen Variablen mit zwei Vergleichen, ob `zugang` zwischen 1 und (`&&`) 3 liegt. Nutzen Sie die Variable als Kopf einer if-else-Verzweigung.
- [ ] Wenn `zugang` einen ungültigen Wert hat, soll eine Fehlermeldung ausgegeben werden.

```text
Dieser Zugang existiert nicht.
```

- [ ] Anderenfalls soll mithilfe einer if-else if-else-Verzweigung geprüft werden, um welchen Zugang es sich handelt. Der benutzte Zugang soll durch eine entsprechende Ausgabe zurückgemeldet werden:

```text
Sie stemmen sich gegen das schwere Steintor.
```

oder

```text
Sie zwängen sich durch den Mauerspalt.
```

oder

```text
Sie entziffern die Zeichen der Runenpforte.
```

- [ ] Setzen Sie `imDungeon` im Zweig mit den gültigen Zugängen auf `true`.
- [ ] Verschieben Sie den `w20` vollständig in den Zweig mit den gültigen Zugängen.
- [ ] Speichern Sie bei jeder gültigen Wahl die Stärke mit `int zugangsBonus = staerke;` als Bonus.
- [ ] Geben Sie den `zugangsBonus` nach `w20` aus:

```text
W20: 15
Bonus: 14
```

---

## 🧿 Quest 1.15 – Das Urteil des W20

In dieser Aufgabe entscheidet sich, ob der Spieler den ersten Spielabschnitt erfolgreich absolviert hat oder nicht.

- [ ] Implementieren Sie im Dungeon (in der Verzweigung mit gültigen Zugängen) eine boolesche Variable `erfolg`.
- [ ] Hat der Spieler in `w20` eine 1 gewürfelt, ist `erfolg = false;`
- [ ] Hat der Spieler in `w20` eine 20 gewürfelt, ist `erfolg = true;`
- [ ] In allen anderen Fällen entscheidet das `gesamtErgebnis` über `erfolg`. Das `gesamtErgebnis` ist die Summe von `w20` und dem `zugangsBonus`. Ist `gesamtErgebnis` größer oder gleich 24, dann ist `erfolg` ebenfalls `true`.
- [ ] Erweitern Sie die Ausgabe von `w20` und `zugangsBonus` um die Ausgabe von `gesamtErgebnis` und `erfolg`:

```text
W20: 15
Bonus: 14
Gesamtergebnis: 29
Erfolg: true
```

- [ ] Geben Sie den Ausgang des Spielabschnitts aus. Bei einem Misserfolg verliert der Spieler 3 Lebenspunkte. Bei einem Erfolg soll dem Spieler

```text
Die Probe gelingt. Der Zugang zur Krypta öffnet sich.
```

  angezeigt werden.

- [ ] Geben Sie am Programmende Name, Klasse, Stärke, Lebenspunkte, Gold und imDungeon aus.

```text
--- Endstand ---
Name: Horst
Klasse: Schurke
Stärke: 14
Lebenspunkte: 15/20
Gold: 8
Im Dungeon: true
```

---

## Quest 1.16 – Das erste Flüstern

- [ ] Setzen Sie vor die Abschlussausgabe einen Block `if(imDungeon)`.
- [ ] Initialisieren Sie in dem if-Block einen `string` mit einem Schlüsselwort Ihrer Wahl (z. B. `"Krone"`).
- [ ] Lassen Sie vom Spieler eine Inschrift eingeben und prüfen Sie, ob Schlüsselwort und Inschrift gleich sind (wenn ja: `"Die Rune beginnt zu leuchten."`, anderenfalls: `"Die Rune bleibt dunkel"`).

```text
Inschrift: Krone
Die Rune beginnt zu leuchten.
```

---

## 🕸️ Quest 1.17 – Die Inschrift entziffern

- [ ] Verändern Sie den `if(imDungeon)`-Block aus der vorhergehenden Quest. Dieses Mal müssen Inschrift und Schlüsselwort nicht gleich sein, sondern das Schlüsselwort lediglich in der Inschrift enthalten sein. Bereinigen Sie hierfür die Inschrift mit `Trim()` und suchen Sie mit `Contains()` nach dem gewählten Schlüsselwort.
- [ ] Geben Sie die Inschrift als Runenruf in Großbuchstaben (`ToUpper()`) aus.

```text
Inschrift: ich habe die Krone!
Die Rune beginnt zu leuchten.
Die Rune ruft: ICHHABEDIEKRONE!
```

---

## 🕸️ Quest 1.18 – Die sichere Deutung

- [ ] Sichern Sie den `if(imDungeon)`-Block ab, indem Sie mit `string.IsNullOrWhiteSpace()` prüfen, ob die Nutzereingabe (die Inschrift) leer ist. Ist die Inschrift leer, wird der if-Block nicht fortgesetzt, sondern eine Fehlermeldung ausgegeben.
- [ ] Bei gültiger Inschrift soll zusätzlich zu den bisherigen Anweisungen der erste Buchstabe der Inschrift ausgegeben werden:

```text
Inschrift: ich habe die Krone!
Erstes Zeichen: i
Die Rune beginnt zu leuchten.
Die Rune ruft: ICHHABEDIEKRONE!
```

- [ ] Ersetzen Sie einen leeren Namen direkt nach der Eingabe durch `Namenlos`; entfernen Sie sonst äußere Leerzeichen mit `Trim()`.

---

## Quest 1.19 – Der Anteil des Lichts

Gegeben ist folgender Anweisungsblock:

```csharp
int lebensPunkte = 18;
const int maximaleLebensPunkte = 20;
int heilung = 7;

int ungepruefteLebensPunkte = lebensPunkte + heilung;
```

- [ ] Berechnen Sie, unter Verwendung von Casting, `ungepruefterLebensAnteil` als Quotient von `ungepruefteLebensPunkte` und `maximaleLebensPunkte`.
- [ ] Lassen Sie sich `ungepruefteLebensPunkte` in Prozent ausgeben und erklären Sie den vorläufigen Wert 125 %.

```text
Lebensenergie: 125%
```

---

## 🏺 Quest 1.20 – Das gebändigte Lebenslicht

Fügen Sie den Code aus der vorhergehenden Quest in den `if(imDungeon)`-Block ein (achten Sie dabei darauf, `lebensPunkte` und `maximaleLebensPunkte` rauszuschmeißen, da diese sonst doppelt deklariert sind) und verändern Sie diesen wie folgt:

- [ ] Der Spieler soll durch Eingabe entscheiden können, wie stark der Trank ist (welchen Wert `heilung` hat).
- [ ] Statt `ungepruefteLebensPunkte` weiter zu verwenden, soll diesmal sichergestellt werden, dass wirklich nicht mehr als 100 % Lebensanteil erreicht werden kann.
- [ ] Begrenzen Sie hier Lebenspunkte plus Heilung mit `Math.Clamp()` auf 0 bis `maximaleLebensPunkte`.
- [ ] Berechnen Sie den Prozentwert aus dem gültigen Wert und geben Sie beides aus.

```text
Stärke des Heiltranks: 3
Lebensenergie: 90%
```
