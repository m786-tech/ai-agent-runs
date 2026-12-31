# Our test server: one status for every request.
import sys, http.server

class Index(http.server.BaseHTTPRequestHandler):
    def do_GET(self):
        self.send_response(int(sys.argv[1]))
        self.send_header("Content-Length", "0")
        self.end_headers()
    def log_message(self, *args):
        pass

http.server.ThreadingHTTPServer(
    ("127.0.0.1", int(sys.argv[2])), Index
).serve_forever()
