export type Point = { x: number; z: number };
export const tau = Math.PI * 2;
export const clamp = (v: number, a = 0, b = 1) => Math.max(a, Math.min(v, b));
export const polar = (r: number, a: number): Point => ({ x: r * Math.cos(a), z: r * Math.sin(a) });
export const dist = (a: Point, b: Point) => Math.hypot(a.x - b.x, a.z - b.z);
export function arc(r: number, a = 0, b = tau, step = 0.012) {
  const n = Math.max(1, Math.ceil((Math.abs(b - a) * r) / step));
  return Array.from({ length: n + 1 }, (_, i) => polar(r, a + ((b - a) * i) / n));
}
export function rng(seed: number) {
  return () => (seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0) / 4294967296;
}
export function clearance(p: Point, a: Point, b: Point) {
  const x = b.x - a.x,
    z = b.z - a.z,
    t = clamp(((p.x - a.x) * x + (p.z - a.z) * z) / (x * x + z * z || 1));
  return Math.hypot(p.x - a.x - x * t, p.z - a.z - z * t);
}
export function lerp(a: Point, b: Point, t: number) {
  return { x: a.x + (b.x - a.x) * t, z: a.z + (b.z - a.z) * t };
}
export function samples(line: Point[], step = 0.005) {
  const out = [line[0]];
  for (let i = 1; i < line.length; i++) {
    const n = Math.ceil(dist(line[i - 1], line[i]) / step);
    for (let j = 1; j <= n; j++) out.push(lerp(line[i - 1], line[i], j / n));
  }
  return out;
}
export function simplify(line: Point[]) {
  return line.filter((p, i) => {
    if (!i || i === line.length - 1) return true;
    let a = line[i - 1],
      b = line[i + 1];
    return Math.abs((p.x - a.x) * (b.z - p.z) - (p.z - a.z) * (b.x - p.x)) > 1e-9;
  });
}
export const W = 0.009,
  H = 0.025;
export const worlds = [
  'Classic Oak',
  'Dark Walnut',
  'Bamboo Garden',
  'Marble Palace',
  'Frozen Kingdom',
  'Steampunk Factory',
  'Ancient Temple',
  'Neon Circuit',
  'Galaxy Maze',
  'Master Labyrinth',
];
export const shapes = ['Circular', 'Multi-ring', 'Square', 'Octagonal', 'Hexagonal', 'Rounded', 'Twin'];
export const generatorVersion = 1;
