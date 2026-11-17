# Differenzierte Aufgaben Woche 2

## 🕯️ Quest 2.0 – Aus Echo wird Titel

> Im Treppenschacht antwortet eine Stimme nur, wenn Sie ihr einen Namen geben.

1.  Arbeiten Sie in einer Kopie Ihres Projekts aus Kapitel 1 weiter.

2.  Erstellen Sie außerhalb von Main() eine statische Methode ZeigeEcho(), die einen kurzen Satz aus der Krypta ausgibt.

3.  Rufen Sie ZeigeEcho() in Main() zweimal direkt hintereinander auf.

> **Selbstkontrolle:** Derselbe Satz erscheint zweimal, obwohl er nur einmal in der Methode steht. In der nächsten Quest wird dieser Versuch zu einem echten Baustein des Spiels.

## 🕯️ Quest 2.1 – Aus Echo wird Titel

1.  Benennen Sie ZeigeEcho() in ZeigeTitel() um.

2.  Verschieben Sie Titel und Vorgeschichte aus Main() in ZeigeTitel().

3.  Löschen Sie die ZeigeEcho()-Aufrufe aus der Main-Methode. Rufen Sie stattdessen ZeigeTitel() an dieser Stelle genau einmal auf.

> **Fertig, wenn…** Titel und Vorgeschichte unverändert erscheinen und in Main() nur noch der passende Aufruf steht.

## 🕯️ Quest 2.2 – Die Stimmen der Kammer

> Hinter dem Titel lösen sich weitere Stimmen aus dem Stein. Geben Sie auch diesem Teil einen verständlichen Namen.

1.  Erstellen Sie eine statische Methode ZeigeKammer(), welche zwei oder drei sehr kurze Zeilen zur ersten Kammer ausgibt. Mindestens ein Detail der Kammer wählen Sie selbst.

2.  Rufen Sie ZeigeKammer() direkt nach ZeigeTitel() in der Main-Methode auf.

3.  Geben Sie am Anfang der beiden Methoden kurz „ZeigeTitel startet“ beziehungsweise „ZeigeKammer“ startet aus. Prüfen Sie an der normalen Programmausgabe die Aufrufreihenfolge und entfernen Sie die beiden Kontrollausgaben danach wieder.

> **Fertig, wenn…** Titel und Kammerbeschreibung in derselben sinnvollen Reihenfolge erscheinen und die vorübergehenden Kontrollausgaben die Aufrufreihenfolge sichtbar gemacht haben.

## 🎲 Quest 2.3 – Der Status spricht

> Auf dem Runentisch erscheinen drei leere Felder. Ihre Methode soll sie mit den Daten der Spielfigur füllen.

1.  Erstellen Sie eine statische Methode  
    ZeigeStatus(string name, string heldenKlasse, int lebensPunkte).

2.  Geben Sie alle drei Parameter gut lesbar aus und rufen Sie die Methode mit den aktuellen Variablen aus Main() auf.

3.  Erweitern Sie ZeigeStatus so, dass alle Parameter aus dem Endstand (Kapitel 1) angezeigt werden.

4.  Ersetzen Sie die Ausgaben nach Endstands durch Aufruf von ZeigeStatus.

> **Fertig, wenn…** dieselbe Methode verschiedene Statuswerte anzeigen kann, ohne feste Heldendaten zu enthalten.

## 🎲 Quest 2.4 – Die Würfelrune

> Eine Rune verändert ihre Form je nach übergebener Seitenzahl.

1.  Erstellen Sie die statische Methode Wuerfeln(int seiten). Die Methode würfelt von 1 bis einschließlich seiten und gibt das Ergebnis mit return zurück.

2.  Ersetzen Sie in den W6- und W20-Würfeln aus Kapitel 1 die Aufrufe von Random.Shared.Next durch Aufrufe von Wuerfeln.

> **Fertig, wenn…** alle Ergebnisse mindestens 1 und höchstens so groß wie die übergebene Seitenzahl sind.

## 🎲 Quest 2.5 – Der Bonus im Stein

Die letzte Rune verwandelt ein Attribut in einen Wert, den der spätere Kampf verwenden kann.

1.  Erstellen Sie eine statische Methode BerechneAngriffsBonus(int attribut). Die Methode gibt ganzzahlig attribut / 3 zurück.

2.  Rufen Sie die Methode mit der vorhandenen Variable staerke aus Kapitel 1 auf, speichern Sie das Ergebnis in einer Variable angriffsBonus und geben Sie den Wert beschriftet aus.

**Fertig, wenn…** Status, Würfel und Bonus als drei getrennte Methoden funktionieren und der Angriffsbonus korrekt ausgegeben wird.

## 🦴 Quest 2.6 – Das vollständige Ritual

Die Inschrift verlangt ein Opfer: Der niedrigste der vier Würfe darf nicht in das Attribut eingehen. Die folgende Methode AttributAuswuerfeln() ersetzt die direkte Stärkeberechnung aus Kapitel 1 und kann für weitere Attribute erneut aufgerufen werden.

1.  Erstellen Sie die statische Methode AttributAuswuerfeln() mit einer for-Schleife, die genau vier W6 würfelt.

2.  Setzen Sie vor der Schleife int niedrigsterWurf = 7;. Dieser Startwert liegt sicher über jedem möglichen W6.

3.  Vergleichen Sie jeden Wurf in der Schleife mit niedrigsterWurf und merken Sie sich den kleineren Wert.

4.  Geben Sie den niedrigsten Wurf aus und liefern Sie summe - niedrigsterWurf zurück.

5.  Rufen Sie AttributAuswuerfeln() je einmal auf und speichern Sie die Rückgabewerte in staerke, geschicklichkeit und intelligenz.

6.  Entfernen Sie die bisherige direkte Stärkeberechnung aus Main(), damit die 4W6 Regel nur noch in der Methode steht.

7.  Geben Sie alle fertigen Attribute aus und testen Sie mehrere Programmläufe.

**Fertig, wenn…** alle drei Attribute aus demselben 4W6 Ritual entstehen und jeder Wert zwischen 3 und 18 liegt.

## 🗿 Quest 2.7 – Das vollständige Steinsiegel

Das gewählte Abbild verbindet Klasse, passendes Attribut und Angriff in einem vollständigen Siegel.

1.  Ersetzen Sie die bisherige Klassenwahl durch einen switch über klassenWahl.

2.  Ordnen Sie 1 dem Krieger, 2 dem Schurken und 3 dem Magier zu. Jeder Fall setzt zunächst nur heldenKlasse.

3.  Fangen Sie alle anderen Werte mit default als „Abenteurer“ ab und testen Sie mindestens 1 und 9.

4.  Erhöhen Sie im passenden case genau ein Attribut: Stärke für den Krieger, Geschicklichkeit für den Schurken und Intelligenz für den Magier.

5.  Berechnen Sie danach im selben case den Angriffsbonus mit BerechneAngriffsBonus(...) aus dem passenden Attribut.

6.  Behandeln Sie default kontrolliert: Die Klasse heißt „Abenteurer“, kein Attribut steigt und der Angriffsbonus bleibt 0.

7.  Geben Sie Klasse, alle drei Attribute und den Angriffsbonus nach dem switch aus.

8.  Testen Sie die Werte 1, 2, 3 und einen ungültigen Wert. Stellen Sie danach die normale Eingabe wieder her.

**Fertig, wenn…** jede gültige Klasse genau ihr passendes Attribut verstärkt und daraus angreift. Bei einem ungültigen Wert bleiben die Attribute unverändert und der Angriffsbonus ist 0.

## ⚰️ Quest 2.8 – Das Register der Wächter

Die Schrift läuft über alle Sarkophage. Lesen Sie das Register auf zwei Arten.

1.  Legen Sie ein string\[\] gegnerNamen mit mindestens drei passenden Wächtern der Krypta an.

2.  Geben Sie gegnerNamen.Length und anschließend das erste Element aus.

3.  Ergänzen Sie einen weiteren Namen in der Initialisierung und prüfen Sie, wie sich Length verändert.

4.  Geben Sie mit einer for-Schleife alle Wächter nummeriert aus. Die sichtbare Nummer beginnt bei 1, der Arrayindex weiterhin bei 0.

5.  Geben Sie dieselben Namen danach mit foreach noch einmal ohne Nummern aus.

6.  Vergleichen Sie beide Ausgaben: Anzahl, Namen und Reihenfolge müssen übereinstimmen.

**Fertig, wenn:** Beide Schleifen vollständig durch dasselbe Array laufen.

## ⚰️ Quest 2.9 – Ein Deckel bewegt sich

Einer der Namen glüht. Genau dieser Wächter soll später erwachen.

1.  Erzeugen Sie mit Random.Shared.Next(gegnerNamen.Length) einen garantiert gültigen Zufallsindex.

2.  Speichern Sie sowohl den Index als auch gegnerNamen\[index\] in Variablen für den späteren Kampf.

3.  Starten Sie das Programm mehrfach und prüfen Sie, dass nur vorhandene Namen gewählt werden.

**Fertig, wenn…** beide Schleifen vollständig durch dasselbe Array laufen.

## 🔒 Quest 2.10 – Der erlaubte Bereich

Das Schloss soll zunächst unterscheiden, ob überhaupt eine Zahl eingeritzt wurde.

1.  Lesen Sie testweise die Klassenwahl als Text ein und übergeben Sie ihn an int.TryParse(..., out int geleseneZahl).

2.  Geben Sie bei Erfolg die gelesene Zahl und bei Misserfolg eine verständliche Meldung aus.

3.  Testen Sie nacheinander 2, abc und eine leere Eingabe. Eine Wiederholung ist in dieser Quest noch nicht nötig.

Eine Zahl allein genügt dem Schloss nicht. Sie muss auch zu den drei Abbildern passen.

4.  Verbinden Sie den Erfolg von TryParse() mit einer Prüfung auf den Bereich 1 bis 3.

5.  Geben Sie getrennte Meldungen für „keine ganze Zahl“ und „Zahl außerhalb von 1 bis 3“ aus.

6.  Testen Sie einmalig 0, 4 und 2. Die Schleife folgt erst im nächsten Schritt.

**Fertig, wenn…** nur die 2 als gültige Auswahl erkannt wird und die anderen Fälle unterscheidbar bleiben.

## 🔒 Quest 2.11 – Das geduldige Zahlenschloss

Das Schloss weist falsche Versuche nun nicht nur ab: Es wartet, bis eine passende Rune gewählt wurde.

1.  Erstellen Sie die statische Methode LiesZahl(int minimum, int maximum)

2.  Wiederholen Sie die Eingabe in einer while-Schleife, solange die Eingabe außerhalb der Grenzen von minimum und maximum liegt.

3.  Verwenden Sie getrennte Fehlermeldungen; die Bereichsmeldung nennt das übergebene Minimum und Maximum.

4.  Ersetzen Sie die Eingaben für Heldenklasse und Zugang aus Kapitel 1 durch Aufrufe der Methode LiesZahl.

5.  Testen Sie für den Bereich 1 bis 3 nacheinander abc, leer, 0, 4 und 2.

**Fertig, wenn:** Die ersten vier Eingaben verständlich abgelehnt werden und erst die gültige 2 die Schleife beendet.

## ⚔️ Quest 2.12 – Der Wächter erhält Werte

Der gewählte Name braucht Lebenspunkte und Rüstung. Drei parallele Inschriften beschreiben immer denselben Wächter.

1.  Ergänzen Sie zu gegnerNamen gleich lange Arrays gegnerLebenspunkte und gegnerRuestung.

2.  Verwenden Sie einen gemeinsamen Index, um Name, Lebenspunkte und Rüstung auszulesen.

3.  Geben Sie den gewählten Datensatz aus und prüfen Sie, dass alle drei Arrays gleich lang sind.

**Fertig, wenn…** kein Wert eines anderen Gegners mit dem gewählten Namen vermischt wird.

## ⚔️ Quest 2.13 – Die Kammer schließt sich

Bevor der erste Schlag fällt, muss der Weg aller Werte durch die Kampfmethode stimmen.

1.  Erstellen Sie die statische Methode FuehreKampfAus(int spielerLp, int spielerBonus, string gegnerName, int gegnerLp, int gegnerRuestung) mit Rückgabetyp int.

2.  Geben Sie in der Methode zunächst nur die Begegnung und beide Lebensstände aus und liefern Sie spielerLp unverändert zurück.

3.  Rufen Sie die Methode erst nach Klassenwahl, Angriffsbonus und Gegnerauswahl auf und speichern Sie das Ergebnis wieder in lebensPunkte.

**Fertig, wenn…** alle fünf Werte sichtbar richtig ankommen und der Rückgabewert wieder in Main() landet.

## ⚔️ Quest 2.14 – Der Wächter der ersten Kammer

Jetzt erwacht der Wächter vollständig. Entwickeln Sie die vorbereitete Methode zum echten Kampf weiter.

1.  Wiederholen Sie Kampfrunden in einer while-Schleife, solange beide Seiten Lebenspunkte besitzen.

2.  Werten Sie den Spielerwurf aus: natürliche 1 und 20 haben Vorrang, sonst entscheidet W20 plus Angriffsbonus gegen die Rüstung.

3.  Verhindern Sie nach einem besiegenden Treffer den Gegenangriff und geben Sie nach jeder vollständigen Runde beide Lebensstände aus.

4.  Geben Sie die verbleibenden Spielerlebenspunkte zurück und zeigen Sie danach Sieg oder Niederlage.

5.  Testen Sie Sieg, Niederlage sowie vorübergehend feste W20-Werte 1 und 20. Stellen Sie anschließend den Zufallswurf wieder her.

**Fertig, wenn:** Der zufällig gewählte Wächter zuverlässig mit Sieg oder Niederlage endet, ein besiegter Gegner nicht zurückschlägt und Main() nur noch den Ablauf koordiniert.

## 💧 Bonusquest 2A – Drei Würfelrunen

Drei Runen tragen denselben Namen, reagieren aber auf unterschiedliche Aufrufe.

1.  Ergänzen Sie zu Wuerfeln(int seiten) die Überladung Wuerfeln(int anzahl, int seiten), die mehrere Würfe addiert.

2.  Erstellen Sie außerdem Wuerfeln() ohne Parameter als W20. Nutzen Sie darin die vorhandene Ein-Würfel-Methode, statt Zufallslogik zu kopieren.

3.  Testen Sie 2W6, 3W8 und einen W20 ohne Argument.

**Fertig, wenn…** alle drei Aufrufformen eindeutig sind und nur eine Methode den eigentlichen Zufallswurf enthält.

## 💧 Bonusquest 2B – Das Wasser heilt

Die zweite Rune füllt den Brunnen mit einer kleinen Standardmenge, kann aber auch stärker wirken.

1.  Erstellen Sie Heile(int lebensPunkte, int maximaleLebensPunkte, int menge = 5).

2.  Begrenzen Sie das Ergebnis mit Math.Min(maximaleLebensPunkte, ...) und geben Sie die neuen Lebenspunkte zurück.

3.  Testen Sie einen Aufruf mit Standardmenge und einen Aufruf mit einer ausdrücklich übergebenen Menge.

**Fertig, wenn…** der Standard 5 beträgt, ein anderer Wert möglich ist und nie mehr als 20 Lebenspunkte entstehen.

## 🪞 Bonusquest 2C – Die drei Wege im Spiegel

Der Spiegel zeigt alle drei Zugänge gleichzeitig. Nur der passende Attributwert darf durch ihn hindurchtreten.

1.  Suchen Sie die bisherige Bestimmung von zugangsBonus.

2.  Ersetzen Sie sie durch einen switch Ausdruck über zugangsWahl.

3.  Ordnen Sie Steintor, Mauerspalt und Runenpforte weiterhin Stärke, Geschicklichkeit und Intelligenz zu.

4.  Verwenden Sie bei einer ungültigen Wahl den Wert 0 und testen Sie mehrere Zugangswahlen.

**Fertig, wenn…** jeder gültige Zugang denselben Bonus wie vorher erhält und eine ungültige Wahl den Bonus 0 liefert.

## 🪞 Bonusquest 2D – Die Frage des W20

Die Wächterrune soll nicht länger eine lange Bedingung tragen. Sie stellt der Methode nur noch eine klare Frage.

1.  Speichern Sie die bisherige Schwierigkeit 24 in einer Variablen und erstellen Sie IstProbeBestanden mit W20, Bonus und Schwierigkeit als Parameter.

2.  Geben Sie true oder false zurück und erhalten Sie die Regeln für natürliche 1 und 20.

3.  Ersetzen Sie die bisherige längere Erfolgsbedingung durch einen Aufruf der Methode.

4.  Testen Sie eine natürliche 1, eine natürliche 20 sowie je einen normalen Erfolg und Misserfolg.

**Fertig, wenn…** der Methodenaufruf die Probe verständlich beschreibt, die Schwierigkeit weiterhin 24 beträgt und alle vier Testfälle unverändert funktionieren.
