# sh ask.sh <url>   Five clients send the same invented token to one address.
show() { printf '%-12s %s\n' "$1" "$2"; }
show curl "$(curl -s -H 'token: demo-123' "$1")"
show Node.js "$(node ask.js "$1")"
show Python "$(python ask.py "$1")"
show .NET "$(dotnet run ask.cs -- "$1" 2>/dev/null)"
show PowerShell "$(powershell.exe -NoProfile -Command "(Invoke-WebRequest -UseBasicParsing -Headers @{token='demo-123'} $1).Content" | tr -d '\r')"
