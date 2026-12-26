// SHUTTER görsel üretim kütüphanesi: gürültü, yükseklik haritası -> normal map, SVG -> piksel.
// Tüm oyun görselleri bu klasördeki kodla çizilir; dışarıdan hazır resim kullanılmaz.
'use strict';
const OUT = [];
const clamp = (v, a = 0, b = 1) => v < a ? a : v > b ? b : v;
const lerp = (a, b, t) => a + (b - a) * t;
const smooth = (a, b, x) => { const t = clamp((x - a) / (b - a)); return t * t * (3 - 2 * t); };
const TAU = Math.PI * 2;

function rng(seed) { let s = seed >>> 0; return () => { s = (s + 0x6D2B79F5) >>> 0; let t = s; t = Math.imul(t ^ t >>> 15, t | 1); t ^= t + Math.imul(t ^ t >>> 7, t | 61); return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
function hash(x, y, s = 0) { let h = Math.imul(x, 374761393) ^ Math.imul(y, 668265263) ^ Math.imul(s, 2147483647 ^ 0x5bd1e995); h = Math.imul(h ^ h >>> 13, 1274126177); return ((h ^ h >>> 16) >>> 0) / 4294967296; }

// Periyodik değer gürültüsü (per = kaç hücrede bir tekrar eder -> dikişsiz doku)
function vnoise(x, y, per, seed) {
  const xi = Math.floor(x), yi = Math.floor(y), fx = x - xi, fy = y - yi;
  const u = fx * fx * fx * (fx * (fx * 6 - 15) + 10), v = fy * fy * fy * (fy * (fy * 6 - 15) + 10);
  const m = (a, p) => ((a % p) + p) % p;
  const a = hash(m(xi, per), m(yi, per), seed), b = hash(m(xi + 1, per), m(yi, per), seed);
  const c = hash(m(xi, per), m(yi + 1, per), seed), d = hash(m(xi + 1, per), m(yi + 1, per), seed);
  return lerp(lerp(a, b, u), lerp(c, d, u), v);
}
function fbm(x, y, per, oct, seed) { let s = 0, a = 0.5, n = 0; for (let i = 0; i < oct; i++) { s += a * vnoise(x, y, per, seed + i * 17); n += a; x *= 2; y *= 2; per *= 2; a *= 0.5; } return s / n; }
// Voronoi: en yakın iki noktaya uzaklık farkı (çatlak çizgileri için)
function voro(x, y, per, seed) {
  const xi = Math.floor(x), yi = Math.floor(y); let d1 = 9, d2 = 9, id = 0;
  const m = a => ((a % per) + per) % per;
  for (let j = -1; j <= 1; j++) for (let i = -1; i <= 1; i++) {
    const cx = xi + i, cy = yi + j, px = cx + hash(m(cx), m(cy), seed), py = cy + hash(m(cx), m(cy), seed + 5);
    const d = Math.hypot(px - x, py - y); if (d < d1) { d2 = d1; d1 = d; id = hash(m(cx), m(cy), seed + 9); } else if (d < d2) d2 = d;
  }
  return [d1, d2 - d1, id];
}
const hex = h => [parseInt(h.slice(1, 3), 16) / 255, parseInt(h.slice(3, 5), 16) / 255, parseInt(h.slice(5, 7), 16) / 255];
const mix3 = (a, b, t) => [lerp(a[0], b[0], t), lerp(a[1], b[1], t), lerp(a[2], b[2], t)];

function canvas(w, h) { const c = document.createElement('canvas'); c.width = w; c.height = h; return c; }
function ctxOf(c) { return c.getContext('2d', { willReadFrequently: true }); }

// Piksel piksel boyama: f(x,y) -> [r,g,b,a] (0-1)
function paint(w, h, f) {
  const c = canvas(w, h), g = ctxOf(c), im = g.createImageData(w, h), d = im.data;
  for (let y = 0, i = 0; y < h; y++) for (let x = 0; x < w; x++, i += 4) {
    const p = f(x, y); d[i] = clamp(p[0]) * 255; d[i + 1] = clamp(p[1]) * 255; d[i + 2] = clamp(p[2]) * 255; d[i + 3] = p.length > 3 ? clamp(p[3]) * 255 : 255;
  }
  g.putImageData(im, 0, 0); return c;
}
// Yükseklik dizisi (Float32Array) -> normal map. wrap: dikişsiz doku kenarları
function normalFrom(H, w, h, strength, alphaCanvas = null, wrap = true) {
  const A = alphaCanvas ? ctxOf(alphaCanvas).getImageData(0, 0, w, h).data : null;
  const at = (x, y) => { if (wrap) { x = (x + w) % w; y = (y + h) % h; } else { x = clamp(x, 0, w - 1); y = clamp(y, 0, h - 1); } return H[y * w + x]; };
  return paint(w, h, (x, y) => {
    const dx = (at(x + 1, y) - at(x - 1, y)) * strength, dy = (at(x, y - 1) - at(x, y + 1)) * strength;
    const l = Math.hypot(dx, dy, 1); const a = A ? A[(y * w + x) * 4 + 3] / 255 : 1;
    return a < 0.01 ? [0.5, 0.5, 1, 1] : [0.5 - dx / l * 0.5, 0.5 - dy / l * 0.5, 0.5 + 0.5 / l, 1];
  });
}
function blurArr(src, w, h, r) { // kutu bulanıklaştırma x3 (~Gauss)
  let a = src, b = new Float32Array(w * h);
  for (let k = 0; k < 3; k++) {
    for (let y = 0; y < h; y++) { let s = 0; for (let i = -r; i <= r; i++) s += a[y * w + clamp(i, 0, w - 1)]; for (let x = 0; x < w; x++) { b[y * w + x] = s / (2 * r + 1); s += a[y * w + Math.min(w - 1, x + r + 1)] - a[y * w + Math.max(0, x - r)]; } }
    const c = new Float32Array(w * h);
    for (let x = 0; x < w; x++) { let s = 0; for (let i = -r; i <= r; i++) s += b[clamp(i, 0, h - 1) * w + x]; for (let y = 0; y < h; y++) { c[y * w + x] = s / (2 * r + 1); s += b[Math.min(h - 1, y + r + 1) * w + x] - b[Math.max(0, y - r) * w + x]; } }
    a = c;
  }
  return a;
}
// Sprite için "şişirilmiş" hacim: alfa kenarından içeri doğru kabaran yükseklik + parlaklık detayı
function spriteNormal(c, strength = 1, detail = 0.25) {
  const w = c.width, h = c.height, d = ctxOf(c).getImageData(0, 0, w, h).data, A = new Float32Array(w * h), L = new Float32Array(w * h);
  for (let i = 0; i < w * h; i++) { A[i] = d[i * 4 + 3] / 255; L[i] = (d[i * 4] * .3 + d[i * 4 + 1] * .59 + d[i * 4 + 2] * .11) / 255 * A[i]; }
  const b1 = blurArr(A, w, h, 3), b2 = blurArr(A, w, h, 9), b3 = blurArr(A, w, h, 20), l1 = blurArr(L, w, h, 1), H = new Float32Array(w * h);
  for (let i = 0; i < w * h; i++) H[i] = (Math.sqrt(clamp(b1[i])) * 3 + Math.sqrt(clamp(b2[i])) * 9 + Math.sqrt(clamp(b3[i])) * 14 + l1[i] * 22 * detail) * A[i];
  return normalFrom(H, w, h, strength, c, false);
}
let FONTCSS = '';
async function svg(w, h, body, defs = '') {
  const s = `<svg xmlns="http://www.w3.org/2000/svg" width="${w}" height="${h}" viewBox="0 0 ${w} ${h}"><defs><style>${FONTCSS}</style>${defs}</defs>${body}</svg>`;
  const im = new Image(); im.src = 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(s); await im.decode();
  const c = canvas(w, h); ctxOf(c).drawImage(im, 0, 0); return c;
}
function emit(name, c) { OUT.push(name + '|' + c.toDataURL('image/png').split(',')[1]); }
// Doku çarpımı: sprite üstüne gürültü/lekeler ekle (düz vektör görünümünü kırar)
function grain(c, amount = 0.12, scale = 24, seed = 1) {
  const w = c.width, h = c.height, g = ctxOf(c), im = g.getImageData(0, 0, w, h), d = im.data;
  for (let y = 0, i = 0; y < h; y++) for (let x = 0; x < w; x++, i += 4) { if (!d[i + 3]) continue; const n = 1 + (fbm(x / scale, y / scale, 4096, 4, seed) - 0.5) * 2 * amount + (hash(x, y, seed) - 0.5) * amount * 0.35; d[i] *= n; d[i + 1] *= n; d[i + 2] *= n; }
  g.putImageData(im, 0, 0); return c;
}
async function run(sheets) {
  const all = new URLSearchParams(location.search).get('s'), want = all ? all.split(",").filter(k => sheets[k]) : Object.keys(sheets); let msg = "OK";
  if (!want.length) return; // bu sayfa başka dosyanın (kütüphane olarak yüklendik)
  try { for (const k of want) await sheets[k](); } catch (e) { msg = 'ERR ' + e + '\n' + e.stack; }
  document.getElementById('o').textContent = '@@' + msg + '\n' + OUT.map(x => '@@' + x).join('\n') + '\n@@END';
}
