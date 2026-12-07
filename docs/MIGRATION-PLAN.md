# Rettungsplan: Chummer SR4 als vollständige Webanwendung

Stand: 07.12.2026. Untersuchte Ausgangsrevision: `1058745db0d672de47c9d5dfe406097f8cafc160` (`master`).

## Auftrag und Ergebnis

Ziel bleibt der Ersatz der nativen SR4-Anwendung durch eine WebUI mit allen bisherigen fachlichen Funktionen. Ein Import-/Anzeigeprogramm oder ein Generator nur für mundane Charaktere erfüllt dieses Ziel nicht.

**Der vorhandene Ansatz ist als Ausgangsbasis geeignet; ein Neustart ist derzeit nicht begründet.** Blazor Server, die UI-unabhängige Domain, XML-Erhaltung und die private SQLite-Ablage sind bereits vorhanden. Die größte Lücke liegt zwischen einzelnen portierten Regelbausteinen und einer durchgängigen, regelgeprüften Charakteranwendung. Vollständige Funktionsparität und Betriebsfreigabe sind nicht erreicht.

Diese Etappe liefert ausschließlich Bestandsaufnahme und Umsetzungsplan. Anwendungscode, Kennwortrichtlinie und Datenbankschema wurden nicht geändert. Die native Anwendung wurde anhand ihres Quellcodes und der vorhandenen UI-Referenz untersucht, nicht interaktiv ausgeführt. Die Webanwendung wurde gebaut; eine erfolgreiche Browser-/Laufzeitabnahme liegt in dieser Sitzung nicht vor.

## Verbindlicher Rahmen

- Bestehende Webprojekte weiterentwickeln; WinForms bleibt bis zur Gesamtabnahme Referenz und Rückfalloption. Kein paralleler Rewrite und kein vorzeitiges Entfernen des Legacy-Projekts.
- `.chum` bleibt das verlustfrei erhaltbare Arbeitsformat. Nicht portierte Inhalte dürfen beim Öffnen, Bearbeiten und Speichern weder verschwinden noch ohne Hinweis umgedeutet werden.
- Fachliche Regeln gehören in die Domain, Infrastruktur und Benutzeridentität in Adapter, Bedienung in Blazor. Gemeinsame Bonus-/Auswahlverträge ersetzen schrittweise direkte Kopplungen zwischen Fachscheiben.
- Jede neue Fachaktion benötigt Regeln, Validierung, XML-Roundtrip und Bedienung einschließlich verständlicher Fehler. Ein vorhandener Tab oder ein bestandener Unit-Test allein bedeutet nicht „migriert“.
- Keine Funktion wird stillschweigend aus dem Gesamtziel gestrichen. Nicht verfügbare externe Dienste und reine Desktopaktionen brauchen eine ausdrücklich abgenommene Webentsprechung.
- Arbeitsdateien bleiben in `D:\Github\ChummerGenSR4`, Werkzeuge, Caches und Prüfergebnisse in `D:\Copilot`. Andere Dateisystemorte benötigen vorherige Freigabe. Die Nutzung der separat installierten Git-Anwendung wurde freigegeben.
- Reihenfolge, Abhängigkeiten und Abnahmekriterien unten bilden den Arbeitsplan. Termine und Aufwand sind noch nicht belastbar geschätzt; dieses Dokument verspricht weder ein Fertigstellungsdatum noch einen bereits fehlerfreien Stand.

## Technischer Bestand

| Baustein | Nachweisbarer Bestand | Konsequenz |
|---|---|---|
| `Chummer` | Native WinForms-Anwendung mit Erschaffungs-/Karrieremodus, Auswahlfenstern und Werkzeugen | Fachliche Referenz, kein direkt in Blazor wiederverwendbarer UI-Layer |
| `ChummerGen.Domain` | XML-Modell, Engine-Vertrag und Bausteine für Attribute/Fertigkeiten, Karriere, Qualitäten, Gear, Cyber-/Bioware, Critter und einfachen Export | Weiterverwenden; Regelabdeckung und Zusammenspiel gezielt vervollständigen |
| `ChummerGen.Infrastructure` | Identity-/Charakterpersistenz, EF-Migrationen, SQLite-Backup, Import, XML-Regelkatalog und Lokalisierung | Gute Adapterbasis; lokale Integrationsabnahme momentan blockiert |
| `ChummerGen.Web` | .NET-10-Blazor-Web-App mit interaktivem Servermodus; Konten, Adminbereich, Charakterliste/-import/-editor | Bereits mehr als ein UI-Prototyp, aber kein vollständiger Generator |
| `ChummerGen.Tests` | xUnit, ASP.NET-Integration, HTML-Komponentenprüfungen und zwei Playwright-Testklassen | Vorhandene Tests ausbauen statt ersetzen; Umgebung und Fixtures zuerst reparieren |
| Datenbestand | 27 XML-Regelkataloge in `bin\data`, Sprachdaten, Export-/Druckvorlagen und 16 Beispielcharaktere in `bin\saves\examples` | Referenzkorpus im Repository vorhanden; Herkunft und Verwendbarkeit vor zusätzlichen Fixtures prüfen |

Die gesamte Solution enthält auch das Desktopprojekt. Der hier erfolgreiche Build betrifft das Webprojekt samt Domain/Infrastructure und Tests, **nicht** den vollständigen Legacy-Solution-Build.

## Funktionsinventar

„Teilweise“ bedeutet: konkrete Implementierung vorhanden, aber nicht vollständig portiert oder nicht durchgängig abgenommen. „Offen“ bedeutet: im untersuchten Webbestand kein entsprechender durchgängiger Fachworkflow gefunden. Die Quellen der nativen Bedienung sind zusätzlich in [UI-REFERENCE.md](UI-REFERENCE.md) dokumentiert.

| Bereich | Tatsächlicher Webstand | Fehlender Umfang bis zur Parität | Paket |
|---|---|---|---|
| Konten und Administration | Teilweise: Registrierung/Login/Logout, Rollen, Sperrverwaltung, Initialadmin | Aktuelle Richtlinie und Kontoworkflows abnehmen; Wiederherstellung und Betriebsfreigabe | M0, M1, M11 |
| Charakterverwaltung | Teilweise: private Liste, Importvorschau, Download, Löschen, revisionsgeprüftes Speichern/Wiederöffnen | Duplizieren/„Speichern unter“, Mehrcharakter-UX, vollständiger Kompatibilitätsnachweis | M1, M2, M10 |
| Neuer Charakter und Metatyp | Offen: kein Erstellungsworkflow; Metatyp im Info-Tab nur Freitext | Setting, Metatyp/Metavariante, Mindest-/Höchstwerte, angeborene Eigenschaften, konsistentes neues XML | M3 |
| Erschaffungspunkte und Einstellungen | Teilweise: `CharacterSettings`, lokale Attribut-/Skillkostensummen | Gesamtbudget, kontogetrennte Einstellungen, Quellen-/Hausregeln; BP- und Karma-Erschaffung wie `frmSelectBP` | M2, M3, M4, M10 |
| Attribute und abgeleitete Werte | Teilweise: vorhandene Attribute ändern, einige Summen und Karriere-Steigerungen | Zentrale Neuberechnung aller abhängigen Werte; Spezialattribute, Grenzen und modusspezifische Regeln vollständig | M2, M4, M5, M6 |
| Fertigkeiten | Teilweise: vorhandene aktive Skills/Gruppen und Spezialisierung bearbeiten; einige Karriere-Steigerungen | Kataloggestütztes Hinzufügen, Wissens-/Sprach-/exotische Skills, vollständige Gruppen-/Kosten-/Maximumregeln | M4 |
| Vor-/Nachteile und Verbesserungen | Teilweise: Anzeige, Notizen/Druckflag, Entfernen; Hinzufügen im Karrieremodus mit unterstützten Boni/Auswahlen | Hinzufügen bei Erschaffung, vollständige Voraussetzungen/Auswahltags, Austausch, eigene Verbesserungen und erneutes Anwenden | M2, M4, M10 |
| Karriere, Karma und Nuyen | Teilweise: Moduswechsel, manuelle Buchungen, ausgewählte Steigerungen und Undo/Edit | Validierter Abschluss der Erschaffung; alle fachlichen Ausgaben, Verkäufe/Erstattungen, gekoppelte Historie und Rücknahmen | M2, M4 bis M10 |
| Allgemeine Ausrüstung | Teilweise: vorhandene Gegenstände/Unterobjekte anzeigen und Felder bearbeiten; Kosten/Verfügbarkeit/Kapazität teilweise | Katalogauswahl, Hinzufügen/Entfernen, beliebige Verschachtelung, Teilen/Zusammenführen und regelkonforme Kauf-/Verkaufsaktionen | M5 |
| Cyber-/Bioware | Teilweise: umfangreichste portierte Ausrüstungsscheibe; Katalog, Grade, Plugins, Essenz, Waffenlinks, unterstützte Boni und Suiten | Nicht unterstützte Bonus-/Auswahlkombinationen; vollständige Stufen-/Bonusneuberechnung, Interaktion mit restlicher Ausrüstung/Magie und Fachabnahme | M2, M5, M6 |
| Waffen, Munition und Rüstung | Offen als eigenständige Webworkflows; erzeugte Waffenlinks/Boni sind kein Ersatz | Waffen/Zubehör/Mods, Nachladen/Munitionsverbrauch, Rüstungen/Mods, Kampfwerte und An-/Ablegen | M5 |
| Fahrzeuge und Drohnen | Offen | Fahrzeugkauf/-verkauf, Mods, Sensoren, montierte Waffen und verschachteltes Gear, abgeleitete Werte | M8 |
| Matrix/Hacker | Kein eigener vollständiger Fachworkflow; einzelne Cyberware-/Gear-Boni vorhanden | Commlink-/Nexuswerte, Programme/Optionen, Response/System/Firewall/Signal und Matrixinitiative | M7 |
| Magier, Geister und Foki | Offen | Traditionen, Sprüche, Entzug, Schutzpatrone, Geister/Dienste, Foki und Bindung | M6 |
| Adepten und mystische Adepten | Offen | Kräfte/Stufen, Power-Point-Budget, Magieaufteilung, abhängige Verbesserungen | M6 |
| Technomancer | Offen | Streams/Paragons, komplexe Formen, Sprites, Resonanz und zugehörige Kosten | M7 |
| Initiation und Wandlung | Offen | Grade, Optionen/Kosten, Metamagie/Echos und Karriereaktionen | M6, M7 |
| Kampfkünste | Offen | Stile, Vorteile, Manöver, Kosten und abhängige Boni | M9 |
| Critter und Sondercharaktere | Teilweise: Kennzeichen, manuell gepflegte Kräfte, Punkte/Notizen und einfache Prüfung | Kataloggestützte Erschaffung, Kräfte/Schwächen/Voraussetzungen, Verwandlungen und andere Legacy-Sonderfälle | M9 |
| Kontakte, Lebensstile, Pets/Begleiter | Offen | Kontaktwerte/-kosten, einfache/erweiterte Lebensstile und Zahlungen, Begleiterprofile und Beziehungen | M9 |
| Charakterinfo und Spielbetrieb | Teilweise: Name/Alias/Metatyp; Alter/Geschlecht nur Anzeige | Profil, Bilder, Hintergrund, Spielnotizen, Kalender, Zustandsmonitor, Edge-Verbrauch/-Burn und übrige Statuswerte | M9 |
| Kataloge und Übersetzungen | Teilweise: sicherer XML-Loader, Hashcache, Overrides/Custom-Daten und Konto-Sprache | Legacy-Merge-Parität, alle Fachkataloge in UI, Quellenauswahl; Texte und Inhalte vollständig in de/en-us/fr/jp | M1, M2, M4 bis M10 |
| Export und Drucken | Teilweise: `.chum`-Download und kleine HTML-Zusammenfassung mit Browserdruck | Vollständige Charakterblätter, XSLT-Formate, Vorlagen-/Sprachwahl, PDF über Druckpfad, Mehrfachdruck | M10 |
| Würfel und Zusatzeditoren | Offen | Würfelroller/-hilfe; eigene Sprüche, PACKS-Kits und Cyberwaresuiten, Copy/Paste und weitere Spezialaktionen | M10 |
| Omae, Updates und Desktopintegration | Offen | Verfügbarkeit/Verträge externer Dienste prüfen; abgenommene Alternativen für Austausch, Updates, MRU/Fenster-/Dateiaktionen | M10, M11 |
| Betrieb und Wiederherstellung | Teilweise: Healthcheck, Migrationen und SQLite-Backup | Getesteter Restore, Deployment/Updates, persistente Schlüssel und Daten, TLS, Betriebsdokumentation, Offline-Kernbetrieb ohne Internet | M1, M11 |

Die bisherige [Funktionsmatrix](MIGRATION-FUNCTION-MATRIX.md) bleibt der kompakte Abnahmeindex. Ihre älteren „getestet“-Vermerke sind kein Nachweis für eine aktuelle grüne Gesamtabnahme.

## Zuerst zu beseitigende Integrationslücken

| ID | Befund und Quellbeleg | Erforderliche Behandlung |
|---|---|---|
| F01 | `Program.cs` registriert keine `CharacterEngine`; `CharacterServiceCollectionExtensions.cs` registriert nur die Engine, keine Fachmodule. `Pages\Characters\View.razor` serialisiert und speichert direkt. | M2: Module explizit verdrahten und fachliche Änderungen/Validierung zentral anbinden. Vorher kein Anspruch auf konsistente Gesamtneuberechnung. |
| F02 | `CareerManager.SetCareerMode` setzt den Status und legt Startnuyen-Historie an; eine vollständige Erschaffungsprüfung wird dort nicht aufgerufen. | M2/M4: finalen Moduswechsel an Budget-/Voraussetzungsprüfung und überprüfbare Initialisierung koppeln. |
| F03 | `CharacterSettings` wird beim Anlegen einer `CharacterSession` ohne übergebene Einstellungen neu erzeugt. Die Charakteransicht lädt keine kontospezifischen Fachoptionen. | M2: Herkunft, Speicherung und Anwendung der Regeln/Settings pro Charakter und Konto festlegen; importierte Einstellungen ausdrücklich berücksichtigen. |
| F04 | `InfoTab.razor` erlaubt Metatyp-Freitext ohne Metatyp-Neuberechnung; `GearTab.razor` erlaubt direkte Änderungen an Name, Kategorie, Preis und Verfügbarkeit. | M3/M5: regelgebundene Fachkommandos von ausdrücklich gekennzeichneten manuellen Overrides trennen. Keine scheinbar regelkonforme Metatypänderung nur durch Umbenennung. |
| F05 | `Program.cs` setzt Mindestkennwortlänge 1 und deaktiviert die Zeichenklassenanforderungen. Der ältere Architekturtext behauptete dagegen zwölf Zeichen und starke Anforderungen. | M1: Sollrichtlinie explizit entscheiden, implementieren und testen. Dies ist ein dokumentierter Widerspruch, keine vollständige Sicherheitsprüfung. |
| F06 | `GearTests.RealStreetSamuraiChumFileParsesAndCalculatesCorrectly` verwendet einen absoluten `E:`-Pfad; drei Referenztests hängen an einer privaten absoluten `C:`-Datei und werden übersprungen. | M0: ausschließlich versionierte, nicht private Fixtures relativ zum Repository verwenden; keine weiteren Prüfungen an fremden Dateisystemorten. |
| F07 | `Home.razor` beschreibt bereits vorhandenen Import noch als zukünftig. Die HTML-Druckausgabe enthält nur wenige Kernfelder; zahlreiche Fachbereiche fehlen vollständig. | Fortschritt anhand von Fachfällen statt Landingpage, Tabnamen oder Testanzahl beurteilen; Texte und Matrix je abgenommenem Paket aktualisieren. |

## Verifizierte Ausgangsbasis

Prüfumgebung: Windows, portables .NET-SDK `10.0.404` unter `D:\Copilot\tools\dotnet`; installierte .NET-/ASP.NET-Runtime `10.0.15`. Restore und anschließende vollständige Neukompilierung des Testprojekts einschließlich Webabhängigkeiten waren erfolgreich.

| Prüfung | Tatsächliches Ergebnis |
|---|---|
| `dotnet build .\ChummerGen.Tests\ChummerGen.Tests.csproj --no-restore --no-incremental --verbosity minimal` | Erfolgreich; 0 Warnungen, 0 Fehler |
| `dotnet test .\ChummerGen.Tests\ChummerGen.Tests.csproj --filter 'FullyQualifiedName!~BrowserWorkflowTests&FullyQualifiedName!~CyberwareBrowserTests'` | 255 Fälle im Ergebnis: 206 bestanden, 46 fehlgeschlagen, 3 übersprungen; Exitcode 1 |
| 45 der 46 Testfehler | `FileLoadException`, `0x800711C7`: Windows-Anwendungssteuerungsrichtlinie blockiert gebaute Infrastructure-/Web-Assemblies. Keine belegten fachlichen Regressionen, aber auch keine bestandenen Integrationsprüfungen |
| Verbleibender Testfehler | Fehlende Datei am fest codierten `E:`-Pfad in `GearTests.cs:190`; kein nachgewiesener Gear-Rechenfehler |
| Drei übersprungene Tests | `ReferenceFile_RoundtripsWithoutLosingXml`, `ReferenceFile_CanBePreviewedAndImported`, `ReferenceFile_QualitiesAndImprovements_LoadAccurately`: private Referenzdatei fehlt |
| Browserabnahme | Die beiden Playwright-Klassen wurden ausdrücklich ausgenommen; kein Browserlauf und kein manuell bestätigter Webstart in dieser Sitzung |
| Desktopvergleich | Keine native Laufzeitabnahme; vorhandene Tests ersetzen keinen vollständigen Vergleich der Charakterbögen/Regelergebnisse |

Die 206 erfolgreichen Fälle betreffen überwiegend Domainregeln, darunter 135 Cyberware-Fälle. Sie sind wertvoll, belegen aber weder 206 unterschiedliche migrierte Benutzerfunktionen noch einen bestimmten Fertigstellungsprozentsatz.

Lokale Belege, nicht Bestandteil des Repositorys: `D:\Copilot\results\ChummerGenSR4\baseline.trx` und `baseline-build.log` im selben Ordner. SDK-/NuGet-/Temp-Verzeichnisse für diese Prüfkommandos wurden auf `D:\Copilot` gesetzt. Die hart codierten Fremdpfadprüfungen in F06 wurden erst im Testlauf erkennbar; diesen Testlauf vor M0 nicht unverändert wiederholen.

Die Windows-Richtlinie wird nicht deaktiviert oder umgangen. M0 benötigt eine vom Betreiber freigegebene Ausführungsumgebung bzw. regelkonforme Freigabe. Bis dahin bleibt die lokale Integrations-/Browserabnahme blockiert.

## Umsetzungsreihenfolge und Abnahme

Keines der folgenden Pakete ist bereits abgeschlossen. Die Reihenfolge ist die Standard-Abarbeitung; die Abhängigkeitsspalte nennt fachliche Voraussetzungen, nicht bloß die vorangehende Zeile. Jedes Paket wird in kleine, einzeln geprüfte Änderungen zerlegt. Nach M4 ist nur eine erste Erschaffungsscheibe erreicht, nach M5 noch keine allgemeine SR4-Funktionsparität.

| Paket | Lieferumfang | Voraussetzung | Eindeutiges Abschlusskriterium |
|---|---|---|---|
| M0 – Reproduzierbare Basis | Fixture-Pfade reparieren, privates Testmaterial ersetzen, zugelassene Testumgebung klären; SDK/Restore und Build-/Testbefehle dokumentieren, automatisierten Prüfjob einrichten | Betreiberfreigabe für derzeit blockierte Assemblyausführung | Frischer Checkout baut; alle vorhandenen Nicht-Browser- und beide Browser-Testklassen laufen ohne maschinenspezifische Pfade und ohne fehlende Referenzdateien. Fachliche Fehler werden behoben, nicht weggefiltert. |
| M1 – Konten und Datenfundament | Kontorichtlinie festlegen, Rollen/Sperren/Bootstrap abnehmen; Importvalidierung, Eigentümerfilter, Revisionen, Backup und Wiederöffnen prüfen | M0; Entscheidung D1 | Zwei getrennte Konten können fremde Charaktere weder lesen, ändern, löschen noch herunterladen. Veraltetes Speichern wird abgewiesen; frische/leere und bestehende Datenbank sowie Backup-Wiederöffnen sind getestet. |
| M2 – Gemeinsamer Regelpfad | Engine und Module verdrahten; nachvollziehbare Settings-/Katalogherkunft; zentrale Fachaktionen mit Neuberechnung/Validierung; gemeinsame Bonus-/Auswahlverträge | M0 | Integrationsfall Attribut → Skillpool → abgeleiteter Wert → Speichern/Wiederöffnen ist konsistent; wiederholtes Rechnen dupliziert keine Boni. Abgelehnte Aktionen verändern XML, Geld/Karma und Historie nicht teilweise. |
| M3 – Neue Charakterentwürfe | Erstellen → private Ablage → Editor → Wiederöffnen; zuerst die fünf Standardmetatypen mit angeborenen Eigenschaften und Attributgrenzen; Setting und Erschaffungsmethode im Modell | M1, M2 | Für Mensch, Elf, Zwerg, Ork und Troll existiert je ein reproduzierbarer Referenzfall mit korrekten Startwerten, Metatypkosten/-eigenschaften und vollständigem Roundtrip. Der Entwurf wird noch nicht als fertiger Charakter ausgegeben. |
| M4 – Mundane Erschaffung und bestehende Kernregeln | BP- und Karma-Budget, aktive/Wissens-/Sprach-/exotische Skills/Gruppen, Qualitäten in Erschaffung und Karriere, Voraussetzungen und Grenzen; Übersicht und Abschlussprüfung | M3 | Mindestens ein mundaner Referenzcharakter je Erschaffungsmethode stimmt in Kosten und Kernwerten mit Legacy überein. Budgetüberziehung, ungültige Gruppen/Maxima und fehlende Voraussetzungen verhindern den Abschluss. Noch fehlende Fachbereiche werden angezeigt, nicht als kostenlos behandelt. |
| M5 – Vollständige Basisausrüstung und Kampfwerte | Gear-Katalog/CRUD, Waffen/Zubehör/Munition/Nachladen, Rüstung/Mods, Kauf/Verkauf, Ausrüsten/Installation, verschachtelte Beziehungen; Cyber-/Bioware-Abdeckung erweitern | M4 | Street-Samurai-Referenz einschließlich Ausrüstung, Munition, Essenz, Rüstung, Schaden/Widerstand und finanzieller Historie stimmt mit Legacy überein; Add/Edit/Remove/Undo und Wechselwirkungen sind getestet. |
| M6 – Magische Charaktere | Magier-/Adepten-/mystische-Adepten-Regeln, Traditionen/Patrone, Zauber, Geister, Foki, Kraftpunkte, Initiation/Metamagie | M4, M5 | Combat-Mage-, Shaman- und Adept-Referenzen lassen sich erstellen und weiterentwickeln. Entzug, Magie/Essenz, Kraftpunkte, Bindungen und Initiationskosten stimmen mit Legacy-Fällen überein. |
| M7 – Matrix und Resonanz | Commlinks/Nexus, Programme/Optionen und Matrixwerte; Technomancer, komplexe Formen/Sprites, Streams/Paragons, Wandlung/Echos | M4, M5 | Hacker- und Technomancer-Referenzen bestehen Erschaffung, Speichern und Karriereaktionen einschließlich Matrixinitiative, Resonanz-/Formkosten und Spriteverwaltung. |
| M8 – Fahrzeuge und Drohnen | Fahrzeuge/Mods/Sensoren, montierte Waffen, verknüpftes Gear, Kauf/Verkauf und Riggerwerte | M5, M7 | Drone-Rigger-Referenz behält Hierarchie, Kosten, Kapazitäten und abgeleitete Werte nach Änderung, Export und erneutem Import; Ausbau entfernt keine fremden oder verwaisten Objekte. |
| M9 – Verbleibende Spielbereiche | Metavarianten/Sondermetatypen/Critter, Kampfkünste, Kontakte, Lebensstile, Pets, Profil/Bilder/Notizen/Kalender, Zustandsmonitor und Edgeaktionen | M4, M5; M6/M7 für abhängige Sonderfälle | Jeder Bereich besitzt mindestens einen Legacy-Vergleich samt ungültigem Grenzfall und Browserworkflow. Wiederkehrende Zahlungen, Zustands-/Edgeänderungen und Sonderboni bleiben nach Wiederöffnen konsistent. |
| M10 – Vollständige Bedien- und Ausgabeparität | Vollständige Blätter/XSLT/Mehrfachdruck, Sprachen und Fachoptionen, Custom-Content-Parität, eigene Sprüche/PACKS/Suiten, Würfelwerkzeuge, Copy/Paste und Spezialaktionen; Desktop-/Omae-Entsprechungen | M6, M7, M8, M9; D2, D3 | Für jeden Legacy-Menü-/Kontextbefehl existiert ein getesteter Webweg oder eine ausdrücklich genehmigte Entsprechung. Referenzblätter enthalten alle Fachbereiche; de/en-us/fr/jp sowie Overrides/Custom-Inhalte sind abgenommen. |
| M11 – Gesamtfreigabe und Betrieb | Gesamtregression, Last-/Mehrbenutzerprüfung, Deployment/Updates, TLS, persistente Daten/Schlüssel, Restore-Verfahren und Rückfallplan; separate Sicherheitsprüfung | M1 bis M10; D4 | Neues Deployment und Wiederherstellung auf freigegebener Umgebung gelingen nach Anleitung; gesamter Referenzkorpus und alle Browserfälle bestehen. Erst nach fachlicher Nutzerabnahme wird die native Anwendung als ersetzt bezeichnet. |

M1 und M2 können nach M0 unabhängig vorbereitet werden. M6 und M7 benötigen einander nicht; für die Standardbearbeitung bleibt die angegebene Reihenfolge bestehen. M8 benötigt Matrix- und Basisausrüstungsregeln, nicht pauschal die magische Scheibe.

### Definition „fertig“ pro Fachpaket

- Nachvollziehbarer Legacy-Beleg und festgehaltene Eingabe-/Erwartungswerte, nicht nur Webcode als eigene Testreferenz.
- Positive Fälle, relevante Grenzen und explizite Ablehnung nicht unterstützter Regeln; unbekannte XML-Inhalte bleiben erhalten.
- Erstellen oder Importieren → Fachaktion → Speichern → Wiederöffnen → Download/Neuimport mit geprüftem Ergebnis.
- Interaktionen mit Bonusquellen und Erschaffungs-/Karrieremodus geprüft; Undo und Kosten dort abgesichert, wo der Legacy-Workflow sie anbietet.
- Eigentümerprüfung und Revisionskonflikte bleiben wirksam. Browserprüfung deckt die echte Bedienaktion ab, nicht nur statisch gerenderten Text.
- Keine neuen fehlgeschlagenen/übersprungenen Pflichtfälle; Matrix und Benutzerhinweise entsprechen dem tatsächlich freigegebenen Umfang.

## Referenz- und Prüfstrategie

| Stufe | Inhalt | Zeitpunkt |
|---|---|---|
| Portabler Dateikorpus | Die 16 vorhandenen Beispielcharaktere nach Herkunftsprüfung verwenden; zusätzliche synthetische Fälle für leere/alte/unbekannte XML-Felder, Grenzen und Konflikte | M0 anlegen, je Fachpaket erweitern |
| Fachvergleich | Identität, Settings, Attribute, Skills, Qualitäten/Verbesserungen, Ausrüstungshierarchie, Magie/Resonanz, Fahrzeuge, Karrierehistorie und abgeleitete Werte gezielt vergleichen | Pro Paket die betroffenen Felder; am Ende alle |
| Unit-/Komponententests | Bestehende Manager-/Modultests weiterverwenden; fehlende Interaktionen und echte Komponentenaktionen ergänzen | Jede Änderung |
| Integration | Reale Kataloge/Übersetzungen, Datenbankmigrationen, Import/Download, Besitzerfilter, Revisionen und Backup | M0/M1 und bei betroffenen Änderungen |
| Browser | Vorhandene Import-/Kontentrennungs- und Cyberwarefälle; neue Erschaffung und je Fachpaket ein kompletter Arbeitsablauf | M0 als Basis, danach pro Paket |
| Gesamtabnahme | Mundan, Street Samurai, Magier, Adept, Hacker, Technomancer, Rigger und Critter einschließlich Drucken und Karriere | M11; kein Ersatz durch bloße Testanzahl |

Der Offline-Kernbetrieb meint zunächst: Der lokal betriebene Server und seine Clients benötigen für Charakterarbeit kein Internet. Ein vollständig ohne Serververbindung arbeitender Browser/PWA ist damit nicht zugesagt.

## Offene Entscheidungen mit Freigabepunkt

| ID | Entscheidung | Empfehlung / Blockiert |
|---|---|---|
| D1 | Soll-Kennwortrichtlinie und Art der Registrierung/Wiederherstellung | Die derzeitige Ein-Zeichen-Konfiguration nicht als Betriebsstandard übernehmen; Sollvorgabe vor Abschluss von M1 freigeben. Kein stillschweigend funktionierender Mailversand. |
| D2 | Omae und sonstige historische Netzwerkdienste: erreichbar, rechtlich/technisch nutzbar oder zu ersetzen? | Vor M10 Verfügbarkeit und Verträge prüfen; bei Abschaltung einen lokalen Austauschweg vorschlagen. Ersatz gilt erst nach Zustimmung als ausreichend. |
| D3 | Webentsprechungen für Auto-Update, Desktop-Dateidialoge/MRU, Drucksetup und Mehrfensteraktionen | Browser-/Deployment-Entsprechungen einzeln dokumentieren und vor M10-Abnahme bestätigen; kein stiller Funktionsverzicht. |
| D4 | Zielbetrieb und Abnahmeumgebung einschließlich Anwendungssteuerungsfreigabe | Zunächst nur lokale Entwicklung. Betreiber klärt M0-Ausführungsblockade; LAN-/Internetfreigabe, TLS und Sicherungsziele vor M11 festlegen. Keine Änderung der Windows-Richtlinie durch den Agenten. |

## Unmittelbar nächster Implementierungsauftrag

**M0 begonnen; Abnahme ausstehend.** Die Gear-, Critter- und privaten Referenzfälle verwenden jetzt versionierte Beispieldateien relativ zum Checkout. Der lokale Neuaufbau gelang; der nachfolgende Nicht-Browser-Lauf ergab 209 bestandene, 46 durch Windows-Anwendungssteuerung (`0x800711C7`) blockierte und keine übersprungenen Tests. Ein GitHub-Actions-Prüfjob für beide Testgruppen ist hinzugefügt, aber noch nicht ausgeführt.

Danach wurde der Domain-Roundtrip auf alle 16 versionierten Standardbeispiele plus Warform Cheetahs erweitert: Alias ändern, serialisieren, erneut laden und das gesamte übrige XML vergleichen. Der Build gelang; die lokale Anwendungssteuerung blockierte beim gezielten Testlauf bereits das Laden der Test-Assembly. Die neuen Fälle sind deshalb noch nicht abgenommen.

Vor M1/M2 müssen Integrations- und Chromium-Tests auf einer zugelassenen Umgebung ausgeführt und die Ergebnisse überprüft werden. Ein erfolgreicher Build allein hebt diese Sperre nicht auf. Es gibt weder eine Freigabe für allgemeinen Mehrbenutzerbetrieb noch einen Nachweis vollständiger Desktop-Parität.
