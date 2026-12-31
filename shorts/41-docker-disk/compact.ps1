# Compacts a detached VHDX with the Windows virtual disk API (virtdisk.dll).
param([Parameter(Mandatory)][string]$Path)
$full = (Resolve-Path -LiteralPath $Path).Path
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class Vhd {
  [StructLayout(LayoutKind.Sequential)] public struct StorageType { public uint DeviceId; public Guid VendorId; }
  [DllImport("virtdisk.dll", CharSet = CharSet.Unicode)]
  static extern int OpenVirtualDisk(ref StorageType type, string path, int access, int flags, IntPtr p, out IntPtr handle);
  [DllImport("virtdisk.dll")]
  static extern int CompactVirtualDisk(IntPtr handle, int flags, IntPtr p, IntPtr overlapped);
  [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
  public static int Compact(string path) {
    var t = new StorageType { DeviceId = 3, VendorId = new Guid("EC984AEC-A0F9-47e9-901F-71415A66345B") };
    IntPtr h;
    int rc = OpenVirtualDisk(ref t, path, 0x00200000, 0, IntPtr.Zero, out h);
    if (rc != 0) return rc;
    rc = CompactVirtualDisk(h, 0, IntPtr.Zero, IntPtr.Zero);
    CloseHandle(h);
    return rc;
  }
}
'@
$rc = [Vhd]::Compact($full)
if ($rc -eq 0) { 'compacted' } else { "failed: Windows error $rc"; exit 1 }
