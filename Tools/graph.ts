import { clearance, dist, lerp, W } from './math.ts';
import type { Point } from './math.ts';
import type { Edge, Layout } from './topology.ts';
export class Graph {
  nodes: Point[];
  links: Edge[][];
  constructor(layout: Layout) {
    this.nodes = layout.nodes;
    this.links = this.nodes.map(() => []);
    for (const e of layout.edges)
      if (e.open) {
        this.links[e.a].push(e);
        this.links[e.b].push(e);
      }
  }
  neighbors(i: number) {
    return this.links[i].map((e) => (e.a === i ? e.b : e.a));
  }
  segment(a: number, b: number) {
    const e = this.links[a].find((e) => e.a === b || e.b === b)!;
    return e.a === a ? e.path : [...e.path].reverse();
  }
  line(path: number[]) {
    const out = [this.nodes[path[0]]];
    for (let i = 1; i < path.length; i++) out.push(...this.segment(path[i - 1], path[i]).slice(1));
    return out;
  }
  route(a: number, b: number, blocked: number[] = [], avoid: number[] = []) {
    // Dijkstra penalizes optional moving hazards while still allowing a timed crossing.
    const q = new Set([a]),
      prev = new Map([[a, -1]]),
      cost = new Map([[a, 0]]);
    while (q.size) {
      let i = -1,
        best = Infinity;
      for (const j of q)
        if (cost.get(j)! < best) {
          i = j;
          best = cost.get(j)!;
        }
      if (i === b) break;
      q.delete(i);
      for (const j of this.neighbors(i)) {
        if (blocked.includes(j)) continue;
        const d = best + dist(this.nodes[i], this.nodes[j]) + (avoid.includes(j) ? 1 : 0);
        if (d < (cost.get(j) ?? Infinity)) {
          q.add(j);
          cost.set(j, d);
          prev.set(j, i);
        }
      }
    }
    const path: number[] = [];
    if (prev.has(b)) for (let i = b; i !== -1; i = prev.get(i)!) path.unshift(i);
    return path;
  }
}

export function carve(layout: Layout, level: number, random: () => number, intro = 0) {
  const { nodes, edges, start, extra } = layout;
  if (intro) {
    const gaps =
      intro === 2 ? [2, 6, 10, 12, 17, 22, 27, 29, 36, 38] : [1, 5, 9, 13, 18, 21, 26, 30, 35, 39];
    const bars = intro === 2 ? [1, 5, 11, 16, 20, 25, 28, 33, 37] : [3, 7, 11, 16, 23, 28, 34, 37, 40];
    for (const e of edges) e.open = e.radial ? gaps.includes(e.a) : !bars.includes(e.a);
    return 'Hand cut';
  }
  const adj = nodes.map((_, i) => edges.filter((e) => e.a === i || e.b === i));
  const active = extra ? [start, extra[0]] : [start],
    seen = new Set(active);
  const visit = (e: Edge) => {
    e.open = true;
    const next = seen.has(e.a) ? e.b : e.a;
    active.push(next);
    seen.add(next);
    return next;
  };
  const available = (e: Edge) => seen.has(e.a) !== seen.has(e.b);
  if (level % 10 === 3 && layout.outline.length === 4 && !extra) {
    function divide(ids: number[]) {
      if (ids.length <= 1) return;
      let axis: 'x' | 'z' = random() < 0.5 ? 'x' : 'z';
      let coords = [...new Set(ids.map((i) => nodes[i][axis]))].sort((a, b) => a - b);
      if (coords.length === 1) {
        axis = axis === 'x' ? 'z' : 'x';
        coords = [...new Set(ids.map((i) => nodes[i][axis]))].sort((a, b) => a - b);
      }
      const cut = coords[Math.floor(random() * (coords.length - 1))],
        a = ids.filter((i) => nodes[i][axis] <= cut),
        b = ids.filter((i) => nodes[i][axis] > cut);
      const crossing = edges.filter(
        (e) => (a.includes(e.a) && b.includes(e.b)) || (a.includes(e.b) && b.includes(e.a)),
      );
      crossing[Math.floor(random() * crossing.length)].open = true;
      divide(a);
      divide(b);
    }
    divide(nodes.map((_, i) => i));
    for (const e of edges) if (random() < 0.02) e.open = true;
    return 'Recursive division';
  }
  const method = level % 4;
  if (method === 0) {
    function backtrack(i: number) {
      const choices = adj[i].slice();
      while (choices.length) {
        const e = choices.splice(Math.floor(random() * choices.length), 1)[0];
        if (available(e)) backtrack(visit(e));
      }
    }
    for (const i of active.slice()) backtrack(i);
  } else if (method === 1) {
    while (true) {
      const frontier = edges.filter(available);
      if (!frontier.length) break;
      visit(frontier[Math.floor(random() * frontier.length)]);
    }
  } else
    while (active.length) {
      const i = method === 2 || random() < 0.58 ? active.length - 1 : Math.floor(random() * active.length);
      const opts = adj[active[i]].filter(available);
      if (!opts.length) {
        active.splice(i, 1);
        continue;
      }
      visit(opts[Math.floor(random() * opts.length)]);
    }
  for (const e of edges) if (!e.open && random() < (level < 51 ? 0.045 : 0.024)) e.open = true;
  return ['Backtracking', 'Prim', 'Depth first', 'Growing tree'][method];
}

// Spatial buckets keep swept-radius tests cheap enough to run at load time.
export class Clearance {
  buckets = new Map<number, Point[][]>();
  constructor(walls: Point[][]) {
    for (const line of walls)
      for (let i = 1; i < line.length; i++) {
        const a = line[i - 1],
          b = line[i];
        for (
          let x = Math.floor((Math.min(a.x, b.x) - 0.03) * 20);
          x <= Math.floor((Math.max(a.x, b.x) + 0.03) * 20);
          x++
        )
          for (
            let z = Math.floor((Math.min(a.z, b.z) - 0.03) * 20);
            z <= Math.floor((Math.max(a.z, b.z) + 0.03) * 20);
            z++
          ) {
            const key = x * 100 + z;
            if (!this.buckets.has(key)) this.buckets.set(key, []);
            this.buckets.get(key)!.push([a, b]);
          }
      }
  }
  at(p: Point) {
    let d = 1;
    for (const [a, b] of this.buckets.get(Math.floor(p.x * 20) * 100 + Math.floor(p.z * 20)) ?? [])
      d = Math.min(d, clearance(p, a, b));
    return d - W / 2;
  }
  // The distance function is 1-Lipschitz. Subdivide until each segment has a
  // provable margin or a blocked point. This also checks the inside of corners.
  clear(a: Point, b: Point, r: number): boolean {
    const c = lerp(a, b, 0.5),
      d = this.at(c),
      h = dist(a, b) / 2;
    if (d >= r + h) return true;
    if (d < r || h < 0.00005) return false;
    return this.clear(a, c, r) && this.clear(c, b, r);
  }
  passes(path: Point[], r: number) {
    return path.every((b, i) => (i === 0 ? this.at(b) >= r : this.clear(path[i - 1], b, r)));
  }
  closest(graph: Graph, p: Point, r: number, forbidden: number[]) {
    const options = graph.nodes.map((n, i) => ({ i, n, d: dist(n, p) })).sort((a, b) => a.d - b.d);
    return options.find(({ i, n }) => !forbidden.includes(i) && this.passes([p, n], r - 0.001))?.i;
  }
}
