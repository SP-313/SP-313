<p align="center"><a href="https://github.com/SP-313/SP-313/blob/main/README.md">English</a> &nbsp; · &nbsp; <strong>Deutsch</strong> &nbsp; · &nbsp; <a href="https://github.com/SP-313/SP-313/blob/main/Persian.md">فارسی</a></p>

<p align="center">
  <img width="100%" src="Assets/sp313/header.png" alt="SP-313"/>
</p>

# Seyed Pouria Kamali

**Industrielle Überwachung · IT-Systemintegration · Red-Team-Training**<br>
Nordrhein-Westfalen, Deutschland · [LinkedIn](https://www.linkedin.com/in/seyed-pouria-kamali-443376183/)

[Berufserfahrung](#part-16) · [Fehlersuche](#part-30) · [Projekte](#part-103) · [Sicherheitslabor](#part-178)

Mein Weg in die IT begann in der Arbeitssicherheit. In europäischen Raffinerien installierte ich Kameras und chemische Sensoren, kümmerte mich um die Netzwerkanbindung und bediente die Überwachungssysteme im Schichtbetrieb.

Heute absolviere ich bei IBB in Recklinghausen eine **Umschulung zum Fachinformatiker für Systemintegration**. Ich entwickle Diagnosewerkzeuge für Windows, administriere Linux-Server und beschäftige mich in isolierten Testumgebungen mit IT-Sicherheit.

<a name="part-16"></a>

## Berufserfahrung

### Total Safety · Industrielle Überwachungssysteme

**2020 – Januar 2026** · Raffinerien und Industrieanlagen in Europa

- **Installation und Netzwerk** — Kameras und chemische Sensoren installiert, Geräte ins Netzwerk eingebunden und Störungen vor Ort untersucht.
- **Betrieb** — Überwachungssysteme bedient, Gasanalysen durchgeführt und die Arbeitsbedingungen während der Einsätze überwacht.
- **Aufsicht** — Einsatzkräfte koordiniert, Arbeitsabläufe beaufsichtigt und Aufgaben als Brand- und Sicherungsposten übernommen.

<img width="100%" src="Assets/sp313/monitoring.svg" alt="Industrielle Überwachung">

Eine Kamera kann im Netz erreichbar sein, während am Leitstand trotzdem kein brauchbares Bild ankommt. Deshalb prüfe ich bei der Fehlersuche auch, was am Arbeitsplatz tatsächlich ankommt.

<a name="part-30"></a>

## Fehlersuche

### 01 · Windows 11 · Unterschiedliche Ergebnisse bei der Namensauflösung

Chrome und Steam verloren die Verbindung, während andere Anwendungen weiterhin funktionierten. Nach einem Neustart lief alles wieder, doch dann ließ sich der Fehler kaum noch untersuchen.

`nslookup` lieferte eine IP-Adresse. Bei `curl` scheiterte die Auflösung desselben Hostnamens. Ich wiederholte die HTTPS-Anfrage mit explizit angegebener Adresse.

<img width="100%" src="Assets/sp313/terminal.svg" alt="HTTPS mit vorgegebener Adresse · HTTP 200">

Der Server antwortete mit `HTTP 200`. Die Verbindung funktionierte wieder, nachdem ich MSI Center geschlossen, zwei zugehörige Dienste neu gestartet und den DNS-Cache geleert hatte. Welche Maßnahme ausschlaggebend war, blieb offen.

<details>
<summary><strong>02 · Sporadische UDP-Fehler mit PowerShell erfassen</strong></summary>

Bei einer anderen Störungsserie protokollierte Windows das TCP/IP-Ereignis `4266`, obwohl die Momentaufnahmen nur wenige UDP-Endpunkte zeigten. Deshalb richtete ich eine laufende Überwachung mit PowerShell ein.

- Drei geplante Aufgaben erfassten den Netzwerkzustand, Änderungen an den UDP-Endpunkten und Windows-Socket-Ereignisse.
- Ich prüfte IPv4 und IPv6 und protokollierte DNS-, HTTPS- und Ping-Ergebnisse zusammen mit Prozess- und Portdaten.
- Für die Auswertung sicherte ich ETW-Aufzeichnungen als ETL-Dateien, JSONL-Protokolle und ein Dateiverzeichnis mit SHA-256-Prüfsummen.

**Ergebnis** — Die Aufgaben liefen nach einem Neustart wieder an. Ich konnte einen Vorfall aufzeichnen und die Daten mehrerer Sitzungen vergleichen.

</details>

<details>
<summary><strong>03 · Azure auf ARM64 · SSH-Zugriff und Kostenprüfung</strong></summary>

Ich richtete Ubuntu 24.04 auf einer ARM64-VM ein. Die erste SSH-Verbindung lief vor der Anmeldung in eine Zeitüberschreitung. Die Netzwerkschnittstelle hatte nur eine private IP-Adresse. Nach der Zuweisung einer öffentlichen IP-Adresse prüfte ich die Anmeldung per SSH-Schlüssel.

Ich deaktivierte die direkte Root-Anmeldung und die Passwortanmeldung über SSH, konfigurierte UFW und Fail2ban und prüfte die wirksamen SSH-Einstellungen. Die Kostenabfrage über die Azure Cost Management API zeigte, dass die VM und der P6-Datenträger im Freikontingent lagen. Für die statische IPv4-Adresse fielen stündliche Kosten an.

</details>

<details>
<summary><strong>04 · Endgerätesicherheit · Defender-Warnungen untersuchen</strong></summary>

Für zwei Programme untersuchte ich Ereignisse des überwachten Ordnerzugriffs. Ich verglich die protokollierten Dateipfade mit den installierten Dateien und prüfte Authenticode-Signaturen, SHA-256-Prüfsummen, Prozesse und Autostarteinträge.

Eine Datei trug eine gültige MSI-Signatur, die andere war unsigniert. Während der Untersuchung der Datenträgerzugriffe blieb der Schutz aktiviert.

</details>

<details>
<summary><strong>05 · Linux-Dienste · VPN-Verbindung prüfen</strong></summary>

Ich prüfte die Python-Verwaltungsoberfläche und den VPN-Dienst getrennt. Nachdem ich die Konfiguration und die offenen Sockets kontrolliert hatte, bestätigte ich anhand der Protokolle den Datenverkehr eines Clients. Die Statistik-API lauschte ausschließlich auf der Loopback-Schnittstelle.

</details>

<details>
<summary><strong>06 · WinUI · Absturz in Nexus beheben</strong></summary>

Ein Download-Ereignis löste aus einem Hintergrundthread eine Änderung der Oberfläche aus. Ich verlagerte die Aktualisierung in die DispatcherQueue von WinUI. Der Download lief danach durch. Beim nächsten Test fiel ein separates Problem mit fehlenden Dateiendungen auf.

</details>

<details>
<summary><strong>07 · Hardware · Temperaturprüfung nach der Reparatur</strong></summary>

Der Hersteller tauschte Prozessor und Lüfter aus und aktualisierte das BIOS. Anschließend prüfte ich Temperatur, Takt und Lüfterverhalten unter Spielelast. Nach zehn Minuten lag die CPU bei 67 °C und rund 5,39 GHz. Die kurze Messung erlaubt keine Aussage zur Langzeitstabilität.

</details>

<details>
<summary><strong>08 · Einzelhandel · LED-Anzeige und Kassensystem</strong></summary>

**LED-Anzeige** — Nachdem jemand unbefugt den Text geändert hatte, half ich dem Inhaber, die Kontrolle zurückzugewinnen. Ich setzte die Zugangsdaten zurück, stellte die WLAN-Verbindung wieder her und prüfte die Anzeige nach einem Neustart. Für eine bessere Lesbarkeit passte ich Lauftempo und Helligkeit an.

**Olympia K100** — Ich richtete Warengruppen und PLU-Codes ein, korrigierte eine Artikelzuordnung und überprüfte die X- und Z-Berichte für den Kassenbetrieb.

</details>

<a name="part-103"></a>

## Projekte

<img width="100%" src="Assets/sp313/project-1.svg" alt="pm-orchestrator">

Ich entwickelte eine lokale Anwendung, die Aufgaben an spezialisierte KI-Agenten verteilt. Getrennte Git-Worktrees halten die Änderungen auseinander. Ein weiterer Agent prüft die Ergebnisse. Eine VS-Code-Erweiterung und ein Dashboard zeigen den Fortschritt.

In Version 0.3.1 testete ich parallele Python- und .NET-Abläufe, die Auswahl der Agenten und das Entladen von Modellen. **54 Regressionstests und 3 JavaScript-Tests bestanden.** Ich arbeite weiter an der Wiederaufnahme unterbrochener Aufgaben.

<img width="100%" src="Assets/sp313/project-2.svg" alt="Black Glass">

Ich entwickelte eine deutsch- und englischsprachige Oberfläche, die Windows-Version und Systemarchitektur erkennt und eine Vorschau für Designs, Hintergrundbilder und Symbole anzeigt.

Im ersten Durchlauf prüfte ich **104 Ressourcen**. Alle **6 Basistests und 12 WPF-Tests** bestanden. Installation, Reparatur und Wiederherstellung müssen noch auf beiden Windows-Versionen vollständig geprüft werden.

<img width="100%" src="Assets/sp313/project-3.svg" alt="ATLAS">

Ich passte Agent Office an, um mehrere KI-Anbieter zu koordinieren. Der Prototyp speichert den Bearbeitungsstand in SQLite, überträgt Änderungen an ein virtuelles 3D-Büro und kann kostenpflichtige Anfragen einschränken.

Die Anbindung der Anbieter im Livebetrieb und die Sprachsteuerung müssen noch durchgängig getestet werden.

<details>
<summary><strong>MACHINE · Lokale KI</strong></summary>

<img width="100%" src="Assets/sp313/project-4.svg" alt="MACHINE">

Ich programmierte eine Kommandozeilenanwendung mit dauerhafter Identität. Sie speichert Aufgaben in JSON und protokolliert Ereignisse in JSONL.

Start und Statusanzeige habe ich überprüft. Die Anwendung dient als Grundlage für längere automatisierte Abläufe.

</details>

<details>
<summary><strong>SENTINEL · Sicherheitsberichte</strong></summary>

<img width="100%" src="Assets/sp313/project-5.svg" alt="SENTINEL">

Ich entwarf ein modulares Berichtssystem und dokumentierte Anforderungen, Konfigurationsschemata und Architekturentscheidungen.

Die Python-Umgebung ist eingerichtet. Die Berichtsmodule sind in Entwicklung.

</details>

<details>
<summary><strong>ScriptHealth · Windows-Diagnose</strong></summary>

<img width="100%" src="Assets/sp313/project-6.svg" alt="ScriptHealth">

Für die Windows-Diagnose und -Wartung legte ich eine .NET-Projektstruktur mit getrennten Verzeichnissen für Quellcode, Tests, Skripte und Dokumentation an.

Die Struktur steht. Die Diagnosefunktionen müssen noch implementiert und getestet werden.

</details>

<details>
<summary><strong>Nexus · Downloadverwaltung</strong></summary>

<img width="100%" src="Assets/sp313/project-7.svg" alt="Nexus">

Ein Hintergrundthread aktualisierte die Oberfläche direkt und verursachte einen Absturz. Nachdem ich die Aktualisierung über den UI-Dispatcher leitete, lief der Download durch.

Beim nächsten Test fehlten bei einigen Dateien die Endungen. Diesen Fehler untersuche ich getrennt.

</details>

<details>
<summary><strong>IT Workshop · Servicedokumentation</strong></summary>

<img width="100%" src="Assets/sp313/project-8.svg" alt="IT Workshop">

Ich entwarf ein deutschsprachiges Projekttagebuch, das Symptome, Geräte, Arbeitsschritte, Zeitaufwand, Kosten und Ergebnisse erfasst.

Der Entwurf verbindet die Notizen zur Fehlersuche mit einem druckbaren Servicebericht. Der vollständige Export muss noch getestet werden.

</details>

<a name="part-178"></a>

## Sicherheitslabor

<img width="100%" src="Assets/sp313/tools.svg" alt="Windows, Ubuntu, Azure, PowerShell, Git, .NET">

Für mein Red-Team-Training nutze ich TryHackMe und eigene virtuelle Maschinen. Ich beschäftige mich mit Windows-Berechtigungen, Active Directory und Linux-Administration und vergleiche meine Beobachtungen mit Systemprotokollen und Paketmitschnitten.

- **Netzwerke** — Cisco Packet Tracer, Wireshark, VLANs, Subnetzplanung, DHCP und DNS
- **Virtualisierung** — VMware Workstation, Hyper-V, VirtualBox, Windows und Kali Linux
- **Automatisierung und Daten** — Python, PowerShell, Bash, SQL und MariaDB

---

**SP-313** · [Auf LinkedIn vernetzen](https://www.linkedin.com/in/seyed-pouria-kamali-443376183/)

<p align="center"><a href="https://github.com/SP-313/SP-313/blob/main/README.md">English</a> &nbsp; · &nbsp; <strong>Deutsch</strong> &nbsp; · &nbsp; <a href="https://github.com/SP-313/SP-313/blob/main/Persian.md">فارسی</a></p>
