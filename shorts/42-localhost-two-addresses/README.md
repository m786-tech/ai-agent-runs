# localhost is two addresses

`server.js` is a tiny server that says who it is and which token header it got. `ask.sh` sends one invented
token from five clients. `commands.txt` is what was typed in `localhost.cast`. No AI agent is needed to repeat it.

Measured on Windows 11 (10.0.26200) on 31 December 2026, three runs, same answers:

| Listening | Address asked | curl, Node.js, Python, .NET, PowerShell |
|---|---|---|
| A on 127.0.0.1 | localhost | A (curl in the recording; all five in a trial run) |
| A on 127.0.0.1, B on ::1 | localhost | B |
| A on 127.0.0.1, B on ::1 | 127.0.0.1 | A |

A second server on an address that is already taken fails with EADDRINUSE.

Versions: curl 8.21.0 (Git for Windows), Node.js 26.15.0, Python 3.14.7, .NET SDK 10.0.401, Windows PowerShell 5.1.26100.10248.

Linux (`linux.sh`, Ubuntu 24.04 container, three runs): curl 8.5.0, Node.js 18.19.1, Python 3.12.3 and .NET SDK
10.0.116 reached B when both listened. With only A, Node.js 18 asked for localhost got ECONNREFUSED; the others
reached A.

Not measured: browsers, macOS, other versions, other host files.
