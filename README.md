# ROV2AIS
[![Sponsor ScubaBase](https://img.shields.io/badge/Sponsor-ScubaBase-ea4aaa?style=flat&logo=githubsponsors&logoColor=white)](https://github.com/sponsors/ScubaBase)
## Underwater ROV Position Tracking and Visualisation in OpenCPN

ROV2AIS is a Windows application that converts underwater Remotely Operated Vehicle (ROV) positioning data into synthetic Automatic Identification System (AIS) messages, enabling real-time ROV tracking, visualisation and position logging in OpenCPN.

The application is primarily intended for recreational and non-professional ROV operators who want to integrate underwater positioning information with nautical charts.

## Download

**[Download the latest version of ROV2AIS](https://github.com/ScubaBase/ROV2AIS/releases/latest)**

The latest release includes:

- **Windows Installer (.msi)** – Install ROV2AIS on Windows.
- **Quick Start Guide (PDF)** – Instructions for getting started.
- **User Manual (PDF)** – Detailed configuration and usage instructions.

Download the installer and follow the Quick Start Guide
to configure ROV2AIS.

> **Note:** The current implementation supports only
> CeruleanTracker, which has been deprecated by Cerulean.
> SonarView support is not yet implemented.

### Overview

ROV2AIS acts as a bridge between underwater positioning systems and OpenCPN, an open-source chart plotting and navigation application.

The application receives positioning data from compatible Cerulean systems via UDP, processes the information and generates synthetic AIS messages representing the underwater ROV.

These messages are forwarded to OpenCPN, where the ROV can be displayed as an AIS target on nautical charts.

This allows operators to monitor the ROV's position in relation to coastlines, underwater features, waypoints and other charted information.

## Main Features
- **Real-time ROV tracking:** Displays underwater ROV positions in OpenCPN using synthetic AIS targets.
- **Cerulean integration:** Receives positioning data from compatible Cerulean software via UDP.
- **AIS message generation:** Converts ROV position information into AIS-compatible NMEA messages.
- **GPS forwarding:** Supports forwarding topside GPS NMEA data to OpenCPN.
- **Chart integration:** Allows ROV positions to be viewed alongside nautical charts, waypoints and other navigation information.
- **Position logging:** Enables the use of OpenCPN's available tracking and logging facilities.
- **Message monitoring:** Provides facilities for monitoring incoming and outgoing data.

## How It Works

The basic data flow is:

### Cerulean positioning software → ROV2AIS → OpenCPN

1. Cerulean positioning software determines the underwater ROV's position.
2. ROV2AIS receives the position data through a UDP connection.
3. The application converts the position information into synthetic AIS messages.
4. These messages are transmitted over a local network connection to OpenCPN.
5. OpenCPN displays the ROV as an AIS target on the nautical chart.

ROV2AIS can also forward GPS data from a topside positioning receiver to OpenCPN.

### Positioning Hardware

ROV2AIS uses positioning data from a Cerulean ROV Locator
(ROVL) Mark II or Mark III system to display the underwater
ROV's position in OpenCPN.

An optional USB GPS dongle can provide the geographical
position of the surface station. ROV2AIS can forward this
GPS information to OpenCPN alongside the generated AIS
messages representing the underwater ROV.

Although ROV2AIS can operate without a GPS fix,
CeruleanTracker requires a topside GPS receiver
for its underwater positioning calculations.
A USB GPS dongle can be used to provide this
required GPS information.

> **Compatibility Note**
>
> The current implementation of ROV2AIS supports only
> CeruleanTracker, which has been deprecated by Cerulean.
> Support for its successor, SonarView, is not yet implemented.

## Intended Audience

ROV2AIS has been developed primarily for:

- Recreational ROV enthusiasts.
- Underwater explorers.
- Amateur underwater survey operators.
- Divers using ROVs to investigate dive sites.
- Users wishing to combine underwater positioning with nautical chart information.

## Important Safety Notice

### ROV2AIS generates synthetic AIS messages exclusively for local visualisation and tracking purposes.

These messages must not be transmitted over official AIS radio channels or introduced into operational maritime AIS networks.

ROV2AIS is not intended for vessel navigation, collision avoidance or other safety-critical maritime applications.

## Development Status

ROV2AIS is an independently developed project.

The application currently focuses on integration with Cerulean positioning software and OpenCPN.

Future development may include support for additional positioning systems and enhanced integration with underwater exploration workflows.

## Licence

ROV2AIS is open-source software released under the
MIT Licence.

Copyright © 2026 Peter Van Grootven.

See the [LICENSE](LICENSE) file for the full licence terms.

