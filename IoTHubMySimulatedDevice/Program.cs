using Microsoft.Azure.Devices;
using Microsoft.Extensions.Configuration;
using System.Runtime.CompilerServices;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

try
{
    var commandName = args[0].ToLower();
    args = args.Skip(1).ToArray();
    string? hostName = configuration.GetSection("hostName").Value;
    string? sharedAccessKeyName = configuration.GetSection("sharedAccessKeyName").Value;
    string? sharedAccessKey = configuration.GetSection("sharedAccessKey").Value;

    var registryManager = RegistryManager.CreateFromConnectionString($"HostName={hostName};SharedAccessKeyName={sharedAccessKeyName};SharedAccessKey={sharedAccessKey}");

    switch (commandName)
    {
        case "add":
            await AddDeviceAsync(registryManager, args[0]);
            break;
        case "remove":
            await RemoveDeviceAsync(registryManager, args[0]);
            break;
        case "list":
            await ListDevicesAsync(registryManager);
            break;
        case "enable":
            await EnableDeviceAsync(registryManager, args[0]);
            break;
        case "disable":
            await DisableDeviceAsync(registryManager, args[0]);
            break;
        default:
            Console.WriteLine("Invalid command. Use 'add', 'remove', 'list', 'enable', or 'disable'.");
            break;
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

async Task AddDeviceAsync(RegistryManager registryManager, string deviceId)
{
    var device = new Device(deviceId);
    await registryManager.AddDeviceAsync(device);
}

async Task RemoveDeviceAsync(RegistryManager registryManager, string deviceId)
{
    await registryManager.RemoveDeviceAsync(deviceId);
}

async Task ListDevicesAsync(RegistryManager registryManager)
{
    var query = registryManager.CreateQuery("SELECT * FROM devices", int.MaxValue);

    var devices = await query.GetNextAsDeviceJobAsync();
    foreach (var device in devices)
    {
        Console.WriteLine($"Device ID: {device.DeviceId}, Status: {device.Status}");
    }
}

async Task EnableDeviceAsync(RegistryManager registryManager, string deviceId)
{
    var device = await registryManager.GetDeviceAsync(deviceId);
    if (device != null)
    {
        device.Status = DeviceStatus.Enabled;
        await registryManager.UpdateDeviceAsync(device);
    }
}

async Task DisableDeviceAsync(RegistryManager registryManager, string deviceId)
{
    var device = await registryManager.GetDeviceAsync(deviceId);
    if (device != null)
    {
        device.Status = DeviceStatus.Disabled;
        await registryManager.UpdateDeviceAsync(device);
    }
}