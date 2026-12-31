# 40: "No matching distribution found" when the index refused the request

pip 26.3.1, Python 3.14 (Linux container), 31 December 2026. The index is our own
local test server (`test-index.py`); the package name is invented.

    python test-index.py 429 8000 &
    pip install -i http://127.0.0.1:8000/simple/ shop-vat
    PIP_VERBOSE=2 pip install -i http://127.0.0.1:8000/simple/ shop-vat 2>&1 | grep 'Could not fetch'

- `pip.cast`: the recording (pip's version check was off, so only the package is asked for).
- `statuses.log`: 403, 404, 429, 500 and 503. Plain pip and `-v` show no status;
  `-vv` shows it.

A second, repeatable measurement with its own names (pip 26.2.1, package
`shop-pricing`, three runs per case): `python check.py` starts `server.py` and
writes what is in `check-output.txt`: 429, 403, 404, 503 and 429 with
Retry-After, plain, `-v` and `-vv`. It installs nothing.

Limits: 401 behaves differently (pip asks for a user name). Only pip 26.3.1 and
26.2.1 were tried. pypi.org was not involved.
