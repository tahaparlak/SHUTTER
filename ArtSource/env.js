// Çevre dokuları: zemin, duvar üstü, duvar yüzü (hiyeroglif frizi), kenar süsleri, zemin gölgesi
'use strict';
const U = 128; // 1 birim = 128 piksel
const GLYPHS = ['𓋹', '𓂀', '𓆣', '𓅃', '𓈖', '𓇳', '𓆓', '𓊽', '𓆄', '𓃾', '𓅓', '𓇋', '𓊪', '𓏏', '𓁹', '𓃭', '𓆑', '𓇯', '𓌀', '𓎬'];
const SAND = hex('#a58d69'), SAND2 = hex('#8c7452'), SAND3 = hex('#bba27b'), JOINT = hex('#2b2118'), DARK = hex('#3c332b'), DARK2 = hex('#2c2520');
const GOLD = hex('#d9a441'), GOLDL = hex('#ffe08a'), LAPIS = hex('#2f5f9e'), TERRA = hex('#a5482f');

// 47'lik otomatik karo maskeleri (C# tarafındaki AutoTileMask ile aynı sıra)
const BIT = { N: 1, NE: 2, E: 4, SE: 8, S: 16, SW: 32, W: 64, NW: 128 };
function normMask(m) {
  if (!(m & 1 && m & 4)) m &= ~2; if (!(m & 16 && m & 4)) m &= ~8; if (!(m & 16 && m & 64)) m &= ~32; if (!(m & 1 && m & 64)) m &= ~128; return m;
}
const MASKS = [...new Set(Array.from({ length: 256 }, (_, i) => normMask(i)))].sort((a, b) => a - b);

function slabs(n, seed) { // n x n karede rastgele birleşik taş levhalar
  const g = Array.from({ length: n }, () => Array(n).fill(null)), L = [], r = rng(seed);
  for (let y = 0; y < n; y++) for (let x = 0; x < n; x++) {
    if (g[y][x]) continue; let w = 1, h = 1; const k = r();
    if (k < .34) { w = 2; h = 2; } else if (k < .5) w = 2; else if (k < .66) h = 2;
    while (w > 1 && (x + w > n || g[y][x + 1])) w--; while (h > 1 && y + h > n) h--;
    const s = { x, y, w, h, id: L.length, tone: r(), tx: r() - .5, ty: r() - .5 }; L.push(s);
    for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) g[y + j][x + i] = s;
  } return g;
}
function stoneFloor() {
  const N = 8, S = N * U, g = slabs(N, 7), H = new Float32Array(S * S), M = [];
  for (let y = 0; y < S; y++) for (let x = 0; x < S; x++) {
    const s = g[y / U | 0][x / U | 0], wob = (fbm(x / 20, y / 20, S / 20 | 0, 3, 3) - .5) * 7;
    const e = Math.min(x - s.x * U, (s.x + s.w) * U - 1 - x, y - s.y * U, (s.y + s.h) * U - 1 - y) + wob;
    const joint = smooth(1.5, 7.5, e), big = fbm(x / 128, y / 128, 8, 4, 11), fine = fbm(x / 9, y / 9, 114, 3, 21);
    const v = voro(x / 170 + (fbm(x / 60, y / 60, 17, 3, 5) - .5) * .7, y / 170.67 + (fbm(x / 60, y / 60, 17, 3, 6) - .5) * .7, 6, 31);
    const crack = (hash(s.id, 3, 1) < .45) ? 1 - smooth(.004, .022, v[1]) : 0;
    const pit = smooth(.74, .9, fbm(x / 10, y / 10, 102, 3, 41)) * .5;
    H[y * S + x] = joint * 9 + s.tone * 2 + (s.tx * (x - s.x * U) + s.ty * (y - s.y * U)) * .012 + big * 5 + fine * 1.3 - crack * 5 * joint - pit * 3;
    M.push([s, joint, big, fine, crack, pit, e]);
  }
  const col = paint(S, S, (x, y) => {
    const [s, joint, big, fine, crack, pit, e] = M[y * S + x];
    let c = mix3(SAND2, SAND3, clamp(s.tone * .75 + (big - .5) * .9 + .08)); if (s.id % 7 === 3) c = mix3(c, hex('#7d6a58'), .55);
    c = mix3(c, hex('#6b5238'), smooth(.52, .75, fbm(x / 80 + 9, y / 80, 13, 4, 77)) * .55);
    const k = (.80 + fine * .32) * (1 - crack * .6) * (1 - pit * .35) * lerp(.9, 1.06, smooth(5, 26, e)); c = c.map(v => v * k);
    return mix3(JOINT, c, joint);
  });
  return [col, normalFrom(H, S, S, .34)];
}
function wallTop() {
  const N = 4, S = N * U, H = new Float32Array(S * S), M = [];
  for (let y = 0; y < S; y++) for (let x = 0; x < S; x++) {
    const row = y / 64 | 0, off = (row % 2) * 64, bx = ((x + off) % S) / U | 0, id = hash(bx, row, 5), wob = (fbm(x / 18, y / 18, 28, 3, 2) - .5) * 6;
    const lx = (x + off) % U, ly = y % 64, e = Math.min(lx, U - 1 - lx, ly, 63 - ly) + wob, j = smooth(1, 6, e), b = fbm(x / 64, y / 64, 8, 4, 8), f = fbm(x / 7, y / 7, 73, 3, 12);
    H[y * S + x] = j * 6 + id * 2.5 + b * 6 + f * 2; M.push([j, id, b, f]);
  }
  const col = paint(S, S, (x, y) => { const [j, id, b, f] = M[y * S + x]; let c = mix3(DARK2, DARK, clamp(id * .7 + b * .5)); c = c.map(v => v * (.8 + f * .45)); return mix3(hex('#120d09'), c, .25 + .75 * j); });
  return [col, normalFrom(H, S, S, .32)];
}
// Duvar yüzü: üstte 48px kapak (duvar kalınlığı), altta 128px kabartmalı yüz
async function wallFace(kind) {
  const W = 1024, CAP = 48, HH = CAP + U, H = new Float32Array(W * HH), ink = canvas(W, HH), g = ctxOf(ink), r = rng(kind === 'A' ? 5 : 19);
  g.fillStyle = '#fff'; g.textAlign = 'center'; g.textBaseline = 'middle';
  const tint = canvas(W, HH), tg = ctxOf(tint); tg.textAlign = 'center'; tg.textBaseline = 'middle';
  const pig = ['#2f5f9e', '#a5482f', '#d9a441', '#3f7a5c', '#6b4a2a'];
  const put = (ch, x, y, s) => { g.font = tg.font = `${s}px "Segoe UI Historic"`; g.lineWidth = tg.lineWidth = s > 50 ? 2.6 : 1.8; g.strokeStyle = "#fff"; g.lineJoin = tg.lineJoin = "round"; g.fillText(ch, x, y); g.strokeText(ch, x, y); tg.fillStyle = tg.strokeStyle = pig[r() * pig.length | 0]; tg.fillText(ch, x, y); tg.strokeText(ch, x, y); };
  if (kind === 'A') { // sütun sütun yazıt
    for (let c = 0; c < 16; c++) { const x = c * 64 + 32; if (c % 4 === 1) put(GLYPHS[[0, 1, 2, 3][(c / 4) | 0]], x + 32, CAP + 66, 74); else if (c % 4 !== 2) { put(GLYPHS[4 + (r() * 16 | 0)], x, CAP + 50, 34); put(GLYPHS[4 + (r() * 16 | 0)], x, CAP + 86, 34); } }
    g.fillRect(0, 0, 0, 0); for (let c = 0; c < 4; c++) { g.fillRect(c * 256 + 58, CAP + 32, 3, 72); g.fillRect(c * 256 + 196, CAP + 32, 3, 72); }
  } else { // büyük taş bloklar + tek mühürler
    for (let c = 0; c < 4; c++) { const x = c * 256 + 128; if (c % 2 === 0) { g.lineWidth = tg.lineWidth = 4; g.strokeStyle = '#fff'; tg.strokeStyle = '#a5482f'; for (const q of [g, tg]) { q.beginPath(); q.ellipse(x, CAP + 68, 74, 32, 0, 0, TAU); q.stroke(); q.beginPath(); q.moveTo(x + 80, CAP + 40); q.lineTo(x + 80, CAP + 96); q.stroke(); } for (let k = 0; k < 4; k++) put(GLYPHS[(c * 3 + k * 5 + 4) % 20], x - 48 + k * 32, CAP + 68, 34); } else { ["𓁢", "𓁛", "𓁟"].forEach((q, k) => put(q, x - 84 + ((k + (c >> 1)) % 3) * 84, CAP + 68, 66)); } }
  }
  const I = ctxOf(ink).getImageData(0, 0, W, HH).data, T = tg.getImageData(0, 0, W, HH).data; let G = new Float32Array(W * HH); for (let i = 0; i < W * HH; i++) G[i] = I[i * 4 + 3] / 255; const Gb = blurArr(G, W, HH, 1), Gs = blurArr(G, W, HH, 4);
  const M = [];
  for (let y = 0; y < HH; y++) for (let x = 0; x < W; x++) {
    const i = y * W + x, fy = y - CAP, f = fbm(x / 8, y / 8, 128, 3, 9), b = fbm(x / 64, y / 64 + 3, 16, 4, 14); let h = 0, part;
    if (fy < 0) { part = 0; const e = Math.min(y, CAP - 1 - y); h = b * 6 + f * 2 + smooth(0, 5, e) * 4; }
    else if (fy < 26) { part = 1; const s = fy / 26; h = 20 + Math.sin(s * Math.PI) * 10 + ((x % 32) < 3 ? -5 : 0) + f; }
    else if (fy < 106) { part = 2; const blockW = kind === 'A' ? 256 : 128, off = kind === 'A' ? 0 : ((fy - 26) / 40 | 0) * 64; const lx = (x + off) % blockW, ly = kind === 'A' ? 40 : (fy - 26) % 40, e = Math.min(lx, blockW - 1 - lx, ly + 2, 41 - ly); h = 10 + smooth(0, 4, e) * 4 + b * 7 + f * 2 - Gb[i] * 7; }
    else { part = 3; h = 22 - (fy < 110 ? (110 - fy) * 3 : 0) + f * 2 + b * 3; }
    H[i] = h; M.push([part, f, b, Gb[i], Gs[i]]);
  }
  const col = paint(W, HH, (x, y) => {
    const i = y * W + x, [part, f, b, gl, gs] = M[i], fy = y - CAP; let c;
    if (part === 0) { c = mix3(DARK2, DARK, clamp(b * 1.1)).map(v => v * (.85 + f * .4)); if (y > CAP - 8) c = mix3(c, GOLD.map(v => v * (.8 + f * .5)), .85); if (y > CAP - 2) c = c.map(v => v * .5); if (y < 3) c = c.map(v => v * .5); }
    else if (part === 1) { const k = (x / 32 | 0) % 4; c = [LAPIS, GOLD, TERRA, GOLD][k]; c = mix3(c, SAND, smooth(.45, .75, fbm(x / 30, y / 30, 34, 4, 44)) * .75).map(v => v * (.7 + f * .5)); if (fy > 21) c = mix3(c, GOLDL, .25).map(v => v * .8); if (fy < 2) c = c.map(v => v * .4); }
    else if (part === 2) { c = mix3(SAND2, SAND3, clamp(b * 1.3 - .1)); const pt = T[i * 4 + 3] / 255; if (pt > .05) { const p = [T[i * 4] / 255, T[i * 4 + 1] / 255, T[i * 4 + 2] / 255]; c = mix3(c, p, pt * .72 * smooth(.3, .5, fbm(x / 12, y / 12, 86, 3, 61) + .12)); } c = c.map(v => v * (.78 + f * .36) * (1 - gs * .28)); c = c.map(v => v * lerp(.55, 1, smooth(26, 44, fy))); }
    else { c = mix3(hex('#4b3c2e'), hex('#5f4c39'), b).map(v => v * (.75 + f * .45)); if (fy > 122) c = c.map(v => v * .55); }
    return c;
  });
  const n = normalFrom(H, W, HH, .42); // yüz güneye baksın: normale sabit aşağı eğim ekle
  const g2 = ctxOf(n), im = g2.getImageData(0, 0, W, HH), d = im.data; for (let y = CAP; y < HH; y++) for (let x = 0; x < W; x++) { const k = (y * W + x) * 4; let a = d[k] / 127.5 - 1, bb = d[k + 1] / 127.5 - 1 - .55, z = d[k + 2] / 127.5 - 1; const l = Math.hypot(a, bb, z); d[k] = (a / l + 1) * 127.5; d[k + 1] = (bb / l + 1) * 127.5; d[k + 2] = (z / l + 1) * 127.5; } g2.putImageData(im, 0, 0);
  return [col, n];
}
// Maske karosunda piksele en yakın "farklı" komşuya uzaklık (piksel) ve yönü
function edgeDist(m, x, y, only) {
  let d = 999, dx = 0, dy = 0; const t = (dd, ax, ay) => { if (dd < d) { d = dd; dx = ax; dy = ay; } };
  if (!(m & 1)) t(y, 0, 1); if (!(m & 16)) t(U - 1 - y, 0, -1); if (!(m & 4)) t(U - 1 - x, 1, 0); if (!(m & 64)) t(x, -1, 0);
  const cr = (bit, a, b, cx, cy) => { if ((m & a) && (m & b) && !(m & bit)) { const vx = cx - x, vy = cy - y, dd = Math.hypot(vx, vy); t(dd, vx / (dd || 1), -vy / (dd || 1)); } };
  cr(2, 1, 4, U - 1, 0); cr(8, 16, 4, U - 1, U - 1); cr(32, 16, 64, 0, U - 1); cr(128, 1, 64, 0, 0); return [d, dx, dy];
}
function maskSheet(f, fn) { // 8 sütun x 6 satır
  const C = 8, R = 6, a = paint(C * U, R * U, (x, y) => { const i = (y / U | 0) * C + (x / U | 0); return i < MASKS.length ? f(MASKS[i], x % U, y % U, x, y) : [0, 0, 0, 0]; });
  return fn ? [a, paint(C * U, R * U, (x, y) => { const i = (y / U | 0) * C + (x / U | 0); return i < MASKS.length ? fn(MASKS[i], x % U, y % U) : [.5, .5, 1, 1]; })] : a;
}
const wallTrim = () => maskSheet((m, x, y, X, Y) => {
  const [d] = edgeDist(m, x, y), f = fbm(X / 7, Y / 7, 256, 3, 4); if (d > 20) return [0, 0, 0, 0];
  if (d < 3) return [.03, .02, .015, 1]; if (d < 9) return [...GOLD.map(v => v * (.62 + f * .7)), 1]; if (d < 11) return [.05, .035, .02, .9]; return [.02, .015, .01, .6 * (1 - (d - 11) / 9)];
}, (m, x, y) => { const [d, dx, dy] = edgeDist(m, x, y); const k = d < 6 ? .75 : d < 11 ? -.45 : 0, l = Math.hypot(dx * k, dy * k, 1); return [.5 + dx * k / l / 2, .5 + dy * k / l / 2, .5 + .5 / l, 1]; });
const floorShade = () => maskSheet((m, x, y) => {
  let a = 1; const ap = (d, r, s) => { const t = clamp(1 - d / r); a *= 1 - s * t * t * (3 - 2 * t) * .999; };
  if (!(m & 1)) { ap(y, 74, .62); ap(y, 16, .5); } if (!(m & 16)) ap(U - 1 - y, 22, .4); if (!(m & 4)) ap(U - 1 - x, 34, .5); if (!(m & 64)) ap(x, 34, .5);
  const c = (bit, p, q, cx, cy, r, s) => { if ((m & p) && (m & q) && !(m & bit)) ap(Math.hypot(cx - x, cy - y), r, s); };
  c(2, 1, 4, U - 1, 0, 40, .5); c(128, 1, 64, 0, 0, 40, .5); c(8, 16, 4, U - 1, U - 1, 26, .4); c(32, 16, 64, 0, U - 1, 26, .4); return [.02, .012, .02, 1 - a];
});
run({
  floor: async () => { const [c, n] = stoneFloor(); emit('Env/Floor', c); emit('Env/Floor_N', n); },
  top: async () => { const [c, n] = wallTop(); emit('Env/WallTop', c); emit('Env/WallTop_N', n); },
  face: async () => { for (const k of ['A', 'B']) { const [c, n] = await wallFace(k); emit('Env/WallFace' + k, c); emit('Env/WallFace' + k + '_N', n); } },
  trim: async () => { const [c, n] = wallTrim(); emit('Env/WallTrim', c); emit('Env/WallTrim_N', n); emit('Env/FloorShade', floorShade()); }
});
