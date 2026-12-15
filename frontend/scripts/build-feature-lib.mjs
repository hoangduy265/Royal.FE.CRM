import * as fs from 'node:fs';
import * as path from 'node:path';
import { execFileSync, execSync } from 'node:child_process';

const feRoot = path.resolve(import.meta.dirname, '..');
const crmRoot = path.resolve(feRoot, '..');
const featureDir = path.join(feRoot, 'projects', 'feature-crm');
const distDir = path.join(feRoot, 'dist', 'feature-crm');
const sdkTgz = path.join(crmRoot, 'sdk', 'fe', 'royal-admin-sdk-1.0.0.tgz');

fs.rmSync(distDir, { recursive: true, force: true });
fs.mkdirSync(distDir, { recursive: true });

const localNgc = path.join(feRoot, 'node_modules', '.bin', process.platform === 'win32' ? 'ngc.cmd' : 'ngc');
const hostAdminNodeModules = path.resolve(crmRoot, '..', 'Royal.FE.Admin', 'node_modules');
const hostNgc = path.join(hostAdminNodeModules, '.bin', process.platform === 'win32' ? 'ngc.cmd' : 'ngc');

let ngcBin = localNgc;
let tsConfigToUse = path.join(featureDir, 'tsconfig.lib.json');
let tempTsConfig = null;
let tempSdkExtract = null;

if (!fs.existsSync(localNgc)) {
  if (!fs.existsSync(hostNgc)) {
    console.error('Angular compiler not found. Run `yarn install` inside Royal.FE.CRM/frontend first.');
    process.exit(1);
  }
  ngcBin = hostNgc;

  // Unpack @royal/admin-sdk into temporary cache for type & partial-ivy metadata resolution
  tempSdkExtract = path.join(feRoot, 'dist', '.sdk-extract');
  fs.rmSync(tempSdkExtract, { recursive: true, force: true });
  fs.mkdirSync(tempSdkExtract, { recursive: true });
  execFileSync('tar', ['-xzf', sdkTgz, '-C', tempSdkExtract], { stdio: 'inherit' });

  const sdkPkgRoot = path.join(tempSdkExtract, 'package').replace(/\\/g, '/');
  const adminNm = hostAdminNodeModules.replace(/\\/g, '/');

  const baseTs = JSON.parse(fs.readFileSync(tsConfigToUse, 'utf8'));
  baseTs.compilerOptions.paths = {
    '@royal/admin-sdk': [`${sdkPkgRoot}/esm2022/public-api.d.ts`],
    '@angular/*': [`${adminNm}/@angular/*`],
    rxjs: [`${adminNm}/rxjs`],
    'rxjs/*': [`${adminNm}/rxjs/*`],
    tslib: [`${adminNm}/tslib`],
  };
  tempTsConfig = path.join(featureDir, 'tsconfig.lib.hostbuild.tmp.json');
  fs.writeFileSync(tempTsConfig, JSON.stringify(baseTs, null, 2), 'utf8');
  tsConfigToUse = tempTsConfig;
}

try {
  execSync(`"${ngcBin}" -p "${tsConfigToUse}"`, { cwd: featureDir, stdio: 'inherit' });
  fs.copyFileSync(
    path.join(featureDir, 'package.dist.json'),
    path.join(distDir, 'package.json'),
  );
  console.log('[build-feature-lib] Compiled @royal/feature-crm partial-ivy library successfully.');
} finally {
  if (tempTsConfig && fs.existsSync(tempTsConfig)) fs.rmSync(tempTsConfig, { force: true });
  if (tempSdkExtract && fs.existsSync(tempSdkExtract)) fs.rmSync(tempSdkExtract, { recursive: true, force: true });
}
