# LocalShare

**A lightweight local network file-sharing application built with C# and WPF.**

LocalShare allows devices connected to the same local network to discover each other and transfer files without relying on cloud services, external servers, or an internet connection.

The application is designed to make file sharing between a Windows computer and other devices on a local network simple and straightforward.

## Features

- **Automatic Device Discovery:** Automatically discovers available devices on the local network using UDP broadcasting.
- **File Transfer:** Transfer files between discovered devices over the local network.
- **Transfer Progress:** Monitor file transfers in real time.
- **Transfer Statistics:** View transfer progress, transferred file size, speed, elapsed time, and estimated remaining time.
- **Transfer Cancellation:** Cancel ongoing transfers.
- **Configurable Discovery Timeout:** Choose how long the application waits for other devices to respond.
- **No Cloud Dependency:** Transfers take place directly over the local network.
- **Standalone Deployment:** Can be published as a self-contained Windows executable.

## How It Works

LocalShare uses two main networking mechanisms:

### 1. Device Discovery (UDP)

Devices discover each other through UDP broadcasting.

- The application broadcasts discovery messages.
- Other devices listen for incoming discovery requests.
- Available devices respond with their device information and transfer-server port.
- The application collects the responses and displays discovered devices.

Discovery uses UDP port `45872`.

### 2. File Transfer (HTTP)

After discovering a device, LocalShare uses HTTP-based communication to transfer files over the local network.

The application starts a local HTTP transfer server and uses its assigned port for incoming connections.

This allows devices to exchange files without routing data through an external service.

## Technologies

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 10 | Application framework |
| WPF | Desktop user interface |
| XAML | UI design |
| CommunityToolkit.Mvvm | MVVM implementation |
| UDP | Device discovery |
| HTTP | File transfer |
| Async/Await | Asynchronous network operations |

## Architecture

The project follows a separation-of-concerns approach using MVVM.

```text
LocalShare
│
├── Models
│   ├── Device
│   └── Transfer
│
├── Services
│   ├── DeviceDiscoveryService
│   └── HttpTransferServer
│
├── ViewModels
│   └── MainViewModel
│
├── Views
│   └── MainWindow.xaml
│
└── MainWindow.xaml.cs
```

*Note: The structure above illustrates the main architectural components, not necessarily every file in the repository.*

## Requirements

- Windows 10 or Windows 11 (64-bit).
- .NET 10 SDK for development.
- Devices must be connected to the same local network.
- Network access must be permitted through Windows Firewall.

An internet connection is not required for file transfers once the local network is established.

## Getting Started

### Clone the Repository

```bash
git clone https://github.com/omid3457/LocalShare.git
```

### Open the Project

Open the solution in Visual Studio 2026 or a compatible version of Visual Studio.

Alternatively, navigate to the project directory and run:

```bash
dotnet restore
```

### Build and Run

```bash
dotnet build
dotnet run
```

## Network Considerations

- Devices should be connected to the same Wi-Fi network or mobile hotspot.
- UDP discovery traffic must be permitted through the firewall.
- HTTP transfer connections must be allowed on the selected network.
- Some public Wi-Fi networks enable client isolation, which prevents connected devices from communicating directly.

## Project Goals

LocalShare was developed to explore practical network programming and desktop application development, particularly:

- UDP-based service discovery.
- HTTP-based file transfer.
- Asynchronous programming in C#.
- TCP/IP networking concepts.
- MVVM architecture in WPF.
- Real-time progress reporting and transfer monitoring.

## License

No license has been specified yet.
