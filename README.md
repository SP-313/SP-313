<p align="center"><strong>English</strong> &nbsp; · &nbsp; <a href="https://github.com/SP-313/SP-313/blob/main/Deutsch.md">Deutsch</a> &nbsp; · &nbsp; <a href="https://github.com/SP-313/SP-313/blob/main/Persian.md">فارسی</a></p>

<p align="center">
  <img width="100%" src="Assets/sp313/header.png" alt="SP-313 · Red Team Lab"/>
</p>

# Seyed Pouria Kamali

**Industrial monitoring · IT systems integration · Red team training**<br>
North Rhine-Westphalia, Germany · [LinkedIn](https://www.linkedin.com/in/seyed-pouria-kamali-443376183/)

[Field experience](#field-experience) · [Troubleshooting](#troubleshooting) · [Projects](#projects) · [Security lab](#security-lab)

I came to IT through industrial safety. At refineries across Europe, I installed cameras and chemical sensors, worked on their network connections and operated the monitoring systems that crews relied on during their shifts.

I'm currently training as an **IT systems integration specialist** at IBB in Recklinghausen. I build Windows diagnostic tools, manage Linux servers and study security in controlled labs.

## Field experience

### Total Safety · Industrial Monitoring Systems

**2020 – January 2026** · European refineries and industrial sites

- **Field equipment** — Installed cameras and chemical sensors, connected equipment to the network and investigated monitoring faults on site.
- **Operations** — Operated monitoring systems, performed gas analysis and monitored conditions during industrial work.
- **Supervision** — Coordinated personnel, supervised work in progress and carried out fire watch and safety watch duties.

<img width="100%" src="Assets/sp313/monitoring.svg" alt="Illustrative signal path from field equipment through a network to an operator display">

One lesson from the field still shapes how I troubleshoot. A camera can be connected while the operator still has no usable picture. I check the result at the point where someone relies on it.

## Troubleshooting

### 01 · Windows 11 · When DNS tests disagree

Chrome and Steam lost connectivity while other apps stayed connected. A reboot restored access but erased the conditions I needed to investigate.

`nslookup` returned an address. The same hostname failed in `curl`. I repeated the HTTPS request with the address supplied explicitly.

<img width="100%" src="Assets/sp313/terminal.svg" alt="Diagnostic result · HTTPS returned HTTP 200 with the address supplied">

That isolated a difference in name resolution. Connectivity returned after I closed MSI Center, restarted two related services and cleared the DNS cache. Because I changed several things at once, I couldn't attribute the recovery to one of them.

<details>
<summary><strong>02 · Capturing intermittent UDP failures with PowerShell</strong></summary>

In a separate series of incidents, Windows logged TCP/IP event `4266` even though snapshots showed relatively few UDP endpoints. I built a PowerShell monitoring setup to capture the next failure while it was happening.

- Scheduled three tasks to collect network health, UDP endpoint changes and Windows socket traces.
- Checked IPv4 and IPv6 settings and recorded DNS, HTTPS and ping results alongside process and port information.
- Preserved Windows ETW traces in ETL files, JSONL logs and a SHA-256 file manifest for later review.

**Result** — I verified that the monitoring tasks resumed after a restart and captured an incident trace. The evidence let me compare failures across sessions without relying on screenshots alone.

</details>

<details>
<summary><strong>03 · Azure ARM64 deployment, SSH recovery and billing</strong></summary>

I deployed Ubuntu 24.04 on an ARM64 VM. The first SSH attempt timed out before authentication. I checked the destination against the Azure network interface, found that the VM only had a private address and attached a public IP. I then verified SSH access using a key.

I disabled direct root and password login over SSH, configured UFW and Fail2ban, and checked the effective SSH settings. A separate Cost Management API query showed which resources generated charges. The VM and P6 disk were on free meters, while the static IPv4 address accrued an hourly charge.

</details>

<details>
<summary><strong>04 · Endpoint security · Investigating Defender alerts</strong></summary>

I reviewed Controlled Folder Access events for two desktop utilities. I compared the paths in the event log with installed files, checked Authenticode signatures and SHA-256 hashes, and reviewed process and startup entries.

One file carried a valid MSI signature. The other was unsigned. I kept the protection in place while investigating why the applications had requested disk access.

</details>

<details>
<summary><strong>05 · Linux services · Verifying VPN connectivity</strong></summary>

I checked a Python management panel and its VPN service separately. The panel was responding, but that alone could not confirm a working client connection. I validated the service configuration, checked listening sockets and confirmed that the service accepted traffic from a client. I also verified that the statistics API listened only on the loopback interface.

</details>

<details>
<summary><strong>06 · WinUI · Fixing a crash in Nexus</strong></summary>

A download event triggered a UI update from a background thread. I moved the UI changes onto the WinUI dispatcher queue and verified that a download completed. The next test exposed a separate filename issue with missing extensions.

</details>

<details>
<summary><strong>07 · Hardware · Checking thermal stability after repair</strong></summary>

After the vendor replaced a faulty CPU and fan and updated the BIOS, I checked temperatures, clock speed and fan response under a gaming workload. The CPU measured 67 °C at about 5.39 GHz after ten minutes. This was a short post-repair check.

</details>

<details>
<summary><strong>08 · Retail IT · LED controller recovery and POS setup</strong></summary>

**LED display** — After an unauthorized message change, I helped the shop owner regain control, reset access credentials, restored Wi-Fi connectivity and tested the display after a power cycle. I adjusted scroll speed and brightness to improve legibility.

**Olympia K100** — I configured product categories and price look-up codes, corrected an item assignment and reviewed X and Z reports for daily operation.

</details>

## Projects

<img width="100%" src="Assets/sp313/project-1.svg" alt="pm-orchestrator · Developer tooling · Python / MCP / Git worktrees">

I built a local orchestrator that assigns tasks to specialist agents, separates changes in Git worktrees and routes results to an independent reviewer. A VS Code extension and dashboard track the work.

In v0.3.1 I tested parallel Python and .NET workflows, specialist selection and model unloading. **54 regression tests and 3 JavaScript tests passed.** Recovery after interrupted work is an ongoing focus.

<img width="100%" src="Assets/sp313/project-2.svg" alt="Black Glass · Windows desktop · C# / WPF / Windows 10 + 11">

I built a bilingual English and German interface that detects the Windows version and architecture and previews themes, wallpapers and icons.

The first pass checked **104 assets**. All **6 baseline tests and 12 WPF tests** passed. Full installation, repair and rollback still need verification on both Windows versions.

<img width="100%" src="Assets/sp313/project-3.svg" alt="ATLAS · Cloud AI coordination · Node.js / SQLite / SSE">

I adapted Agent Office to coordinate AI providers. The prototype saves workflow state in SQLite, streams updates to a 3D office and includes controls for restricting paid requests.

Live provider integration and voice workflows still need end-to-end testing.

<details>
<summary><strong>MACHINE · Local AI foundation</strong></summary>

<img width="100%" src="Assets/sp313/project-4.svg" alt="MACHINE · Local AI foundation · Python / JSON / JSONL">

I built a CLI that keeps a persistent identity, stores missions in JSON and records events in a JSONL history.

I verified startup and status reporting. The CLI provides a foundation for experimenting with longer-running tasks.

</details>

<details>
<summary><strong>SENTINEL · Security reporting</strong></summary>

<img width="100%" src="Assets/sp313/project-5.svg" alt="SENTINEL · Security reporting · Python / Configuration schemas">

I defined a modular reporting framework and documented its requirements, configuration schemas and architecture decisions.

I set up the Python environment. The reporting modules are still in development.

</details>

<details>
<summary><strong>ScriptHealth · Windows diagnostics</strong></summary>

<img width="100%" src="Assets/sp313/project-6.svg" alt="ScriptHealth · Windows diagnostics · .NET / Windows">

I set up a .NET solution for Windows diagnostics and maintenance with separate source, test, script and documentation directories.

The solution structure is in place. Diagnostic features still need implementation and testing.

</details>

<details>
<summary><strong>Nexus · Download manager</strong></summary>

<img width="100%" src="Assets/sp313/project-7.svg" alt="Nexus · Download manager · WinUI / DispatcherQueue">

I traced a crash to a background download event that updated the interface. Moving that update onto the UI dispatcher let the download finish.

The next test exposed a separate filename issue with missing extensions.

</details>

<details>
<summary><strong>IT Workshop · Service documentation</strong></summary>

<img width="100%" src="Assets/sp313/project-8.svg" alt="IT Workshop · Service documentation · German UI / Project journal">

I designed a German-language journal around the information I need after a repair, from symptoms and equipment to time, cost and results.

The design links troubleshooting notes to a printable service report. The complete export workflow still needs testing.

</details>

## Security lab

<img width="100%" src="Assets/sp313/tools.svg" alt="Windows, Ubuntu, Azure, PowerShell, Git and .NET">

I use TryHackMe and personal virtual machines for red team training. I study Windows permissions, Active Directory and Linux administration, then compare what I observe with host logs and packet captures.

- **Networks** — Cisco Packet Tracer, Wireshark, VLANs, subnetting, DHCP and DNS
- **Virtualization** — VMware Workstation, Hyper-V, VirtualBox, Windows and Kali Linux
- **Automation and data** — Python, PowerShell, Bash, SQL and MariaDB

---

**SP-313** &nbsp; / &nbsp; [Connect on LinkedIn](https://www.linkedin.com/in/seyed-pouria-kamali-443376183/)

<p align="center"><strong>English</strong> &nbsp; · &nbsp; <a href="https://github.com/SP-313/SP-313/blob/main/Deutsch.md">Deutsch</a> &nbsp; · &nbsp; <a href="https://github.com/SP-313/SP-313/blob/main/Persian.md">فارسی</a></p>
