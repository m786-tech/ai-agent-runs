import sys, urllib.request
r = urllib.request.Request(sys.argv[1], headers={"token": "demo-123"})
try: print(urllib.request.build_opener(urllib.request.ProxyHandler({})).open(r, timeout=20).read().decode(), end="")
except Exception as e: print("failed:", e)
