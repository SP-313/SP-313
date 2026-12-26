<div align="center">

<img width="100%" alt="SP-313 · Systems Integration &amp; Red Team Lab" src="https://capsule-render.vercel.app/api?type=rect&amp;color=0:100F12,68:330A13,100:940D28&amp;height=158&amp;text=SP-313&amp;fontSize=62&amp;fontColor=FFFFFF&amp;fontAlignY=43&amp;desc=SYSTEMS%20INTEGRATION%20%20%2F%20%20RED%20TEAM%20LAB&amp;descSize=15&amp;descAlignY=73&amp;descColor=FFBCC5" />

# Seyed Pouria Kamali

**Industrial monitoring · Network troubleshooting · Red team training**

North Rhine-Westphalia, Germany &nbsp; / &nbsp; [LinkedIn](https://www.linkedin.com/in/seyed-pouria-kamali-443376183/)

[Total Safety](#industrial-monitoring) &nbsp; · &nbsp; [Troubleshooting](#troubleshooting) &nbsp; · &nbsp; [Engineering](#engineering-projects) &nbsp; · &nbsp; [Security lab](#security-lab)

</div>

I came to IT through industrial safety. At refineries across Europe, I worked on both sides of a monitoring system. I installed cameras and sensors in the field and operated the systems that crews relied on during a shift.

Today I'm retraining as a **Fachinformatiker für Systemintegration** at IBB in Recklinghausen. I build Windows diagnostic tools, administer Linux infrastructure and study red team techniques in controlled labs.

## Industrial monitoring

### Total Safety · Monitoring Systems
**2020 – January 2026** &nbsp; / &nbsp; Refineries and industrial sites across Europe

| Responsibility | My work on site |
| :--- | :--- |
| **Installation and networking** | Installed cameras and chemical sensors and worked on the network connections between field equipment and monitoring systems. |
| **System operation and troubleshooting** | Operated monitoring systems, investigated technical problems independently and worked on restoring normal operation. |
| **Gas monitoring** | Performed gas analysis and monitored conditions during industrial work. |
| **Safety supervision** | Served on fire watch and safety watch, coordinated assigned personnel and supervised work in progress. |

The most useful habit I brought from the field is to check the entire chain. A technician can see a connected device while the operator still needs a usable signal. I apply the same test to a network service from the user's side.

## Troubleshooting

### 01 &nbsp; / &nbsp; Windows 11 · When DNS tests disagree

Chrome and Steam lost connectivity while existing sessions in other applications kept working. A reboot restored access but also erased the conditions I needed to investigate.

| Test | Observation |
| :--- | :--- |
| Direct DNS lookup | `nslookup` returned an address. |
| Application request | `curl` failed during name resolution. |
| Same HTTPS request with the address supplied | The server returned `HTTP 200`. |
| Recovery | Connectivity returned after I closed MSI Center, restarted two related services and cleared the DNS cache. |

**Finding** — The HTTPS path still worked when I supplied the address. Changing several things during recovery left the exact cause open.

### 02 &nbsp; / &nbsp; Windows networking · Capturing intermittent UDP failures

In a separate series of incidents, Windows logged TCP/IP event `4266` even though snapshots showed relatively few UDP endpoints. I built a PowerShell monitoring setup to capture the next failure while it was happening.

- Scheduled three tasks to collect network health, UDP endpoint changes and Windows socket traces.
- Recorded DNS, HTTPS and ping results alongside process and port information.
- Preserved incident traces, JSONL logs and a SHA-256 file manifest for later review.

**Result** — I verified that the monitoring tasks resumed after a restart and captured an incident trace. The evidence let me compare failures across sessions without relying on screenshots alone.

### 03 &nbsp; / &nbsp; Azure · From an SSH timeout to a working Linux host

I deployed Ubuntu 24.04 on an ARM64 VM. The first SSH attempt timed out before authentication. I checked the destination against the Azure network interface, found that the VM only had a private address and attached a public IP. I then verified SSH access using a key.

I disabled direct root and password login over SSH, configured UFW and Fail2ban, and checked the effective SSH settings. A separate Cost Management API query showed which resources generated charges. The VM and P6 disk were on free meters, while the static IPv4 address accrued an hourly charge.

<details>
<summary><strong>04 &nbsp; / &nbsp; Endpoint security · Investigating Defender alerts</strong></summary>

I reviewed Controlled Folder Access events for two desktop utilities. I compared the paths in the event log with installed files, checked Authenticode signatures and SHA-256 hashes, and reviewed process and startup entries.

One file carried a valid MSI signature. The other was unsigned. I kept the protection in place while investigating why the applications had requested disk access.

</details>

<details>
<summary><strong>05 &nbsp; / &nbsp; Linux services · Verifying VPN connectivity</strong></summary>

I checked a Python management panel and its VPN service separately. The panel was responding, but that alone could not confirm a working client connection. I validated the service configuration, checked listening sockets and confirmed that the service accepted traffic from a client. I also verified that the statistics API listened only on the loopback interface.

</details>

<details>
<summary><strong>06 &nbsp; / &nbsp; WinUI · Fixing a crash in Nexus</strong></summary>

A download event triggered a UI update from a background thread. I moved the UI changes onto the WinUI dispatcher queue and verified that a download completed. The next test exposed a separate filename issue with missing extensions.

</details>

<details>
<summary><strong>07 &nbsp; / &nbsp; Hardware · Checking thermal stability after repair</strong></summary>

After the vendor replaced a faulty CPU and fan and updated the BIOS, I checked temperatures, clock speed and fan response under a gaming workload. The CPU measured 67 °C at about 5.39 GHz after ten minutes. This was a short post-repair check.

</details>

<details>
<summary><strong>08 &nbsp; / &nbsp; Retail IT · LED controller recovery and POS setup</strong></summary>

**LED display** — After an unauthorized message change, I helped the shop owner regain control, reset access credentials, restored Wi-Fi connectivity and tested the display after a power cycle. I adjusted scroll speed and brightness to improve legibility.

**Olympia K100** — I configured product categories and price look-up codes, corrected an item assignment and reviewed X and Z reports for daily operation.

</details>

## Engineering projects

### pm-orchestrator &nbsp; / &nbsp; Developer tooling

**Python · Git worktrees · MCP · Ollama · VS Code**

I built a local orchestrator to assign coding tasks to specialist agents, keep changes in separate Git worktrees and route results to an independent reviewer. The editor extension and dashboard make it possible to follow work across projects.

For **v0.3.1**, I tested Python and .NET workflows in parallel, specialist selection and model unloading. The recorded test run passed **54 regression tests and 3 JavaScript tests**. I also worked on recovery for interrupted worktrees.

### Black Glass &nbsp; / &nbsp; Windows customization

**C# · WPF · Windows 10 and 11 · English and German UI**

I built a desktop interface that detects the Windows version and architecture and previews themes, wallpapers and icons. The first validation pass checked **104 assets** and passed **6 baseline tests and 12 WPF tests**.

The release work focuses on a single offline installer, repair and rollback. Full installation and removal still need end-to-end verification on both Windows versions.

### ATLAS &nbsp; / &nbsp; Cloud AI coordination

**Node.js · SQLite · Server-sent events · Agent Office**

I adapted Agent Office to explore how multiple AI providers can work on a shared task. The prototype stores workflow state in SQLite, streams progress to a 3D office interface and includes controls for restricting paid requests. Live provider and voice workflows still need end-to-end testing.

### Additional builds

| Project | Current scope |
| :--- | :--- |
| **MACHINE** | Built a Python CLI with persistent identity, mission tracking, JSON state and a JSONL event history. Verified startup and status reporting. |
| **SENTINEL** | Defined a modular security reporting framework, set up a Python environment and documented configuration schemas, architecture decisions and requirements. |
| **ScriptHealth** | Started a .NET solution for Windows diagnostics and maintenance with separate source, test, script and documentation directories. |
| **IT Workshop** | Designed a German-language project journal for recording symptoms, equipment, repair steps, time, cost and results. |

## Security lab

**Red team training** is my current security focus. I use TryHackMe and personal virtual machines to study Windows permissions, Active Directory and Linux administration. I also look at what defenders can verify from host logs and network captures.

| Practice area | Environment |
| :--- | :--- |
| Network design and packet analysis | Cisco Packet Tracer, Wireshark, VLANs, subnetting, DHCP and DNS |
| Virtualization | VMware Workstation, Hyper-V, VirtualBox, Windows and Kali Linux |
| Systems and automation | Ubuntu, Windows 11, PowerShell, Bash, Python, SQL and MariaDB |

---

**Based in NRW, Germany** &nbsp; · &nbsp; [Connect on LinkedIn](https://www.linkedin.com/in/seyed-pouria-kamali-443376183/)
