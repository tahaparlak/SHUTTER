// Arayüz: 9 dilimli paneller, düğmeler, simgeler, başarım madalyonları, logo
'use strict';
const gold = 'url(#gold)', ink = '#0b0f14';
const U = {};
const corner = (x, y, sx, sy) => G(`translate(${x} ${y}) scale(${sx} ${sy})`, L('M4,46 V14 Q4,4 14,4 H46', '#e2b75a', 4) + L('M14,40 V20 Q14,14 20,14 H40', '#8a5a18', 3) + P('M4,4 L24,4 L4,24 Z', '#e2b75a', { w: 0 }) + E(22, 22, 3.4, 3.4, '#d8432f', { w: 0 }));
U.Panel = [192, 192, () => R(6, 6, 180, 180, 'url(#pan)', { r: 12, s: '#05070a', w: 4 }) + R(11, 11, 170, 170, 'none', { r: 9, s: '#6b4d1f', w: 2 }) + corner(8, 8, 1, 1) + corner(184, 8, -1, 1) + corner(8, 184, 1, -1) + corner(184, 184, -1, -1)];
U.Plate = [96, 96, () => R(3, 3, 90, 90, 'url(#pan)', { r: 20, s: '#e2b75a', w: 2.4, x: 'stroke-opacity=".55"' })];
U.Fill = [32, 32, () => R(1, 1, 30, 30, '#fff', { r: 8, w: 0 })];
U.Button = [224, 96, () => P('M30,6 H194 L218,30 V66 L194,90 H30 L6,66 V30 Z', 'url(#btn)', { s: '#05070a', w: 5 }) + P('M32,11 H192 L213,32 V64 L192,85 H32 L11,64 V32 Z', 'none', { s: '#c99a3c', w: 2.6 }) + P('M22,48 l7,-7 l7,7 l-7,7 Z M188,48 l7,-7 l7,7 l-7,7 Z', '#d8432f', { s: '#e2b75a', w: 1.6 })];
U.ButtonHover = [224, 96, () => P('M30,6 H194 L218,30 V66 L194,90 H30 L6,66 V30 Z', 'url(#btnH)', { s: '#2a1908', w: 5 }) + P('M32,11 H192 L213,32 V64 L192,85 H32 L11,64 V32 Z', 'none', { s: '#fff6d0', w: 2.6 }) + L('M36,18 H188', 'rgba(255,255,255,.6)', 4) + P('M22,48 l7,-7 l7,7 l-7,7 Z M188,48 l7,-7 l7,7 l-7,7 Z', '#8c1f1c', { s: '#3a1708', w: 1.6 })];
U.Track = [96, 32, () => R(3, 8, 90, 16, '#0a0e13', { r: 8, s: '#8a5a18', w: 2.4 })];
U.Knob = [64, 64, () => E(32, 32, 26, 26, gold) + E(32, 32, 14, 14, '#8c1f1c', { s: '#5a3a10', w: 3 }) + L('M16,24 Q22,12 34,11', 'rgba(255,255,255,.8)', 4)];
U.Seal = [256, 256, () => { let d = ''; for (let i = 0; i <= 36; i++) { const a = i / 36 * TAU, r = 112 + (i % 2 ? 8 : -4); d += (i ? 'L' : 'M') + (128 + Math.cos(a) * r).toFixed(1) + ',' + (128 + Math.sin(a) * r).toFixed(1); } return P(d + 'Z', gold, { w: 5 }) + E(128, 128, 92, 92, 'url(#pan)', { s: '#6b430f', w: 5 }) + E(128, 128, 82, 82, 'none', { s: '#e2b75a', w: 3 }); }];
U.RingFill = [128, 128, () => E(64, 64, 52, 52, 'none', { s: '#fff', w: 13 })];
U.Disc = [128, 128, () => E(64, 64, 58, 58, '#fff', { w: 0 })];
U.Crosshair = [128, 128, () => { const m = 'M14,38 V14 H38 M90,14 H114 V38 M114,90 V114 H90 M38,114 H14 V90'; return L(m, 'rgba(0,0,0,.75)', 10) + L(m, '#fff', 5) + E(64, 64, 6, 6, '#fff', { w: 3, s: 'rgba(0,0,0,.75)' }); }];
U.CoinTarget = [128, 128, () => E(64, 64, 50, 50, 'none', { s: 'rgba(0,0,0,.7)', w: 9 }) + E(64, 64, 50, 50, 'none', { s: '#ffd860', w: 5, x: 'stroke-dasharray="20 11"' }) + E(64, 64, 6, 6, '#ffd860')];
U.Polaroid = [340, 400, () => R(8, 8, 324, 384, '#f3ead6', { r: 6, s: '#2a2018', w: 5 }) + R(28, 28, 284, 284, '#0a0d12', { w: 3 }) + L('M20,18 H320', 'rgba(255,255,255,.8)', 4)];
U.EdgeGlow = [512, 512, null, () => paint(512, 512, (x, y) => { const u = Math.abs(x - 255.5) / 256, v = Math.abs(y - 255.5) / 256, d = Math.pow(Math.pow(u, 3) + Math.pow(v, 3), 1 / 3); return [1, 1, 1, Math.pow(smooth(.62, 1.12, d), 1.3)]; })];
U.GradUp = [16, 256, null, () => paint(16, 256, (x, y) => [1, 1, 1, Math.pow(y / 255, 1.5)])];
U.GradSide = [256, 16, null, () => paint(256, 16, x => [1, 1, 1, Math.pow(1 - x / 255, 1.4)])];
const ankh = (f, s, w) => P('M64,8 C90,8 98,34 86,52 C81,60 76,65 75,70 L112,67 V91 L75,87 L82,122 H46 L53,87 L16,91 V67 L53,70 C52,65 47,60 42,52 C30,34 38,8 64,8 Z M64,24 C52,24 49,37 54,47 C57,54 62,59 64,63 C66,59 71,54 74,47 C79,37 76,24 64,24 Z', f, { s, w, x: 'fill-rule="evenodd"' });
U.IconLife = [128, 128, () => ankh('url(#red)', '#2a0705', 6) + L('M42,36 C42,22 52,15 62,14 M24,74 h22', 'rgba(255,240,220,.85)', 5)];
U.IconLifeEmpty = [128, 128, () => ankh('rgba(8,10,14,.75)', '#7a6a48', 5)];
U.IconFlash = [128, 128, () => P('M74,6 L22,72 H56 L46,122 L106,50 H70 Z', 'url(#btnH)', { w: 6 }) + L('M70,20 L40,60', 'rgba(255,255,255,.8)', 5)];
U.IconEye = [128, 128, () => P('M6,64 C34,22 94,22 122,64 C94,106 34,106 6,64 Z', '#fff', { w: 0 }) + E(64, 64, 24, 24, ink, { w: 0 }) + E(64, 64, 12, 12, '#fff', { w: 0 })];
U.IconEyeShut = [128, 128, () => L('M10,56 C36,92 92,92 118,56 M30,80 L20,98 M50,90 L46,110 M78,90 L82,110 M98,80 L108,98', '#fff', 11)];
U.IconClock = [128, 128, () => E(64, 64, 50, 50, 'none', { s: '#fff', w: 11 }) + L('M64,34 V66 L84,80', '#fff', 11)];
U.IconLock = [128, 128, () => L('M38,60 V42 C38,14 90,14 90,42 V60', '#fff', 13) + R(26, 56, 76, 58, '#fff', { r: 10, w: 0 }) + E(64, 80, 9, 9, ink, { w: 0 }) + R(60, 82, 8, 18, ink, { w: 0 })];
U.IconStar = [128, 128, () => P('M64,8 L80,48 L122,50 L89,76 L101,118 L64,94 L27,118 L39,76 L6,50 L48,48 Z', 'url(#btnH)', { w: 5 })];
U.IconCheck = [128, 128, () => L('M22,68 L52,98 L108,30', '#fff', 17)];
U.IconArrow = [128, 128, () => L('M48,24 L88,64 L48,104', '#fff', 17)];
U.IconSneak = [128, 128, () => P('M22,92 C18,70 34,56 52,58 L74,40 Q84,36 88,46 L86,62 C104,66 112,78 110,92 Z', '#fff', { w: 0 }) + L('M16,108 H112', '#fff', 8, 'stroke-dasharray="14 14"')];
U.IconSound = [128, 128, () => P('M16,48 H38 L68,20 V108 L38,80 H16 Z', '#fff', { w: 0 }) + L('M84,44 Q98,64 84,84 M98,28 Q122,64 98,100', '#fff', 9)];
U.IconSkull = [128, 128, () => P('M64,10 C98,10 114,34 112,62 C111,78 100,84 96,90 V112 H32 V90 C28,84 17,78 16,62 C14,34 30,10 64,10 Z', '#fff', { w: 0 }) + E(42, 62, 14, 15, ink, { w: 0 }) + E(86, 62, 14, 15, ink, { w: 0 }) + L('M52,96 V114 M64,96 V114 M76,96 V114', ink, 6)];
const bubble = (c, s) => P('M64,6 C100,6 118,28 118,54 C118,80 100,98 78,101 L64,122 L50,101 C28,98 10,80 10,54 C10,28 28,6 64,6 Z', c, { s, w: 6 });
U.AlertSuspect = [128, 128, () => bubble('#1a1408', '#ffc63e') + T(64, 86, '?', 84, '#ffc63e', { f: 'Oswald' })];
U.AlertSpotted = [128, 128, () => bubble('#d8281c', '#fff0d0') + T(64, 86, '!', 86, '#fff', { f: 'Oswald' })];
U.AlertStun = [128, 128, () => bubble('#0c2233', '#9fd8ff') + T(64, 82, '𓁹', 66, '#9fd8ff') + L('M36,84 L92,28', '#9fd8ff', 8)];
U.Key = [96, 96, () => R(6, 10, 84, 82, '#05070a', { r: 14, w: 0 }) + R(6, 4, 84, 80, 'url(#key)', { r: 14, s: '#05070a', w: 4 }) + R(14, 9, 68, 64, 'none', { r: 9, s: 'rgba(255,255,255,.35)', w: 2 })];
const mouse = (l, r) => P('M64,6 C96,6 104,28 104,50 V78 C104,106 88,122 64,122 C40,122 24,106 24,78 V50 C24,28 32,6 64,6 Z', 'url(#key)', { w: 5, s: '#05070a' }) + P('M61,10 C34,11 28,32 28,52 H61 Z', l ? '#e23b2c' : 'rgba(0,0,0,.12)', { w: 3 }) + P('M67,10 C94,11 100,32 100,52 H67 Z', r ? '#e23b2c' : 'rgba(0,0,0,.12)', { w: 3 }) + R(58, 22, 12, 22, '#2a2018', { r: 6, w: 0 });
U.MouseLeft = [128, 128, () => mouse(1, 0)]; U.MouseRight = [128, 128, () => mouse(0, 1)]; U.MouseMove = [128, 128, () => mouse(0, 0)];
// Başarım madalyonları: sıra Achievements.cs ile aynı
const MED = ['𓁹', '𓂀', '𓋹', '𓁢', '𓎟', '𓆣', '𓅃', '𓃭', '𓇳', '𓊽', '𓆓', '𓊖'], TINT = ['#2b5aa0', '#15605c', '#7c2f1f'];
MED.forEach((m, i) => U['Medal' + String(i).padStart(2, '0')] = [160, 160, () => E(80, 80, 72, 72, gold, { w: 5 }) + E(80, 80, 58, 58, TINT[i % 3], { s: '#6b430f', w: 4 }) + E(80, 80, 50, 50, 'none', { s: 'rgba(255,240,190,.5)', w: 2 }) + T(80, [0, 4, 8].includes(i) ? 92 : i === 11 ? 96 : 104, m, [0, 4, 8, 11].includes(i) ? 84 : 66, '#ffe9b0', { x: 'stroke="#ffe9b0" stroke-width="2"' }) + L('M26,54 Q38,26 66,18', 'rgba(255,255,255,.7)', 6)]);
const D2 = DEFS + lg('pan', [[0, '#17212a', .97], [1, '#0a0e14', .97]]) + lg('btn', [[0, '#223038'], [1, '#0f161c']]) + lg('btnH', [[0, '#ffeaa8'], [.5, '#eab64a'], [1, '#b5741d']]) + lg('red', [[0, '#ff7b5e'], [.5, '#d8332a'], [1, '#7a1212']]) + lg('key', [[0, '#fbf2de'], [1, '#c9b48a']]) + `<radialGradient id="irisG"><stop offset="0" stop-color="#fffbe0"/><stop offset=".35" stop-color="#7fe0e6"/><stop offset=".8" stop-color="#17606f"/><stop offset="1" stop-color="#0b2a33"/></radialGradient>`;
// Amblem: Horus gözü = kamera diyaframı
function emblem(cx, cy, k) { let b = ''; for (let i = 0; i < 8; i++) b += G(`rotate(${i * 45})`, P('M0,-74 L52,-52 L30,-12 L12,-29 Z', i % 2 ? '#2c3a42' : '#1c272e', { s: '#e2b75a', w: 2 })); let rays = ''; for (let i = 0; i < 24; i++) rays += G(`rotate(${i * 15})`, P(i % 2 ? 'M-3,-108 L0,-126 L3,-108 Z' : 'M-5,-106 L0,-146 L5,-106 Z', gold, { w: 1.4 })); return G(`translate(${cx} ${cy}) scale(${k})`, rays + E(0, 0, 102, 102, gold, { w: 5 }) + E(0, 0, 84, 84, '#0b1014', { s: '#6b430f', w: 5 }) + b + E(0, 0, 30, 30, 'url(#irisG)', { s: '#e2b75a', w: 4 }) + E(0, 0, 11, 11, '#04090c', { w: 0 }) + E(-9, -10, 5.5, 5.5, '#fff', { w: 0 }) + L('M-150,-34 Q-70,-118 0,-118 Q70,-118 150,-34', 'none', 0) + P('M-104,8 C-140,2 -166,-10 -190,-32 C-170,14 -140,34 -96,40 Z M104,8 C140,2 166,-10 190,-32 C170,14 140,34 96,40 Z', gold, { w: 4 }) + L('M34,98 C40,140 84,150 96,124 C102,106 82,98 78,112', '#0e0a08', 17) + L('M34,98 C40,140 84,150 96,124 C102,106 82,98 78,112', '#e2b75a', 10) + P('M-46,92 L-52,146 L-28,146 L-24,99 Z', gold, { w: 4 })); }
U.Emblem = [440, 340, () => emblem(220, 160, 1)];
U.Logo = [1200, 620, () => { const t = (dx, clip) => `<g clip-path="url(#${clip})" transform="translate(${dx} 0)"><text x="600" y="540" font-family="Oswald" font-size="270" letter-spacing="16" text-anchor="middle" fill="#0a0705" stroke="#0a0705" stroke-width="26" stroke-linejoin="round">SHUTTER</text><text x="600" y="540" font-family="Oswald" font-size="270" letter-spacing="16" text-anchor="middle" fill="url(#logo)" stroke="#fff3bf" stroke-width="2.5">SHUTTER</text></g>`; return `<clipPath id="c1"><path d="M0,0 H1200 V396 L0,470 Z"/></clipPath><clipPath id="c2"><path d="M0,478 L1200,404 V620 H0 Z"/></clipPath>` + emblem(600, 158, .94) + t(-7, 'c1') + t(9, 'c2') + `<path d="M40,472 L1160,402" stroke="#fffbe0" stroke-width="5" opacity=".95"/><path d="M40,472 L1160,402" stroke="#7fe0e6" stroke-width="22" opacity=".45" filter="url(#b10)"/>`; }];
U.AppIcon = [1024, 1024, () => R(0, 0, 1024, 1024, '#0d1a20', { r: 180, w: 0 }) + R(26, 26, 972, 972, 'none', { r: 158, s: '#e2b75a', w: 16 }) + emblem(512, 470, 2.35)];
const D3 = D2 + lg('logo', [[0, '#fff6cf'], [.42, '#f2c14e'], [.5, '#8a5a18'], [.56, '#ffe08a'], [1, '#a5641c']]);
async function draw(n) { const [w, h, f, raw] = U[n]; return raw ? raw() : svg(w, h, f(), D3); }
const N = Object.keys(U);
run({ all: async () => { for (const n of N) emit('UI/' + n, await draw(n)); },
  uisheet: async () => { const c = canvas(2000, 1500), g = ctxOf(c); g.fillStyle = '#4a4438'; g.fillRect(0, 0, 2000, 1500); let x = 5, y = 5, rh = 0; for (const n of N) { if (n === 'AppIcon') continue; const im = await draw(n), w = im.width * .6, h = im.height * .6; if (x + w > 1990) { x = 5; y += rh + 5; rh = 0; } g.drawImage(im, x, y, w, h); x += w + 5; rh = Math.max(rh, h); } emit('uisheet', c); } });
