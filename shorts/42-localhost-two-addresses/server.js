// node server.js <name> <address> <port>   A tiny server: it says who it is and what it got.
const [name, host, port] = process.argv.slice(2);
require('http').createServer((req, res) => {
  res.setHeader('content-type', 'text/plain');
  res.end(`${name} got ${req.headers.token}\n`);
}).on('error', e => { console.log(`${name} cannot start: ${e.code}`); process.exit(1); })
  .listen(Number(port), host, () => console.log(`${name} listens on ${host} port ${port}`));
