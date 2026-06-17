# IoTHubDemo

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Azure IoT Hub](https://img.shields.io/badge/Azure-IoT%20Hub-0078D4?logo=microsoftazure&logoColor=white)](https://azure.microsoft.com/en-us/products/iot-hub)

A small .NET 10 console toolkit for managing device identities on Azure IoT Hub.

## Overview

IoTHubDemo is a hands-on project for exploring the Azure IoT Hub Service SDK. It uses `RegistryManager` from `Microsoft.Azure.Devices` to perform device identity lifecycle operations — registering, listing, enabling, disabling, and removing devices — directly against an IoT Hub's device registry.

## Project Structure

| Project | Description |
|---|---|
| `IoTHubMySimulatedDevice` | Console app that connects to an IoT Hub and runs device registry commands (`add`, `remove`, `list`, `enable`, `disable`) via `RegistryManager`. |
| `IoTCommandLine` | Scaffolded console project reserved for a future CLI front-end. Currently just the default template and not yet referenced in `IoTDemoSolution.slnx`. |

## Features

- Register a new device in the IoT Hub identity registry
- List all registered devices along with their status
- Enable a previously disabled device
- Disable a device
- Remove a device from the registry

## Tech Stack

- .NET 10
- [Microsoft.Azure.Devices](https://www.nuget.org/packages/Microsoft.Azure.Devices) — IoT Hub Service SDK (`RegistryManager`)
- [Microsoft.Azure.Devices.Client](https://www.nuget.org/packages/Microsoft.Azure.Devices.Client) — IoT Hub Device SDK
- `Microsoft.Extensions.Configuration` — JSON-based app configuration

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- An Azure subscription with an [IoT Hub](https://azure.microsoft.com/en-us/products/iot-hub) instance provisioned
- A shared access policy on that IoT Hub with **Registry Read** and **Registry Write** permissions

## Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/IgorSantanM/IoTHubDemo.git
   cd IoTHubDemo
   ```

2. Create an `appsettings.json` file inside `IoTHubMySimulatedDevice/` with your IoT Hub credentials:
   ```json
   {
     "hostName": "your-hub-name.azure-devices.net",
     "sharedAccessKeyName": "your-policy-name",
     "sharedAccessKey": "your-shared-access-key"
   }
   ```
   These values come from **IoT Hub → Shared access policies** in the Azure Portal — the built-in `iothubowner` policy works for local testing. This file isn't committed to the repo, so add it to `.gitignore` to keep your keys out of version control.

3. Build the solution:
   ```bash
   dotnet build IoTDemoSolution.slnx
   ```

## Usage

Run commands from inside the `IoTHubMySimulatedDevice` directory:

```bash
cd IoTHubMySimulatedDevice

# Register a new device
dotnet run -- add my-device-01

# List all devices and their status
dotnet run -- list

# Disable a device
dotnet run -- disable my-device-01

# Re-enable a device
dotnet run -- enable my-device-01

# Remove a device
dotnet run -- remove my-device-01
```

## Status

This is an active learning project rather than a finished product:

- `IoTHubMySimulatedDevice` references the IoT Hub **Device** SDK (`Microsoft.Azure.Devices.Client`) but doesn't use it yet — simulating actual device telemetry is a natural next step beyond the current registry-management commands.
- `IoTCommandLine` is unimplemented scaffolding for a possible future CLI.
- No automated tests yet.

## License

No license has been specified for this repository yet.