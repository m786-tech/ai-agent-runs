# Docker disk file: deleting does not shrink a virtual disk

Test on a throwaway WSL 2 distribution (not Docker's disk). WSL 2.7.14, Windows 11 Pro, 31 December 2026.

| Step | Size of disk/ext4.vhdx |
|---|---|
| fresh import | 172M |
| 3 GB written (`dd ... conv=fsync`), then deleted | 3.2G (Linux shows 105M used) |
| compact while WSL runs | refused, Windows error 32 (file in use) |
| copy of the file, compacted | 171M |

A 20 MB file kept on the disk had the same SHA-256 after the compacted copy was mounted again.

`compact.ps1` calls `CompactVirtualDisk` from virtdisk.dll on a disk that is not attached; it needed no administrator rights.
Repeat: import any Linux root file system with `wsl --import`, run the commands of `commands.txt`, then `wsl --unregister` it.

For Docker Desktop (not run here): quit Docker Desktop, `wsl --shutdown` (stops every distribution), then as administrator in `diskpart`:
`select vdisk file="full path to docker_data.vhdx"`, `attach vdisk readonly`, `compact vdisk`, `detach vdisk`.
`Optimize-VHD` (Hyper-V module) is the PowerShell way. `docker system prune` deletes things: read its warning first.

Sources:
- https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/compact-vdisk
- https://learn.microsoft.com/en-us/powershell/module/hyper-v/optimize-vhd
- https://docs.docker.com/reference/cli/docker/system/prune/
