# Our test index: it refuses every request. STATUS [RETRY-AFTER]
import http.server, sys
code = int(sys.argv[1])
class H(http.server.BaseHTTPRequestHandler):
    def do_GET(s):
        s.send_response(code)
        if sys.argv[3:]: s.send_header("Retry-After", sys.argv[3])
        s.send_header("Content-Length", "0")
        s.end_headers()
    def log_message(s, f, *a):
        print(s.command, s.path, a[1], flush=True)
http.server.ThreadingHTTPServer(("127.0.0.1", int(sys.argv[2])), H).serve_forever()
