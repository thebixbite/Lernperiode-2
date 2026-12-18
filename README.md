# Lernperiode---2

## fertiges Projekt

Meine Projekt ist ein Scanner, wo der Program der Computer auf Console scannt. Es gibt vier Teile: Quick-Scan, Full-Scan, Custom-Scan und LookforSpecificFiles. Der Quick-Scan durchsucht bestimmte Ordner auf dem Computer und zeigt auf, was an den gefundenen Dateien jeweils verdächtig ist. Der Full-Scan funktioniert ähnlich wie der Quick-Scan, umfasst jedoch eine weitaus grössere Anzahl an Ordnern. Beim Custom-Scan wird der jeweils ausgewählte Ordner durchsucht, wobei Unterordner jedoch nicht einbezogen werden. Die Funktion „LookForSpecificFiles“ prüft hingegen lediglich, ob eine spezifische, ausgewählte Datei verdächtig ist. Da die Bewertung der Verdachtsniveau ausschliesslich auf externen Eigenschaften der Datei (wie Name, Dateiendung, Datum usw.) basiert, können auch Dateien als verdächtig markiert werden, die gar nicht verdächtig sind.

<img width="886" height="517" alt="image" src="https://github.com/user-attachments/assets/ee959a60-a377-4687-9e20-337a5480c07d" />
<img width="992" height="485" alt="image" src="https://github.com/user-attachments/assets/8174f833-15d5-4215-88c1-8edc058fa934" />






Grob-Planung


# 16.10.2026
- [x] Ein Wörter-Sucher Projekt starten.
- [x] M431 Modul arbeiten. (Ich muss es alles bis am Dienstag abgeben).
- [x] Zu Hause erste Teil des Programmierungs beenden
- [x] Zu Hause die ganze Code testen und falls etwas falsch ist, debuggen.
Ich habe die erste Codes von Wörter-Sucher geschrieben und könnte ein klein M431 arbeiten.
Zu Hause habe ich die Code geändert aber auch habe ich relisiert, dass diese Projekt zu einfach ist und habe entscheidet, dass ich nächste Unterricht eine neue Anti-Virus Projekt starten will.


# 23.10.2026
- [x] Neue Projekt "Anti-Virus" starten. Hier werde ich die erste Teil des Codes schreiben und testen, ob es funktionirt oder nicht.
- [x] Mehr C#-Codes lernen, um in meine Projekt zu nutzen.
- [x] Basis der Code schreiben, um verschiedene Dossier- und Datentypen zu erkennen
- [x] Ein "Scan" Eigenschaft hinzufügen, falls ich noch Zeit habe.

Fast alles hat funktioniert aber ich habe noch realisiert, dass diese Projekt viel schwieriger als ich gedacht habe. Ich habe so viele Sachen geschrieben und so viele gelösch, weil sie nicht funktioniert haben. Zurzeit der Projekt hat 3 Hauptteile zu erledigen: Quick-Scann, Full-Scan und Custom-Scan. Quick-Scan habe ich fast erledigt und als Hausaufgabe werde ich es versuchen zu erledigen.

Als Hausaufgabe habe ich versuht, Quick-Scan Teil zu erledigen aber ich bin getsteckt mit dem Scanner und System32. Ich muss eine Code schreiben, sodass der Scanner nicht System32 scannt.


# 30.10.2026
- [x] Quick-Scan Teil komplett erledigen.
- [x] Full-Scan Teil anfangen.
- [x] UI verbessern (Farbe, Buchstaben usw.).
- [x] Ganze Code debuggen.

Quick-Scan ist jetzt komplett fertig und funktioniert. Es scannt die einige Folder und zeigt "Suspicious-Files", falls es gibt etwas, die der Code als "Suspicious" zählt. Der Erste Teil des Codes ist jetzt fertig. Ich habe auch noch eine kleine Teil hinzugefüg, der "Look for specific files" heisst. Ich werde dieser Teil später bearbeiten. ContainsSuspiciousKeywords und HasStrangeStructureOrAnomalies sind die, die "Suspicious-files" bestimmen. Sie haben schon viel aber ich muss die 2 immer noch verbessern.


# 6.11.2026
- [x] Full-Scan Teil bearbeiten (wenn möglich fertig stellen).
- [x] Rechechieren mehr über "Suspicious files" wie .exe und .js etc.
- [x] M162 bearbeiten
- [x] ContainsSuspiciousKeywords und HasStrangeStructureOrAnomalies verbessern
- [x] Manchmal bekomme ich einige normale Dateien als "Suspicious". Das werde ich lösen.

Full-Scan Teil habe ich fast fertig gestellt. Jetzt kann man viel mehr als einige Dossiers scannen aber ich muss noch mehr Dossier hineingeben, um der Full-Scan Funktion zu verbessern.Ich habe viele neue schädliche File Typen gelernt. Ausser Full-Scan gibt es noch viele Sachen zum verbessern aber das mache ich am Ende. 


# 13.11.2026
- [x] Custom-Scan Teil anfangen zu programmieren.
- [x] Ein Eigenshaft hinzufügen, wo man bestimmte Datein suchen kann.
- [x] Startpage verbessern.
- [x] Neue Dossier in Full-Scan hineingeben.
- [x] Custom-Scan wieder Funktionierbar machen.

Custom-Scan war schwieriger zu programmieren als ich gedacht habe. Ich habe viele neue Sachen versucht, um es zu programmieren aber bis der letzte hat das nicht funktioniert. Der Code ist gut aber dieses mal hat der ganze Custom-Scan nicht funktioniert, sogar Console.WriteLine ist nicht siehtbar. Als Hausaufgabe werde ich noch das lösen.
Als Hausaufgabe habe ich die Custom-Scan wieder Funktionierbar gemacht.


# 20.11.2026
- [x] Custom-Scan Teil beenden.
- [x] LookForSpecific Teil anfangen.
- [x] Information-Page am Anfang beim Menu einfügen.
- [x] Eine neue Bedingigung für "Suspicious Files" hinzufügen.
- [x] LookForSpecificFiles wieder Funktionierbar machen

Heute habe ich viel gemacht. Custom-Scan ist fertig und funktioniert problemlos, habe eine Informationsseite eingefügt, neue Bedingigungen für Suspicious Files eingestellt und habe schon eine grosse Teil des LookForSpecificTeils programmiert. Es heisst DoubleExtensions und es sucht Dateien, die mit z.B. cmd.pdf enden. Diese DoubleExtensions habe ich noch nicht programmiert. Es gibt nur noch das LookForSpecificFiles Teil funkioniert wieder nicht und das werde ich als Hausaufhabe lösen. 
Ich habe herausgefunden, dass der Problem doubleExtensions ist und habe noch die Dialouge eingefügt.


# 27.11.2026
- [x] LookForSpecific-Teil beenden.
- [x] DoubleExtensions programmieren, wenn möglich beenden.
- [x] Verschiedene Farben für verschiedene verdächtige Dateien eingeben.
- [x] Informationenseite verbessern und neue Informationen eingeben.

DoubleExtensions habe ich fertig programmiert aber ich kann immer noch neue Dateitypen hineingeben. Es zeigt jetzt verschiedene Farben für verschiedene verdächtige Dateitypen. Ich bin fast fertg mit LookForSpecific-Teil aber es scannt noch nicht. Ich werde noch als Hausaufgabe dieses Teil beenden und Informationsseite verbessern.
LookForSpecific-Teil habe ich beendet und es ist funktionierbar. Ich habe noch die Informationenseite habe ich verbessert und neue Infos eingegeben.


# 4.12.2026
- [x] Neue Dateitypen für doubleExtensions eingeben.
- [x] Kommentare hinzufügen.
- [x] Der Code zu .exe file umwandeln.
- [x] Die Namen und Texten erneuern und verbessern.

DoubleExtensions habe ich neue Dateitypen eingegeben. Ich habe Kommentare in der ganze Program hinzugefügt. Der Code ist jetzt auch ein exe. file und kann allein funktionieren. Als Hausaufgabe werde ich die Namen und Texten der Program verbessern.
Als Hausaufhabe habe ich noch einige Namen geändert. Viele sieht schon gut aus aber ich kann noch einige in die Nächste Unterrichten ändern.

# 11.12.2026
- [x] Der Program zeigt manchmal zu viele Sachen als "Suspicious", sogar die sichere. Ich werde das ändern.
- [x] Quick-Scan überspringt einige Folders, das werde ich lösen.
- [x] Neue Sachen in OddOrIrregular eingeben.
- [x] Ganze Code sortieren.
- [x] "Reasons" beenden.
- [x] Farben ändern.

Mit einer Punkt vor "http" könnte ich viel von der unnötige "Suspicious" gezeigene Sachen lösen. Bei OddOrIrregular-Teil habe ich eine Datum-Method eingegeben. Jetzt kann man auch sehen, wie alt eine Datei ist. Ich habe noch die Texte geändert. Die Texte wie "Suspicious file found" habe ich in die Methoden bewogen. Jetzt zeigt es auch die Texte so: "Suspicious file found. Reason: ...". Dieser Teil ist noch nicht fertig und das werde ich als Hausaufgabe fertig erledigen. Auch die Farben muss ich noch fertig erledigen, sodass die normale Texte licht Blau aussehen können.


# 18.12.2026
- [x] Wenn es keine verdächtige Dateien gibt, wird der Program so etwas zeigen "Scan completed. No threats found".
- [x] CustomScan-Teil hat eine Stronierungsproblem, das werde ich lösen.
- [x] Fehlern suchen und alles debuggen.
- [x] Projekt abschliessen.

