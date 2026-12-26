// Efekt dokuları: parıltı, duman, kıvılcım, alev kareleri, sis, ışık çerezleri (cookie), enerji mermisi
'use strict';
const W1 = (r, a) => [r, r, r, a];
const dist = (x, y, c) => Math.hypot(x - c + .5, y - c + .5) / c;
const soft = (n, p, k = 1) => paint(n, n, (x, y) => W1(1, Math.pow(clamp(1 - dist(x, y, n / 2)), p) * k));
function flame(t, seed) { // 128x192 alev karesi: yükselen gürültüyle aşınan damla
  return paint(128, 192, (x, y) => {
    const u = (x - 64) / 64, v = 1 - y / 192; // v: 0 alt, 1 üst
    const n = fbm(x / 26 + seed, y / 30 + t * 6, 6, 4, 5) - .5, n2 = fbm(x / 12, y / 14 + t * 12, 12, 3, 9) - .5;
    const w = (.62 * Math.pow(1 - v, .55) + .05) * smooth(-.02, .16, v), d = Math.abs(u + n * v * 1.5 + n2 * .25 * v) / Math.max(w, .001);
    const h = clamp((1 - d) * 1.35 - v * .55 + n * .5 + .12), a = smooth(.02, .26, h) * smooth(1, .8, v);
    const c = h > .62 ? mix3([1, .86, .42], [1, .98, .86], (h - .62) / .38) : h > .3 ? mix3([1, .45, .08], [1, .86, .42], (h - .3) / .32) : mix3([.55, .08, .02], [1, .45, .08], h / .3);
    return [...c, a];
  });
}
run({
  soft: async () => {
    emit('FX/Glow', soft(256, 2.2)); emit('FX/Dot', soft(64, 1.1));
    emit('FX/Ring', paint(256, 256, (x, y) => { const d = dist(x, y, 128); return W1(1, Math.exp(-Math.pow((d - .82) / .055, 2)) + .16 * smooth(.3, .82, d) * (d < .82)); }));
    emit('FX/Smoke', paint(256, 256, (x, y) => { const d = dist(x, y, 128), n = fbm(x / 40, y / 40, 64, 5, 3); return W1(.75 + n * .25, clamp((1 - d) * 1.3) * smooth(.28, .75, n + (1 - d) * .32)); }));
    emit('FX/Spark', paint(128, 32, (x, y) => { const u = x / 127, v = Math.abs(y - 15.5) / 15.5; return W1(1, Math.pow(clamp(1 - v / (.12 + .75 * u * (1 - Math.pow(u, 9)))), 1.4) * smooth(0, .8, u) * smooth(1, .93, u)); }));
    emit('FX/Star', paint(256, 256, (x, y) => { const a = (x - 127.5) / 128, b = (y - 127.5) / 128, r = Math.hypot(a, b), f = (p, q) => Math.exp(-Math.abs(p) * 60) * Math.pow(clamp(1 - Math.abs(q)), 2.4); return W1(1, clamp(f(a, b) + f(b, a) + .45 * (f((a + b) * .7071, (a - b) * .7071 * 1.6) + f((a - b) * .7071, (a + b) * .7071 * 1.6)) + Math.exp(-r * r * 90)) * smooth(1, .7, r)); }));
    emit('FX/Shadow', paint(192, 96, (x, y) => [0, 0, 0, Math.pow(clamp(1 - Math.hypot((x - 95.5) / 96, (y - 47.5) / 48)), .62) * .95]));
    emit('FX/Dust', paint(48, 48, (x, y) => W1(1, Math.pow(clamp(1 - dist(x, y, 24)), 1.6))));
  },
  cookies: async () => {
    // Ay ışığı: pencere parmaklığından yere düşen eğik dört dilim
    emit('FX/MoonPatch', paint(512, 512, (x, y) => { const sy = y / 512, sx = (x / 512 - .16 * (1 - sy)) / .84; let a = 0; const bx = [.06, .47, .55, .96], by = [.05, .47, .53, .95]; for (let i = 0; i < 2; i++) for (let j = 0; j < 2; j++) a = Math.max(a, smooth(bx[i * 2] - .02, bx[i * 2] + .03, sx) * smooth(bx[i * 2 + 1] + .02, bx[i * 2 + 1] - .03, sx) * smooth(by[j * 2] - .02, by[j * 2] + .03, sy) * smooth(by[j * 2 + 1] + .02, by[j * 2 + 1] - .03, sy)); return W1(1, a * (.72 + .28 * fbm(x / 60, y / 60, 64, 3, 8)) * (.55 + .45 * sy)); }));
    emit('FX/Beam', paint(256, 512, (x, y) => { const v = y / 512, u = (x - 128) / 128 / (.42 + .5 * v); return W1(1, Math.pow(clamp(1 - Math.abs(u)), 1.3) * (1 - v) * .9 * (.7 + .3 * fbm(x / 14, 2, 64, 3, 12)) * smooth(0, .05, v)); }));
  },
  // Firavun Kapısı geçidi: kapı boşluğunu dolduran, yukarı akan ışık perdesi (renk oyunda verilir)
  portal: async () => emit('FX/Portal', paint(208, 340, (x, y) => { const u = Math.abs(x - 103.5) / 104, v = y / 340, n = fbm(x / 22, y / 60, 64, 5, 17), m = fbm(x / 9 + 5, y / 90, 64, 3, 23), edge = smooth(1, .86, u) * smooth(0, .05, v) * smooth(1, .96, v), rim = smooth(.55, .98, u) * .55; return W1(.7 + .3 * m, clamp((.38 + n * .75 - .25 * v + rim) * edge)); })),
  fog: async () => emit('FX/Fog', paint(512, 512, (x, y) => { const n = fbm(x / 128, y / 128, 4, 6, 21), m = fbm(x / 64, y / 64, 8, 4, 77); return W1(1, smooth(.36, .82, n * .75 + m * .25) * .9); })),
  flame: async () => { const c = canvas(128 * 6, 192 * 2), g = ctxOf(c); for (let i = 0; i < 12; i++) { const t = i / 12; g.drawImage(flame(t, 0), i % 6 * 128, (i / 6 | 0) * 192); } emit('FX/Flame', c); },
  bolt: async () => { const c = canvas(192 * 4, 96), g = ctxOf(c); for (let k = 0; k < 4; k++) g.drawImage(paint(192, 96, (x, y) => { const u = (x - 142) / 46, v = (y - 47.5) / 46, r = Math.hypot(u, v), tail = clamp((142 - x) / 142), n = fbm(x / 18 + k * 3, y / 10 + k * 5, 64, 3, 4) - .5, tw = Math.exp(-Math.pow((v + n * tail * 1.1) / (.42 * (1 - tail * .8)), 2)) * (x < 142 ? Math.pow(1 - tail, 1.3) : 0), core = Math.exp(-r * r * 7), h = Math.max(core, tw * .85); return [...mix3([.35, .9, .85], [1, 1, 1], smooth(.45, .95, h)), clamp(h * 1.25)]; }), k * 192, 0); emit('FX/Bolt', c); },
});
