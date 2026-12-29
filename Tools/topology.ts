import { arc, dist, lerp, polar, simplify, tau } from './math.ts';
import type { Point } from './math.ts';
export interface Edge {
  a: number;
  b: number;
  wall: Point[];
  path: Point[];
  open: boolean;
  radial: boolean;
}
export type Layout = {
  outline: Point[];
  edges: Edge[];
  nodes: Point[];
  start: number;
  goal: number;
  extra?: [number, number];
  divider?: Point[][];
};
function edge(a: number, b: number, wall: Point[], path: Point[], radial = false): Edge {
  return { a, b, wall, path, open: false, radial };
}

// Sector indices double outwards so radial openings stay wider than the ball.
// A path crossing rings turns on the inner lane before reaching its cell centre.
export function rings(count: number, sides = 0, offset = 0, dense = false): Layout {
  const nodes: Point[] = [{ x: 0, z: 0 }],
    edges: Edge[] = [];
  const pitch = 0.288 / count,
    n = sides || 8;
  const size = (i: number) =>
    i === 0 ? 1 : dense && i === count - 1 ? 4 * n : i <= (count === 4 ? 1 : 2) ? n : 2 * n;
  const first = [0];
  for (let i = 1; i < count; i++) first.push(first[i - 1] + size(i - 1));
  function id(i: number, k: number) {
    return first[i] + ((k + size(i)) % size(i));
  }
  function at(r: number, t: number) {
    if (!sides) return polar(r, t * tau + offset);
    const m = Math.floor(t * n);
    return lerp(polar(r, (m * tau) / n + offset), polar(r, ((m + 1) * tau) / n + offset), t * n - m);
  }
  function curve(r: number, t: number, u: number) {
    if (!sides) return arc(r, t * tau + offset, u * tau + offset);
    const mid = Math.round((t + u) * n * 0.5) / n;
    return (mid - t) * (mid - u) < -1e-10 ? [at(r, t), at(r, mid), at(r, u)] : [at(r, t), at(r, u)];
  }
  for (let i = 1; i < count; i++)
    for (let j = 0; j < size(i); j++) nodes.push(at((i + 0.5) * pitch, (j + 0.5) / size(i)));
  for (let i = 1; i < count; i++)
    for (let j = 0; j < size(i); j++) {
      const k = id(i, j),
        m = size(i),
        r = i * pitch,
        t = j / m,
        h = (j + 0.5) / m,
        p = Math.floor((j * size(i - 1)) / m),
        l = id(i - 1, p),
        end = (p + 0.5) / size(i - 1);
      const path = [nodes[k], ...(i > 1 && h !== end ? curve(r - pitch / 2, h, end) : [nodes[l]])];
      edges.push(edge(k, l, curve(r, t, (j + 1) / m), path, true));
      edges.push(
        edge(k, id(i, j - 1), [at(r, t), at(r + pitch, t)], curve(r + pitch / 2, h, (j - 0.5) / m))
      );
    }
  const outline = sides
    ? Array.from({ length: sides }, (_, i) => at(0.288, i / sides))
    : arc(0.288, offset, tau + offset).slice(0, -1);
  return { nodes, edges, outline, start: id(count - 1, Math.floor(size(count - 1) * 0.38)), goal: 0 };
}

export function grid(n: number, rounded: boolean, dual: boolean, two: boolean): Layout {
  const nodes: Point[] = [],
    edges: Edge[] = [],
    ids = new Map<string, number>(),
    border: Point[][] = [];
  const nx = dual ? 11 : n,
    nz = dual ? 7 : rounded ? n - 2 : n,
    d = 0.54 / nx;
  const divider: Point[][] = [];
  for (let i = 0; i < nx; i++)
    for (let j = 0; j < nz; j++) {
      let x = i - (nx - 1) / 2,
        z = j - (nz - 1) / 2;
      if (dual && i === 5 && Math.abs(z) > 0) continue;
      ids.set(i + ',' + j, nodes.length);
      nodes.push({ x: x * d, z: z * d });
    }
  for (const [key, k] of ids) {
    const [i, j] = key.split(',').map(Number);
    for (const [u, v] of [
      [1, 0],
      [0, 1],
      [-1, 0],
      [0, -1],
    ]) {
      const l = ids.get(i + u + ',' + (j + v)),
        line = [-1, 1].map((t) => ({
          x: nodes[k].x + ((u - v * t) * d) / 2,
          z: nodes[k].z + ((v + u * t) * d) / 2,
        }));
      if (l === undefined) border.push(line);
      else if (l > k) {
        if (two && i === 5 && u === 1) divider.push(line);
        else edges.push(edge(k, l, line, [nodes[k], nodes[l]]));
      }
    }
  }
  const outline = [border.find((l) => l[0].x < -0.269 && l[0].z < (-nz * d) / 2 + 0.001)![0]];
  while (border.length) {
    const i = border.findIndex((l) => dist(l[0], outline.at(-1)!) < 0.00001);
    if (i < 0) throw Error('Broken grid boundary');
    outline.push(border.splice(i, 1)[0][1]);
  }
  outline.pop();
  const corners = simplify([...outline, outline[0]]).slice(0, -1);
  if (rounded) {
    const smooth: Point[] = [];
    for (let i = 0; i < 4; i++) {
      const corner = corners[i],
        r = 0.027;
      for (const p of arc(r, Math.PI * (1 + i * 0.5), Math.PI * (1.5 + i * 0.5), 0.003))
        smooth.push({
          x: p.x + corner.x - Math.sign(corner.x) * r,
          z: p.z + corner.z - Math.sign(corner.z) * r,
        });
    }
    corners.splice(0, corners.length, ...smooth);
  }
  return {
    outline: corners,
    nodes,
    edges,
    start: nz - 1,
    goal: two ? 4 * nz : nodes.length - nz,
    extra: two ? [nodes.length - nz, 6 * nz] : undefined,
    divider,
  };
}
