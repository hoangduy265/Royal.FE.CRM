import * as fs from 'node:fs';
import * as path from 'node:path';

const featureSrc = path.join(import.meta.dirname, '..', 'projects', 'feature-crm', 'src');
const issues = [];

function walk(dir) {
  const entries = fs.readdirSync(dir, { withFileTypes: true });
  const results = [];
  for (const e of entries) {
    const full = path.join(dir, e.name);
    if (e.isDirectory()) results.push(...walk(full));
    else if (/\.(ts|html|scss|css)$/i.test(e.name)) results.push(full);
  }
  return results;
}

const FORBIDDEN_HEX_REGEX = /#(?:fff|ffffff|000|000000|f8fafc|f1f5f9|0f172a|1e293b|dee2e6)\b/i;

for (const file of walk(featureSrc)) {
  const rel = path.relative(featureSrc, file).replace(/\\/g, '/');
  const lines = fs.readFileSync(file, 'utf8').split(/\r?\n/);
  const isServiceFile = rel.includes('/services/') && rel.endsWith('.ts');

  lines.forEach((line, idx) => {
    const lineNo = idx + 1;
    if (/primeng/i.test(line)) {
      issues.push(`${rel}:${lineNo} [UI-NO-PRIMENG] PrimeNG is strictly forbidden in Royal Admin.`);
    }
    if (/<select\b/i.test(line)) {
      issues.push(`${rel}:${lineNo} [UI-NO-RAW-SELECT] Raw <select> is forbidden. Use <app-royal-search-select>.`);
    }
    if (/\.(scss|css|html)$/i.test(rel) && FORBIDDEN_HEX_REGEX.test(line)) {
      issues.push(`${rel}:${lineNo} [UI-DARKMODE-TOKEN] Hardcoded surface/text hex detected. Use var(--royal-*).`);
    }
    if (/:host\s*\{[^}]*--royal-/i.test(line)) {
      issues.push(`${rel}:${lineNo} [UI-NO-TOKEN-LOCK] Locking --royal-* inside :host breaks Dark Mode.`);
    }
    if (/ViewEncapsulation\.None/.test(line)) {
      issues.push(`${rel}:${lineNo} [UI-ENCAPSULATION] ViewEncapsulation.None is forbidden in external modules.`);
    }
    if (/console\.(log|warn|error|info|debug)\s*\(/.test(line)) {
      issues.push(`${rel}:${lineNo} [NO-CONSOLE] Use RoyalLoggerService instead of raw console.*.`);
    }
    if ((/(?<!\.)\b(confirm|alert)\s*\(/.test(line) || /\b(window|globalThis)\.(confirm|alert)\s*\(/.test(line)) && !line.trim().startsWith('//')) {
      issues.push(`${rel}:${lineNo} [NO-BROWSER-CONFIRM] Use RoyalConfirmationService / RoyalToastService.`);
    }
    if (isServiceFile && /RoyalToastService|RoyalErrorHandlerService/.test(line)) {
      issues.push(`${rel}:${lineNo} [SRP-SERVICE-NO-UI] Services must rethrow HTTP errors; only Pages/Components show Toasts.`);
    }
  });

  // Multi-line check: [disabled] on element with formControlName
  if (/\.(html|ts)$/i.test(rel)) {
    const fullText = lines.join('\n');
    const tagMatches = fullText.match(/<[a-zA-Z0-9-]+[^>]*formControlName[^>]*>/gms) || [];
    for (const tag of tagMatches) {
      if (/\[disabled\]|\sdisabled(?:=|\s|>)/.test(tag)) {
        issues.push(`${rel}:1 [REACTIVE-FORM-DISABLED] Manage disabled state in TypeScript (.disable()/.enable()), never [disabled] with formControlName.`);
      }
    }
  }
}

// Verify crm.routes.ts defines data.menuCode for lazy-loaded pages
const routesFile = path.join(featureSrc, 'lib', 'crm.routes.ts');
if (!fs.existsSync(routesFile)) {
  issues.push('lib/crm.routes.ts:1 [ROUTES-MISSING] Missing crm.routes.ts.');
} else {
  const routesContent = fs.readFileSync(routesFile, 'utf8');
  const loadCount = (routesContent.match(/loadComponent\s*:/g) || []).length;
  const menuCodeCount = (routesContent.match(/menuCode\s*:/g) || []).length;
  if (loadCount === 0 || menuCodeCount < loadCount) {
    issues.push(`lib/crm.routes.ts:1 [ROUTE-MENUCODE] Every page route must declare data: { menuCode: 'CRM_...' } (found ${menuCodeCount}/${loadCount}).`);
  }
}

if (issues.length > 0) {
  console.error('ROYAL CRM UI COMPLIANCE FAILED:');
  for (const i of issues) console.error(`  - ${i}`);
  process.exit(1);
}

console.log('[check-crm-ui-compliance] PASSED (0 violations).');
