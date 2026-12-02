using System.Management;

namespace GameRoot.Checks;

/// <summary>Read-only virtualization status rows. They show plain text, with no indicator light.</summary>
internal static class Virtualization
{
    private const string Scope = @"root\cimv2";

    /// <summary>True when a hypervisor (Hyper-V, Virtual Machine Platform, VBS) is running under Windows.</summary>
    public static bool HypervisorRunning() =>
        WmiHelper.Get(Scope, "Win32_ComputerSystem", "HypervisorPresent") is true;

    public static CheckResult EnabledDisabled(bool on) => new(on ? "Enabled" : "Disabled", Plain: true);
}

/// <summary>
/// Whether virtualization (Intel VT-x / AMD-V) is turned on in the BIOS. Once a hypervisor is
/// running, Windows reports the firmware flag as false, but a running hypervisor proves it is on.
/// </summary>
public sealed class BiosVirtualizationCheck : ICheck
{
    public string Name => "Virtualization";

    public CheckResult Run()
    {
        if (Virtualization.HypervisorRunning())
            return Virtualization.EnabledDisabled(true);

        bool firmware = WmiHelper.Get(@"root\cimv2", "Win32_Processor", "VirtualizationFirmwareEnabled") is true;
        return Virtualization.EnabledDisabled(firmware);
    }
}

/// <summary>Whether Windows itself is using virtualization, i.e. its hypervisor is running.</summary>
public sealed class WindowsVirtualizationCheck : ICheck
{
    public string Name => "Virtualization";

    public CheckResult Run() => Virtualization.EnabledDisabled(Virtualization.HypervisorRunning());
}

/// <summary>Whether the Hyper-V optional feature is installed. Home editions don't have it at all.</summary>
public sealed class HyperVCheck : ICheck
{
    public string Name => "Hyper-V";

    public CheckResult Run()
    {
        using var searcher = new ManagementObjectSearcher(@"root\cimv2",
            "SELECT InstallState FROM Win32_OptionalFeature WHERE Name = 'Microsoft-Hyper-V-All'");
        bool installed = false;
        foreach (ManagementBaseObject f in searcher.Get())
            using (f)
                installed |= Convert.ToUInt32(f["InstallState"]) == 1; // 1 = Enabled (installed)

        return new CheckResult(installed ? "Installed" : "Not detected", Plain: true);
    }
}
