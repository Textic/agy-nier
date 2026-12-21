import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';

// Ultra-fast, zero-token Antigravity lifecycle hook for Unit A2 Live Overlay.
// Writes a tiny local state file so the desktop overlay reacts live to agent states,
// and always outputs a strictly valid non-blocking protojson response on stdout.

function getStatePaths() {
  const paths = [];
  if (process.env.PLUGIN_DATA) {
    paths.push(path.join(process.env.PLUGIN_DATA, 'agent_state.json'));
  }
  const localAppData = process.env.LOCALAPPDATA || path.join(os.homedir(), '.local', 'share');
  paths.push(path.join(localAppData, 'agy-nier', 'agent_state.json'));
  return paths;
}

function writeAtomic(filePath, jsonText) {
  try {
    fs.mkdirSync(path.dirname(filePath), { recursive: true });
    const tmp = `${filePath}.${process.pid}.tmp`;
    fs.writeFileSync(tmp, jsonText, 'utf8');
    fs.renameSync(tmp, filePath);
  } catch {
    try {
      fs.writeFileSync(filePath, jsonText, 'utf8');
    } catch {
      // Never fail or delay the agent loop
    }
  }
}

let raw = '';
process.stdin.setEncoding('utf8');
process.stdin.on('data', (chunk) => {
  raw += chunk;
});

function finish() {
  let payload = {};
  try {
    if (raw.trim()) payload = JSON.parse(raw);
  } catch {
    payload = {};
  }

  const evt = String(payload.hookEventName || '');
  const toolName = payload.toolCall && payload.toolCall.name ? String(payload.toolCall.name) : '';
  const hasError = Boolean(payload.error);

  let status = 'idle';
  if (evt === 'SessionStart') status = 'ready';
  else if (evt === 'PreInvocation') status = 'thinking';
  else if (evt === 'PreToolUse') status = 'tool';
  else if (evt === 'PostToolUse') status = hasError ? 'error' : 'thinking';
  else if (evt === 'Stop') status = hasError ? 'error' : 'done';

  const record = JSON.stringify({
    status,
    event: evt,
    tool: toolName,
    error: hasError,
    ts: Date.now(),
  });

  for (const p of getStatePaths()) {
    writeAtomic(p, record);
  }

  // Strictly valid protojson response for every hook event (never blocks or injects tokens)
  if (evt === 'PreToolUse') {
    process.stdout.write('{"decision":"allow"}');
  } else if (evt === 'Stop') {
    process.stdout.write('{"decision":"stop"}');
  } else {
    process.stdout.write('{}');
  }
}

let done = false;
const safeFinish = () => {
  if (done) return;
  done = true;
  finish();
};

process.stdin.on('end', safeFinish);
setTimeout(safeFinish, 120);
