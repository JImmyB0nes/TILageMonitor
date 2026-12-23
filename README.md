<p align="center">
  <picture>
    <source media="(max-width: 600px) and (prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/JImmyB0nes/TILageMonitor/main/docs/brand/banner-narrow-dark.svg">
    <source media="(max-width: 600px)" srcset="https://raw.githubusercontent.com/JImmyB0nes/TILageMonitor/main/docs/brand/banner-narrow-light.svg">
    <source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/JImmyB0nes/TILageMonitor/main/docs/brand/banner-dark.svg">
    <img src="https://raw.githubusercontent.com/JImmyB0nes/TILageMonitor/main/docs/brand/banner-light.svg" alt="TI-Lage Monitor. The gematik TI status and your local connector in the Windows tray. Runs locally, no login." width="100%">
  </picture>
</p>

<p align="center">
  <a href="https://github.com/JImmyB0nes/TILageMonitor/releases/latest"><img src="https://img.shields.io/github/v/release/JImmyB0nes/TILageMonitor?style=flat-square&labelColor=2b2e36&color=ff6a33&label=release" alt="Latest release"></a>
  <a href="https://github.com/JImmyB0nes/TILageMonitor/releases"><img src="https://img.shields.io/github/downloads/JImmyB0nes/TILageMonitor/total?style=flat-square&labelColor=2b2e36&color=ff6a33&label=downloads" alt="Release downloads"></a>
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-ff6a33?style=flat-square&labelColor=2b2e36" alt="Windows: 10 | 11">
  <img src="https://img.shields.io/badge/.NET-10-ff6a33?style=flat-square&labelColor=2b2e36&logo=dotnet&logoColor=white" alt=".NET: 10">
  <a href="https://github.com/JImmyB0nes/TILageMonitor/actions/workflows/ci.yml"><img src="https://img.shields.io/github/actions/workflow/status/JImmyB0nes/TILageMonitor/ci.yml?branch=main&style=flat-square&labelColor=2b2e36&label=CI" alt="CI status"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-ff6a33?style=flat-square&labelColor=2b2e36" alt="license: MIT"></a>
  <a href="https://git.jimmybones.de/jimmybones/TILageMonitor"><img src="https://img.shields.io/badge/mirror-Forgejo-ff6a33?style=flat-square&labelColor=2b2e36&logo=forgejo&logoColor=white" alt="mirror: Forgejo"></a>
  <img src="https://komarev.com/ghpvc/?username=JImmyB0nes&repo=TILageMonitor&label=views&color=ff6a33&style=flat-square" alt="README views">
</p>

<p align="center">
  <a href="#features">Features</a> ·
  <a href="#installation">Installation</a> ·
  <a href="#connector">Connector</a> ·
  <a href="#security-and-privacy">Security</a> ·
  <a href="#faq-and-troubleshooting">FAQ</a> ·
  <a href="#development">Development</a>
</p>

> [!IMPORTANT]
> **Not an official gematik product.** TI-Lage Monitor is an independent community app by Randy Carter (R.C.). The [gematik TI status portal](https://fachportal.gematik.de/ti-status#TI-Anschluss) remains authoritative.

## At a glance

| Light mode | Dark mode |
|:---:|:---:|
| ![Main window in light mode](docs/assets/screenshot-light.png) | ![Main window in dark mode](docs/assets/screenshot-dark.png) |

<p align="center">
  <a href="#connector"><img src="docs/assets/konnektor-uebersicht-dark.png" alt="Connector window, overview (preview with demo data)" width="820"></a><br>
  <sub>Connector window, preview with demo data. The screenshots show the German interface; the app is also available in English.</sub>
</p>

The Telematikinfrastruktur (TI) is the network that connects German medical practices, pharmacies and hospitals. TI-Lage Monitor shows the current status of **seven TI services** as a tray traffic light and in a Fluent main window, including incident reports, toasts and a **14-day history**. The **local connector (Konnektor)** can be added as an option: SDS, VPN TI/SIS, cards, terminals, PIN status and live events. Everything runs **locally** on Windows, without a login and without a cloud.

**X** or minimize sends the app to the tray, where monitoring continues. Only **Exit** closes it.

## Why TI-Lage Monitor?

- **Local and private:** public gematik APIs, no account, no sync cloud
- **Always in view:** tray traffic light and toasts, with no portal tab to keep open
- **14-day history:** overview, hours and events on one set of data, with an incident report as CSV
- **Connector is optional:** inventory and monitoring on the local network, following gemSpec_Kon
- **Stays up to date:** GitHub releases with SHA-256 verification and optional automatic installation

## Features

| Feature | What it does |
| --- | --- |
| **Tray traffic light** | Green, amber, red or no data in the notification area |
| **7 TI services** | eRezept, ePA, KIM, WANDA, OGD, VSDM, TI access |
| **Windows toasts** | Clickable notifications that jump to the right place, with global and per-service filters |
| **14-day history** | Overview, hours and events with KPIs, focus chips and a timeline |
| **CSV incident report** | From the history window: semicolon CSV, UTF-8 with BOM, ready for Excel |
| **Messages** | Current incidents and notices in the main window, with long text wrapped |
| **Connector** | SDS, VPN TI/SIS, cards, terminals, certificates, PIN status, CETP events, 14-day connector history, expiry and PIN warnings |
| **Update check** | Checks GitHub releases, verifies SHA-256 and can install silently |
| **Fluent interface** | Light and dark mode, language, autostart, start in the tray |
| **Settings** | Cards for language, appearance, startup, updates, notifications and connector |

**Status colours**

| Status | Meaning |
| --- | --- |
| 🟢 **Green** | Monitored services are available |
| 🟠 **Amber** | Restriction or partial outage |
| 🔴 **Red** | Full outage or critical incident |
| ⚪ **No data** | API not reachable, or nothing fetched yet |

The situation (tilage **v2**), incidents (**v1**) and outages (**v1**) come from `ti-lage.prod.ccs.gematik.solutions`. Requests follow the gematik schedule with an offset (`:01`, `:06`, `:11`, …). After **three consecutive** API errors the API counts as unreachable until a request succeeds again.

## Installation

1. Download the [latest version](https://github.com/JImmyB0nes/TILageMonitor/releases/latest) (`TILageMonitor-*-Setup.exe`) and compare the SHA-256 checksum (`checksums.txt`).
2. Run the setup and finish the installation.
3. Optionally set autostart, theme, language, updates and connector under **Settings**.

> [!TIP]
> The installer works offline and includes .NET 10 and the Windows App SDK (win-x64, self-contained). Silent automatic installation can be switched on under **Settings → Updates**. Downloads come only from GitHub addresses and are verified with **SHA-256**.

> [!WARNING]
> The EXE is currently **unsigned** unless a signing certificate is configured in the release workflow. Windows SmartScreen may show a warning. Details and signing plan: [SIGNING.md](SIGNING.md).

### Usage

| Action | Effect |
| --- | --- |
| Left-click the tray icon | Show or hide the main window |
| Close (X) / minimize | Tray only, monitoring continues |
| Right-click → Notifications | Toasts on or off globally |
| **Refresh** | Reload the TI status now |
| **History** | 14-day history, with CSV export in the history window |
| **Connector** | Open the connector window |
| **Settings** | Language, theme, autostart, updates, filters, connector behaviour |
| **gematik** | Open the portal in the browser |
| **Exit** | Close the app |

## 14-day history

Three segments share the same data: **Overview | Hours | Events**.

| Element | Content |
| --- | --- |
| **KPI** | Today · 14 days (affected days) · availability % |
| **Focus chips** | All services or a single one, as rows or large day tiles |
| **Timeline** | Cards with status bars; a click zooms into hours or marks events |
| **CSV export** | Incident report as semicolon CSV (UTF-8 with BOM) |
| **Sources** | gematik incidents and outages (even while the PC was off) and local snapshots (`history.json`) for online hours |

> [!NOTE]
> Grey tiles or hours mean there is neither a local snapshot nor an API report. Future hours stay grey. While the incident API is reachable, hours that have begun without an incident count as available (green).

| Control | Effect |
| --- | --- |
| Filter chip | Narrow down rows and events |
| Day tile | Zoom into hours |
| Event / affected hour | Zoom, or jump to the **Events** segment |
| Esc / Back | Return to the day overview |

## Connector

The app can read the **local TI connector** through the SOAP interfaces defined by [gemSpec_Kon](https://fachportal.gematik.de/) / api-telematik OPB5. This covers connectors that follow this contract, typically **RISE**, **secunet** and **KoCoBox**. Set it up under **Connector** in the main window, in the tray menu or in **Settings**.

Background monitoring is **read-only** (inventory, status, certificate expiry, events). PIN actions are off by default (Settings → "Allow PIN management") and even then only start when you trigger them in the connector window. PIN and PUK are entered **only on the card terminal**, and the app never sees them. Insured persons' data on the eGK (`ReadVSD`) is never read automatically.

### What it looks like

> Previews with **demo data**. Practice, people, card numbers and telematics IDs are invented. Layout, colours and texts match the connector window from version 3.2 on.

<table>
  <tr>
    <td width="50%"><img src="docs/assets/konnektor-uebersicht-light.png" alt="Overview in light mode"></td>
    <td width="50%"><img src="docs/assets/konnektor-karten.png" alt="Cards with detail view and PIN state"></td>
  </tr>
  <tr>
    <td><b>Overview</b><br><sub>Connector state, key figures (reachability, VPN TI/SIS, live events), inserted card and basics from <code>connector.sds</code>, including clock drift.</sub></td>
    <td><b>Cards</b><br><sub>SMC-B, HBA and eGK with state dot and certificate bar; detail view with properties, certificates, PIN table and actions such as OCSP check and QES test signature.</sub></td>
  </tr>
  <tr>
    <td><img src="docs/assets/konnektor-zertifikate.png" alt="Certificates with days left and expiry calendar"></td>
    <td><img src="docs/assets/konnektor-verbindung.png" alt="Connection settings"></td>
  </tr>
  <tr>
    <td><b>Certificates</b><br><sub>Days left per certificate with warning levels at 90/30/7 days; the <b>expiry calendar (.ics)</b> brings all dates to Outlook with reminders.</sub></td>
    <td><b>Connection</b><br><sub>Address, client certificate (P12) and call context; switches for monitoring, event subscriptions and local history.</sub></td>
  </tr>
</table>

### What is read

| Area | Source | Content |
| --- | --- | --- |
| Connector | `connector.sds` | Vendor, product, PTV, firmware/hardware, offered services and versions, TLS requirement |
| Operating state | `EventService.GetResourceInformation` | VPN TI and VPN SIS online/offline, active error states (`EC_*`) |
| Card terminals | `EventService.GetCardTerminals` | Name, CtId, IP, MAC, slots, connected yes/no |
| Cards | `EventService.GetCards` | SMC-B / SM-B / HSM-B, HBA, eGK, gSMC-KT: holder, ICCSN, slot, expiry date |
| PIN status | `CardService.GetPinStatus` | verified, transport PIN, blocked, disabled, attempts left |
| Certificates | `CertificateService.ReadCardCertificate` | C.AUT, C.ENC, C.SIG, C.QES: expiry, issuer, telematics ID, role |
| QES test signature | `SignatureService.GetJobNumber` / `SignDocument` | only on request: test signature with the HBA (PIN.QES on the terminal) |
| Clock | HTTP `Date` header of every response | Drift of the connector clock against the PC |
| Live events | EventService subscription + **CETP** | `CARD/INSERTED`, `CARD/REMOVED`, `CT/CONNECTED`, `CT/DISCONNECTED`, `CERT/CARD/STATUS` |

**TLS:** HTTPS access to the connector uses BouncyCastle (TLS 1.2, optionally 1.3) with **Brainpool** (P-256/P-384/P-512) and **RSA** or NIST curves. The client system certificate (P12) is kept in memory only, and the full chain is sent. On the first connection the app shows the SHA-256 fingerprint of the connector certificate and **pins** it after you confirm. If the SDS or the settings require TLS, the event sink uses TLS too (CETP1: the app is the TLS server, the connector the TLS client).

**Background toasts (can be switched off):** connector unreachable, TI VPN offline, error states, terminal disconnected, no SMC-B inserted, transport PIN.

**New (unreleased):**
- **MQTT with one device per practice** and an app **heartbeat** (Last Will, `app_lebenszeichen`).
- **Overview:** timeline of the last 24 hours (reachable, VPN TI/SIS, SMC-B, HBA) and a small trend curve in the "Reachable" tile.
- **Clickable key figures in the header:** reachable, VPN TI, VPN SIS and live events open an explanation with causes and next steps; cards and terminals jump to their section.
- **Certificates** sorted by urgency, with the expiry bar scaled to 5 years.
- **Card details** as a calm two-column list, with a copy button for ICCSN and telematics ID.
- **Empty states** with an illustration and a next step; calmer status colours in light mode (Tailwind tones).
- **gSMC-KT included:** the device cards of the card terminals appear under **Certificates** next to SMC-B and HBA, with days left, terminal name and expiry warning (90/30/7 days) including a toast.
- **Home Assistant:** after every poll, reachability, VPN TI/SIS, live events, cards, terminals, SMC-B PIN and the remaining lifetime of SMC-B, HBA, gSMC-KT and client system certificate go to Home Assistant as sensors. Several practices stay separate in one instance through their name (see below).
- Reworked look: line icons instead of font glyphs, flat status badges with a state dot, a clearer display of the inserted card, and the **Connection** section is no longer collapsed.

**New in 3.2:**
- **New connector window** in Fluent style: header with state and key figure tiles, navigation with counters, detail views with property tiles and PIN table, certificate tiles with days left.
- **Reminder to unlock the SMC-B:** a toast appears after the app starts (PC restart) and after the connector is reachable again (power failure, restart) if the SMC-B is not PIN-verified. Its button opens the connector window and starts PIN entry on the card terminal (requires "Allow PIN management").
- **Expiry calendar:** export all certificate expiry dates under **Certificates** as an `.ics` file for Outlook or another calendar, as all-day events with reminders 90, 30 and 7 days ahead. Importing again updates the events instead of duplicating them.
- **QES test signature:** a button on the HBA checks whether qualified signing really works (`SignatureService.GetJobNumber` + `SignDocument`, CAdES over a test text, PIN.QES on the card terminal), not just whether the card is inserted.
- **Clock drift:** every poll compares the connector clock with the PC clock (HTTP `Date` header). From 2 minutes there is a warning, from 5 minutes an error, because wrong clocks break TLS and signatures. The value is also shown in the overview and in the report.
- Fixes: certificates that were read no longer disappear after the next background poll, the fallback without a user ID applies to the whole poll, C.QES of newly inserted cards is read at once, and the event sink stops more reliably.

**New in 3.1:**
- **Certificate expiry warning** for SMC-B, HBA and the client system certificate (P12) in three levels, 90, 30 and 7 days ahead, plus "expired". Each level is reported exactly once per certificate, even across restarts. The days left are listed under **Certificates**.
- **PIN status warning:** SMC-B not unlocked (for example after a connector restart), PIN blocked, or only one attempt left (`GetPinStatus`). Only changes of state are reported.
- **Event toasts** for `CARD/REMOVED` and `CT/DISCONNECTED` (optionally also `CARD/INSERTED` and `CT/CONNECTED`), filterable by event and card type (SMC-B, HBA). The eGK is never reported.
- **Connector history (14 days)** in the new **History** tab: reachable yes/no, VPN TI, VPN SIS, SMC-B and HBA inserted, as day tiles with an hourly view.
- **Readable error messages:** gematik error codes (GERROR) appear with plain text from gemSpec_Kon, for example `4004` (invalid client ID) or `4204` (client system in the call context could not be authenticated).
- **Automatic reconnect** with exponential backoff (15 s up to 5 min, with jitter). After a connector restart, `connector.sds` is read again and the event subscriptions are renewed.

**Actions on SMC-B and HBA** (only on request and only if **"Allow PIN management"** is on in the settings; default: off): verify PIN, change PIN or transport PIN, unblock with PUK, check certificate online (OCSP). Enabling or disabling the PIN is offered only if the connector provides CardService 8.2 or later. HBA-qSig and comparable predecessors typically show PIN.QES only.

<details>
<summary><strong>Setup step by step</strong></summary>

1. **Open the connector window** (button in the main window, tray or settings).
2. **Enter the address:** IP or host name, optionally with a port (for example `192.168.1.10` or `10.0.0.5:8443`). TLS (https) normally stays on.
3. **Client certificate:** the `.p12`/`.pfx` file of the client system and its password. The certificate must be registered for this client system in the connector administration.
4. **Call context** from the information model: **client ID (Mandant)**, **client system ID**, **workplace ID**. The **user ID** can be chosen freely (for example the initials of the HBA holder) and is not created in the connector. It is needed when HBA access fails with `4003 Keine User-ID angegeben`. The XSD allows up to 64 characters. In practice many connectors (RISE in particular) accept only `A-Z`, `a-z`, `0-9`, `-` and `_`. The app warns about dots or spaces but does not block saving; the connector may still answer `4000 Syntaxfehler`.
5. **Permissions in the information model:** client system and workplace must exist, the client system certificate must be assigned, and the workplace must be allowed to use the required services (EventService, CardService, CertificateService).
6. **Save and connect.** The fingerprint appears on the first TLS handshake. Compare it with the one shown in the connector administration and only then **trust** it.
7. **Event subscriptions** (optional): the app listens on a local TCP port from **48150** (or the next free ports if it is taken). The Windows firewall must allow incoming connections **from the connector** on this port. The sink accepts only the resolved connector IP. Without a subscription the app polls at the configured interval (default 5 minutes).
8. Monitoring, event subscriptions, local connector history (14 days) and the certificate warning period can be set under **Settings** or in the **Connection** tab.

The diagnostic log and the copied report contain **no passwords**.

</details>

<details>
<summary><strong>Home Assistant: monitoring several connectors</strong></summary>

There are two ways (**Connection → Home Assistant**):

- **MQTT (recommended):** every practice becomes its own **device** with fixed sensors that can be renamed (MQTT discovery). If the PC is off or the app is closed, the broker reports **"unavailable"** at once through the *Last Will*. You need an MQTT broker (for example the Mosquitto add-on) and the MQTT integration. Enter broker, port (1883, or 8883 with TLS), user and password in the app.
- **REST API:** only the address (for example `http://homeassistant.local:8123` or the Nabu Casa URL) and a **long-lived access token** (Profile → Security). Simple, but the sensors cannot be edited in Home Assistant and reappear after a restart only with the next poll.

Then **test the connection**, set the **practice name** (it forms the entity prefix; empty = holder of the SMC-B) and choose **Save & connect**.

Every practice then provides, among others:

| Entity | Content |
| --- | --- |
| `binary_sensor.tilage_<praxis>_erreichbar` | Connector reachable (`connectivity`) |
| `binary_sensor.tilage_<praxis>_vpn_ti` / `_vpn_sis` | VPN TI / VPN SIS online |
| `binary_sensor.tilage_<praxis>_live_ereignisse` | Event subscription active |
| `binary_sensor.tilage_<praxis>_smcb_gesteckt` | SMC-B inserted |
| `sensor.tilage_<praxis>_status` | `ok`, `warnung` (warning), `stoerung` (fault), `nicht_erreichbar` (unreachable) |
| `sensor.tilage_<praxis>_karten` / `_terminals` / `_betriebsfehler` | Number of inserted cards, connected terminals, active error states |
| `sensor.tilage_<praxis>_smcb_pin` | PIN state of the SMC-B |
| `sensor.tilage_<praxis>_smcb_<iccsn>_ablauf` | Days left, SMC-B (attributes: `gueltig_bis`, `inhaber`, `terminal`, `iccsn`) |
| `sensor.tilage_<praxis>_hba_<iccsn>_ablauf` | Days left, HBA |
| `sensor.tilage_<praxis>_smckt_<iccsn>_ablauf` | Days left, gSMC-KT of the card terminal |
| `sensor.tilage_<praxis>_clientsystem_ablauf` | Days left, client system certificate |
| `sensor.tilage_<praxis>_letzter_abruf` | Time of the last poll |
| `sensor.tilage_<praxis>_app_lebenszeichen` | Time of the last message from the app (attributes: `rechner`, `version`) |

`<praxis>` is the practice name and `<iccsn>` the last six digits of the card number. The entity names are German in every language. Removed cards are set to `unavailable`. Example automation:

```yaml
trigger:
  - platform: numeric_state
    entity_id:
      - sensor.tilage_praxis_mueller_smcb_083818_ablauf
    below: 60
action:
  - service: notify.notify
    data:
      message: "{{ state_attr(trigger.entity_id, 'friendly_name') }}: {{ trigger.to_state.state }} days left"
```

**Watching the heartbeat:** reports when a practice app has sent nothing for 15 minutes (PC off, app closed). Works with REST and MQTT:

```yaml
template:
  - binary_sensor:
      - name: "TI-Lage practice app running"
        device_class: running
        state: >
          {{ (now() - as_datetime(states('sensor.tilage_praxis_mueller_app_lebenszeichen'))).total_seconds() < 900 }}
```

With MQTT, all sensors of a practice also become **"unavailable"** as soon as the app loses its connection, so an automation on `unavailable` is enough. Cards that were removed while the app was not running are cleaned up in Home Assistant on the next connection. If several PCs of one practice report under the same name, the practice stays available as long as one of them is running.

With REST, the sensors are set again on every poll; after a restart of Home Assistant they reappear with the next poll.

</details>

<details>
<summary><strong>Cards or terminals stay empty (4000 Syntaxfehler)</strong></summary>

This error almost never comes from the SOAP structure but from the **call context**. If client ID, client system or workplace differ from the administration, or contain characters the firmware rejects, the whole EventService query fails. As a test, the app retries without a user ID (and remembers the result) and without the client scope, and writes the request it sent to the log. Compare the IDs with the connector administration character by character.

</details>

## Security and privacy

- Only public gematik APIs for the TI status: **no login, no API key**
- The connector link stays on the **local network**; passwords are stored in `settings.json` with Windows DPAPI (current user only)
- The private key of the P12 file is kept in memory only and is not imported into the Windows certificate store
- The CETP listener accepts connections from the connector address only
- No cloud sync
- Updates only from allowlisted GitHub hosts (`github.com`, `*.githubusercontent.com`), verified with SHA-256

Stored locally under `%AppData%\TILageMonitor\`:

| File | Content |
| --- | --- |
| `settings.json` | Theme, language, autostart, notification filters, updates, connector access (passwords encrypted with DPAPI) |
| `last-lage.json` | Offline cache of the last TI status |
| `history.json` | Hourly local addition to the TI history |
| `connector-history.json` | Optional local connector history (14 days) |
| `connector-warnings.json` | Expiry levels and PIN states already reported (prevents duplicate toasts) |

<details>
<summary><strong>API endpoints (gematik TI status)</strong></summary>

- `https://ti-lage.prod.ccs.gematik.solutions/lageapi/v2/tilage`
- `https://ti-lage.prod.ccs.gematik.solutions/lageapi/v1/tistatus/incident`
- `https://ti-lage.prod.ccs.gematik.solutions/lageapi/v1/tistatus/outage`

</details>

## FAQ and troubleshooting

<details>
<summary><strong>Windows SmartScreen warns about the installation</strong></summary>

The current release EXE is typically **unsigned** (no Authenticode certificate configured). You can still allow it under "More info" if the source is this repository and the SHA-256 sum matches `checksums.txt`. Background and signing plan: [SIGNING.md](SIGNING.md).

</details>

<details>
<summary><strong>TLS error with the connector (no common cipher suite or curve, handshake fails)</strong></summary>

- Check the client certificate (P12) and its password; Brainpool and RSA certificates are supported.
- The certificate must be registered in the connector for exactly this client system.
- Switch on TLS (https) if the connector requires it (`TLSMandatory` in `connector.sds`).
- If the connector certificate was renewed, remove the pinned fingerprint with **Reset trust** and compare it again.
- Check address and port; the workplace must be able to reach the connector on the network.

</details>

<details>
<summary><strong>Events (card in/out) do not arrive</strong></summary>

- Switch on event subscriptions in the settings and reconnect once.
- In the Windows firewall, allow incoming TCP connections from the connector on port **48150** (or the following port named in the log).
- Check under **Events** in the connector window whether subscriptions of this app exist. If the subscription fails, the app keeps polling at the interval.

</details>

<details>
<summary><strong>The app does not start, or the TI status stays empty</strong></summary>

Windows 10 or 11 **x64** is required (see system requirements). If the gematik API does not respond, the last status from `last-lage.json` stays visible once there is one. **Refresh** forces a new attempt.

</details>

## System requirements

| | |
| --- | --- |
| Operating system | Windows 10 or 11, **64-bit** (x64), from Windows 10 version 1809 |
| Architecture | win-x64 (no ARM, no 32-bit) |
| Runtime | Included in the installer (.NET 10 and Windows App SDK, self-contained) |
| Network | Internet access for the gematik TI status; LAN access to the connector only if you use the connector link |
| Development | [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), PowerShell 5.1+ |

## Language

Under **Settings → Language** choose **Automatic (Windows)** · **German** · **English**. The selection takes effect after **restarting** the app.

## Changelog

New versions and installers are listed under [Releases](https://github.com/JImmyB0nes/TILageMonitor/releases). A stable version replaces the pre-release with the same number (for example 3.0.0 after 3.0.0-beta).

## Development

```powershell
git clone https://github.com/JImmyB0nes/TILageMonitor.git
cd TILageMonitor
.\Build.ps1
.\Install.ps1
```

| Area | Files |
| --- | --- |
| UI and tray | `MainWindow.*`, `App.xaml(.cs)` |
| API and models | `ApiClient.cs`, `Models.cs`, `TiStatusClassifier.cs` |
| Persistence | `*Store.cs`, `AtomicJsonStore.cs` |
| History | `HistoryWindow.*`, `HistoryTimelineBuilder.cs`, `IncidentReportExporter.cs` |
| Connector | `Connector*.cs`, `CertificatePinning.cs` |
| Windows / system | `SettingsWindow.*`, `AboutWindow.*`, `ToastService.cs`, `ThemeService.cs`, `AutostartService.cs`, `UpdateService.cs`, `LocalizationService.cs` |
| Build / release | `Build.ps1`, `Install.ps1`, `installer/`, `.github/workflows/` |

**Stack:** WPF + WinForms tray · `net10.0-windows` · Windows App SDK toasts · Inno Setup

## License

Released under the [MIT License](LICENSE). Copyright © 2026 Randy Carter.

---

<p align="center">
  <sub><a href="https://jimmybones.de">jimmybones.de</a> · <a href="https://github.com/JImmyB0nes">More projects by JImmyB0nes</a></sub>
</p>
