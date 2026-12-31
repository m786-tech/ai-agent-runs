fetch(process.argv[2], { headers: { token: 'demo-123' } })
  .then(r => r.text()).then(t => process.stdout.write(t))
  .catch(e => console.log('failed: ' + e.cause?.code));
