"""python check.py   What pip prints when a package index refuses. Uses server.py (our test index) on 127.0.0.1.
Installs nothing: every request is refused. Needs Python with pip."""
import os, subprocess, sys, time
here = os.path.dirname(os.path.abspath(__file__))
env = {k: v for k, v in os.environ.items() if not k.upper().startswith("PIP_")}
env.update(PIP_CONFIG_FILE=os.devnull, PIP_DISABLE_PIP_VERSION_CHECK="1", PIP_NO_CACHE_DIR="1")
pip = [sys.executable, "-m", "pip"]
print(" ".join(subprocess.check_output(pip + ["--version"], text=True).split()[:2]))
cases = [("429",), ("403",), ("404",), ("503",), ("429", "1")]  # status [Retry-After seconds]
for port, case in enumerate(cases, 8000):
    name = case[0] + (" with Retry-After" if case[1:] else "")
    for flags in ([], ["-v"], ["-vv"]):
        seen = set()
        for run in range(3):
            server = subprocess.Popen([sys.executable, os.path.join(here, "server.py"), case[0], str(port), *case[1:]],
                                      stdout=subprocess.PIPE, text=True)
            time.sleep(1)
            r = subprocess.run(pip + ["install", *flags, "--index-url", f"http://127.0.0.1:{port}/simple/", "shop-pricing"],
                               env=env, capture_output=True, text=True)
            server.terminate()
            requests = len(server.communicate()[0].splitlines())
            shown = [l for l in (r.stdout + r.stderr).splitlines()
                     if l.startswith(("Looking", "ERROR", "WARNING", "Could not fetch"))]
            seen.add((r.returncode, requests, case[0] in "\n".join(l for l in shown if not l.startswith("Looking")), "\n  ".join(shown)))
        print(f"\n== {name} {' '.join(flags) or '(plain)'}: 3 runs, {len(seen)} distinct result(s)")
        for code, requests, status_shown, text in seen:
            print(f"exit {code}, requests {requests}, status in output: {'yes' if status_shown else 'NO'}\n  {text}")
