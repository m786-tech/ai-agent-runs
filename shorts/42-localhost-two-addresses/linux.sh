cd /root; P=47831
ask(){ echo "curl:    $(curl -s -H 'token: demo-123' $1)"; echo "node:    $(node ask.js $1)"; echo "python:  $(python3 ask.py $1)"; echo "dotnet:  $(dotnet run ask.cs -- $1 2>/dev/null)"; }
python3 -c "import socket;print([a[4][0] for a in socket.getaddrinfo('localhost',80,type=1)])"
node server.js A 127.0.0.1 $P & A=$!; sleep 2
echo "== only A"; ask http://localhost:$P
node server.js B ::1 $P & B=$!; sleep 2
echo "== A and B"; ask http://localhost:$P
kill $A $B
