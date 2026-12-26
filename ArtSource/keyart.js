// Ana menü resmi: gece müzesi. Karanlık ve flaşla aydınlanmış iki sürüm + ön plandaki avcı katmanı
'use strict';
const KW = 2304, KH = 1296, FLOOR = 900;
const big = (w, h, k, body, defs) => svg(Math.ceil(w * k), Math.ceil(h * k), `<g transform="scale(${k})">${body}</g>`, defs);
const prop = (n, k) => big(S[n][0], S[n][1], k, S[n][2](), DEFS);
function wallTex() { return paint(KW / 2, KH / 2, (x, y) => { const X = x * 2, Y = y * 2, row = Y / 92 | 0, off = row % 2 * 110, bx = (X + off) % 220, by = Y % 92, e = Math.min(bx, 220 - bx, by, 92 - by), n = fbm(X / 70, Y / 70, 4096, 5, 3), f = fbm(X / 9, Y / 9, 4096, 3, 8), c = mix3([.42, .32, .2], [.66, .53, .35], n), id = hash((X + off) / 220 | 0, row, 4); return c.map(v => v * (.72 + f * .3 + id * .14) * lerp(.5, 1, smooth(0, 5, e)) * lerp(1, .62, smooth(520, 0, Y))); }); }
function floorTex() { return paint(KW / 2, (KH - FLOOR) / 2, (x, y) => { const Y = y * 2 + 6, z = 420 / Y, X = (x * 2 - KW / 2) * z / 90, zz = z * 9, a = Math.abs(X - Math.round(X)), b = Math.abs(zz - Math.round(zz)), e = Math.min(a / z * 2.6, b / z * 1.1), n = fbm(X * 1.7 + 50, zz * 1.7 + 50, 4096, 4, 12), id = hash(Math.round(X) + 500, Math.round(zz), 2); return mix3([.3, .22, .15], [.62, .5, .34], n * .7 + id * .3).map(v => v * lerp(.42, 1, smooth(0, .05, e)) * lerp(.6, 1.05, smooth(0, 300, Y))); }); }
async function hall(lit) {
  const C = canvas(KW, KH), g = ctxOf(C); g.imageSmoothingQuality = 'high';
  g.drawImage(wallTex(), 0, 0, KW, KH); g.drawImage(floorTex(), 0, FLOOR, KW, KH - FLOOR);
  // Yazıt şeritleri
  const fr = await svg(KW, 210, `<rect y="0" width="${KW}" height="26" fill="url(#goldH)"/><rect y="184" width="${KW}" height="26" fill="url(#goldH)"/>` + bands(0, 26, KW, 22, ['#2b5aa0', '#d9a441', '#a5482f', '#d9a441'], 72) + bands(0, 162, KW, 22, ['#2b5aa0', '#d9a441', '#a5482f', '#d9a441'], 72) + '𓋹𓂀𓁢𓆣𓅃𓊽𓃭𓁟𓇳𓋹𓂀𓁛𓆓𓅃𓁹𓆣𓊽𓁢'.match(/../gu).map((c, i) => T(70 + i * 128, 142, c, 100, ['#5c2618', '#1d3d70', '#1d5a4a'][i % 3])).join(''), DEFS); g.drawImage(fr, 0, 300);
  // Orta kapı + içinden gelen soğuk ışık
  const gate = await prop('Gate', 1.75), gx = 1330, gy = FLOOR + 30 - gate.height; g.fillStyle = lit ? '#3b2c1c' : '#071018'; g.fillRect(gx + 190, gy + 300, 350, gate.height - 330); const dg = g.createRadialGradient(gx + 365, gy + 620, 10, gx + 365, gy + 620, 300); dg.addColorStop(0, lit ? 'rgba(255,214,140,.5)' : 'rgba(90,220,215,.75)'); dg.addColorStop(1, 'rgba(0,0,0,0)'); g.save(); g.beginPath(); g.rect(gx + 190, gy + 300, 350, gate.height - 330); g.clip(); g.fillStyle = dg; g.fillRect(gx, gy, 760, 860); g.restore(); g.drawImage(gate, gx, gy);
  const put = async (im, x, base, sh = 1) => { if (lit && sh) { g.save(); g.globalAlpha = .4; g.filter = 'brightness(0) blur(14px)'; g.drawImage(im, x + 60, base - im.height - 26, im.width * 1.08, im.height * 1.08); g.restore(); } g.drawImage(im, x, base - im.height); };
  const col = await prop('Column', 2.35); for (const x of [60, 720, 1960]) await put(col, x, FLOOR + 40);
  const an = await prop('AnubisShrine', 1.25); await put(an, 352, FLOOR + 40);
  const sar = await prop('Sarcophagus', 1.3); await put(sar, 1105, FLOOR + 40);
  const br = await prop('Brazier', 1.45); g.drawImage(br, 905, FLOOR + 90 - br.height + 60); g.drawImage(br, 1880, FLOOR + 90 - br.height + 60);
  // Karanlıkta bekleyenler: flaşta görünürler
  const E2 = []; const who = [['guard', 330, 985, 1.75, 0], ['elite', 700, 1030, 1.95, .35], ['stone', 1255, 965, 1.6, .3], ['guard', 1935, 990, 1.75, 0], ['elite', 2190, 1070, 2.05, 1]];
  for (const [k, x, base, s, a] of who) { const p = { eyeC: k === 'stone' ? '#ffd23e' : k === 'elite' ? '#ff8a1f' : '#ff4a35', arm: a }, im = await big(F, F, s, humanoid(k, 'down', p), defsFor(k)), w = F * s; await put(im, x - w / 2, base + (F - FOOT) * s); E2.push([x, base - (FOOT - (k === 'stone' ? 80 : 86)) * s, s, p.eyeC, k === 'stone' ? 17 : 14]); }
  const W = await big(F, F, 1.7, wisp('down', { arm: 1, w: 1 }, false), wdefs(false)); if (lit) { g.globalAlpha = .9; g.drawImage(W, 1690, 330); g.globalAlpha = 1; }
  // Işık
  g.globalCompositeOperation = 'multiply';
  if (!lit) { g.fillStyle = '#2a3f63'; g.fillRect(0, 0, KW, KH); const m = g.createRadialGradient(1650, 640, 100, 1650, 640, 1500); m.addColorStop(0, 'rgba(255,255,255,1)'); m.addColorStop(1, 'rgba(60,70,100,1)'); g.fillStyle = m; g.fillRect(0, 0, KW, KH); }
  else { const m = g.createRadialGradient(1500, 860, 200, 1500, 860, 1500); m.addColorStop(0, '#fff'); m.addColorStop(.6, '#e8c795'); m.addColorStop(1, '#4b3547'); g.fillStyle = m; g.fillRect(0, 0, KW, KH); }
  g.globalCompositeOperation = 'lighter';
  if (!lit) {
    for (const [x0, w0, a] of [[620, 130, .17], [860, 70, .1], [1120, 180, .2]]) { g.save(); g.filter = 'blur(16px)'; const b = g.createLinearGradient(x0, 0, x0 + 560, KH); b.addColorStop(0, `rgba(140,190,235,${a * 2})`); b.addColorStop(1, 'rgba(120,180,230,0)'); g.fillStyle = b; g.beginPath(); g.moveTo(x0, -20); g.lineTo(x0 + w0, -20); g.lineTo(x0 + w0 * 2.2 + 520, KH); g.lineTo(x0 + 470, KH); g.fill(); g.restore(); }
    for (const [x, y] of [[1028, 850], [2003, 850]]) { const q = g.createRadialGradient(x, y - 40, 5, x, y - 40, 330); q.addColorStop(0, 'rgba(255,150,60,.85)'); q.addColorStop(.35, 'rgba(255,110,30,.26)'); q.addColorStop(1, 'rgba(255,90,20,0)'); g.fillStyle = q; g.fillRect(x - 400, y - 440, 800, 800); }
    for (const [x, y, s, c, d] of E2) for (const k of [-1, 1]) { const ex = x + k * d * s, q = g.createRadialGradient(ex, y, 0, ex, y, 26 * s); q.addColorStop(0, c); q.addColorStop(.3, c + '77'); q.addColorStop(1, c + '00'); g.fillStyle = q; g.fillRect(ex - 60, y - 60, 120, 120); g.fillStyle = '#fff'; g.beginPath(); g.ellipse(ex, y, 3.4 * s, 2.6 * s, 0, 0, TAU); g.fill(); }
  } else { const q = g.createRadialGradient(1530, 1000, 20, 1530, 1000, 1200); q.addColorStop(0, 'rgba(255,250,225,.6)'); q.addColorStop(.4, 'rgba(255,225,170,.16)'); q.addColorStop(1, 'rgba(255,200,140,0)'); g.fillStyle = q; g.fillRect(0, 0, KW, KH); }
  return C;
}
run({
  back: async () => emit('KeyArt/HallDark', await hall(false)), lit: async () => emit('KeyArt/HallLit', await hall(true)),
  hero: async () => { // avcı: arkadan, kamerasını kaldırmış; kenarında soğuk ay ışığı
    const k = 3.1, C = canvas(1000, 1040), g = ctxOf(C); const cam = await big(150, 120, 2.7, S.Camera[2](), DEFS);
    const im = await big(F, F, k, humanoid('player', 'up', { sway: 4, st: .25 }), defsFor('player'));
    g.save(); g.translate(640, 420); g.rotate(-1.25); g.drawImage(cam, -170, -160); g.restore();
    const arm = await big(F, F, k, limb(190, 135, 214, 112, 11, 9, 'url(#cloth)') + limb(214, 112, 206, 88, 10, 8.5, 'url(#arm)') + E(206, 86, 9, 9, '#2a1c14'), defsFor('player')); g.drawImage(im, 0, 60); g.drawImage(arm, 0, 60);
    grain(C, .12, 22, 5); const D = canvas(1000, 1040), d = ctxOf(D); d.drawImage(C, 0, 0); d.globalCompositeOperation = 'source-atop'; const l = d.createLinearGradient(200, 0, 850, 0); l.addColorStop(0, 'rgba(8,14,26,.35)'); l.addColorStop(.6, 'rgba(8,14,26,.72)'); l.addColorStop(1, 'rgba(8,14,26,.85)'); d.fillStyle = l; d.fillRect(0, 0, 1000, 1040);
    const R1 = canvas(1000, 1040), r = ctxOf(R1); r.drawImage(C, 0, 0); r.globalCompositeOperation = 'source-in'; r.fillStyle = '#a9dcff'; r.fillRect(0, 0, 1000, 1040); r.globalCompositeOperation = 'destination-out'; r.filter = 'blur(3px)'; r.drawImage(C, 13, 7); d.globalAlpha = .85; d.drawImage(R1, 0, 0); emit('KeyArt/Hero', D);
  },
  column: async () => { const c = await prop('Column', 3.1), C = canvas(c.width, c.height), g = ctxOf(C); g.filter = 'blur(3px)'; g.drawImage(c, 0, 0); g.filter = 'none'; g.globalCompositeOperation = 'source-atop'; g.fillStyle = 'rgba(5,8,16,.86)'; g.fillRect(0, 0, c.width, c.height); emit('KeyArt/Pillar', C); },
});
