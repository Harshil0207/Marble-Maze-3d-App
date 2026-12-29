import { recipes } from './recipes.ts';
import { Clearance, Graph, carve } from './graph.ts';
import { dist, generatorVersion, rng, samples, tau, clearance } from './math.ts';
import type { Point } from './math.ts';
import { rings, grid } from './topology.ts';
export const levelSeed = (level: number) => recipes[level - 1]?.[0] ?? level * 7919 + 31;
export const cutRadius = 0.018;
export function bore(m: Maze, i: number) {
  return m.holes.includes(i) ? Math.min(m.radius + 0.0045, m.safe.at(m.nodes[i]) - 0.0002) : cutRadius;
}
export interface Maze {
  level: number;
  seed: number;
  version: number;
  attempt: number;
  kind: number;
  w: number;
  method: string;
  nodes: Point[];
  walls: Point[][];
  outline: Point[];
  bounds: Point[][];
  start: number;
  goal: number;
  graph: Graph;
  safe: Clearance;
  way: number[];
  stars: number[];
  holes: number[];
  key: number;
  gate: number;
  checkpoint: number;
  rotor: number;
  bridge: number;
  portals: number[];
  magnet: number;
  target: number;
  radius: number;
  extra?: [number, number];
  cuts: number[];
  switches: number[];
}
function shapeFor(level: number) {
  if (level <= 50) return level % 3 ? 1 : 0;
  if (level === 500) return 6;
  if (level < 20) return level % 4 ? 1 : 2;
  return [0, 1, 2, 3, 0, 4, 5, 1, 6, 0, 2, 1, 4, 3, 1, 5, 0, 1, 2, 6][(level - 1) % 20];
}
export function generate(level: number, seed = levelSeed(level), demo = false, search = false): Maze {
  if (!Number.isInteger(level) || level < 1 || level > 500) throw Error('Invalid level');
  for (let attempt = 0; attempt < (search ? 1 : 200); attempt++) {
    const random = rng(seed + attempt * 3571),
      w = Math.floor((level - 1) / 50),
      intro: number = demo ? 1 : 0;
    const kind = demo ? 0 : shapeFor(level),
      dual = kind === 6,
      two = dual && level >= 409;
    const count = demo ? 4 : level <= 25 ? 5 : 6;
    const layout =
      kind === 2 || kind >= 5
        ? grid(level < 100 ? 9 : 11, kind === 5, dual, two)
        : rings(
            count,
            kind === 3 ? 8 : kind === 4 ? 6 : 0,
            kind === 3 ? tau / 16 : kind === 4 ? 0 : intro ? 0 : (Math.floor(random() * 8) * tau) / 8,
            kind === 1,
          );
    const { nodes, edges, start, goal, outline, extra } = layout;
    const method = carve(layout, demo ? level : level + (seed % 4), random, intro);
    const graph = new Graph(layout),
      way = graph.route(start, goal);
    if (way.length < (demo ? 5 : search ? 15 : 7)) continue;
    const radius = demo ? 0.016 : level <= 25 ? 0.013 : 0.0115;
    const walls = edges
      .filter((e) => !e.open)
      .map((e) => e.wall)
      .concat(layout.divider ?? []);
    const bounds = [...walls, [...outline, outline[0]]];
    const safe = new Clearance(bounds);
    if (edges.some((e) => e.open && !safe.passes(e.path, radius + 0.0004))) continue;
    const starts = [start, ...(extra ? [extra[0]] : [])];
    const reachable = new Set(starts);
    for (const i of reachable) for (const j of graph.neighbors(i)) reachable.add(j);
    if (reachable.size !== nodes.length) continue;
    const extraWay = extra ? graph.route(...extra) : [];
    const spare = nodes.map((_, i) => i).filter((i) => !way.includes(i) && !extraWay.includes(i));
    for (let i = spare.length - 1; i > 0; i--) {
      const j = Math.floor(random() * (i + 1));
      [spare[i], spare[j]] = [spare[j], spare[i]];
    }
    if (spare.length < 4) continue;
    const taken = new Set([start, goal, ...(extra ?? [])]);
    const take = (i: number) => {
      if (i >= 0) taken.add(i);
      return i;
    };
    const pick = (test: (i: number) => boolean = () => true) =>
      take(spare.find((i) => !taken.has(i) && test(i)) ?? -1);
    const along = (f: number) => take(way[Math.floor((way.length - 1) * f)]);
    const gate = w >= 2 ? take(way.at(-2)!) : -1;
    const branch = (f: number) => {
      const pool = spare.filter(
        (i) =>
          !taken.has(i) && graph.neighbors(i).length === 1 && graph.route(start, i, [goal, gate]).length,
      );
      const anchor = nodes[way[Math.floor(f * way.length)]];
      pool.sort((a, b) => dist(nodes[a], anchor) - dist(nodes[b], anchor));
      return pool.length ? take(pool[0]) : along(f);
    };
    const key = gate >= 0 ? branch(0.27) : -1;
    const switches = w >= 3 ? [branch(0.65)] : [];
    const checkpoint = level > 8 ? along(0.52) : -1;
    const rotor =
      w === 1 || w === 4 || (w === 2 && level % 2 === 0) || w === 5 || w === 9 ? along(0.7) : -1;
    const bridge =
      (w === 2 && level % 2 !== 0) || w === 5 || w === 6 || w === 8 || w === 9 ? along(0.61) : -1;
    if (
      taken.size !==
      2 + (extra ? 2 : 0) + [gate, key, ...switches, checkpoint, rotor, bridge].filter((i) => i >= 0).length
    )
      continue;
    // Do not put stars behind a terminal socket, a teleport, or in a
    // disconnected second chamber whose ball could dock prematurely.
    const eligible = new Set([start]);
    for (const i of eligible) for (const j of graph.neighbors(i)) if (j !== goal) eligible.add(j);
    const portal = () => pick((i) => eligible.has(i) && graph.neighbors(i).length === 1);
    const portals = w === 7 || (w === 9 && level % 4 === 0) ? [portal(), portal()] : [];
    const magnet = w === 8 || w === 9 ? pick() : -1;
    const bonus = way.slice(1, -1).find((i) => !taken.has(i));
    const star = () => pick((i) => eligible.has(i));
    const stars = demo
      ? [26, 14, 19]
      : intro === 1
        ? [30, 13, 5]
        : intro === 2
          ? [29, 12, 6]
          : [bonus !== undefined ? take(bonus) : star(), star(), star()];
    if (stars.includes(-1) || portals.includes(-1)) continue;
    stars.forEach(take);
    const holes: number[] = demo ? [38, 16, 24, 34, 2] : [];
    const cutSafe = (i: number) => safe.at(nodes[i]) > cutRadius + 0.0003;
    if (!demo) {
      const risk = (i: number) => Math.min(...[...way, ...stars].map((j) => dist(nodes[i], nodes[j])));
      const ranked = new Map(spare.map((i) => [i, risk(i)]));
      spare.sort((a, b) => ranked.get(a)! - ranked.get(b)!);
      for (const i of spare) {
        if (holes.length >= (level <= 25 ? 5 : level <= 50 ? 7 : 8 + w * 2)) break;
        if (
          !taken.has(i) &&
          safe.at(nodes[i]) > radius + 0.003 &&
          graph.neighbors(i).length <= 2 &&
          [...stars, key, ...switches].every(
            (j) => j < 0 || graph.route(start, j, [...holes, i, goal, ...portals]).length,
          ) &&
          graph.neighbors(i).every((j) => graph.neighbors(j).length > 1)
        )
          holes.push(i);
      }
    }
    const cuts = [...holes, goal, ...(extra ? [extra[1]] : []), ...(bridge >= 0 ? [bridge] : [])];
    if (!cuts.every((i) => holes.includes(i) || cutSafe(i))) continue;
    if (stars.some((i) => !graph.route(start, i, [...holes, goal, ...portals]).length)) continue;
    const routes = [way, extraWay].filter((p) => p.length).map((p) => graph.line(p));
    if (
      routes.some((path) =>
        holes.some((i) =>
          path.some((p, j) => j && clearance(nodes[i], path[j - 1], p) < cutRadius + radius),
        ),
      )
    )
      continue;
    const target = Math.max(
      [level <= 25 ? 60 : 78, 105, 135, 165, 195, 225, 270, 330, 390, 480][w],
      Math.ceil(16 + Math.max(...routes.map((line) => samples(line, 0.005).length)) * 0.13 + w * 2),
    );
    return {
      level,
      seed,
      version: generatorVersion,
      kind,
      w,
      method,
      nodes,
      walls,
      outline,
      bounds,
      start,
      goal,
      graph,
      safe,
      way,
      stars,
      holes,
      key,
      gate,
      checkpoint,
      rotor,
      bridge,
      portals,
      magnet,
      target,
      radius,
      extra,
      cuts,
      switches,
      attempt,
    };
  }
  if (!search && seed !== levelSeed(level)) return { ...generate(level), seed, attempt: 200 };
  throw Error('No valid geometry for ' + level + ' / ' + seed);
}

export function hintPath(
  m: Maze,
  position: Point,
  goal: number,
  needed: number[],
  blocked: number[],
  risks: number[],
) {
  const avoid = [...m.holes, ...blocked];
  const i = m.safe.closest(m.graph, position, m.radius, avoid);
  if (i === undefined) return [];
  const dest = needed[0] ?? goal;
  let path = m.graph.route(i, dest, avoid, risks);
  // A timed gate on the only route still merits a hint up to the safe
  // waiting point. Re-evaluate when the mechanism changes.
  if (!path.length && blocked.length) {
    const timed = m.graph.route(i, dest, m.holes, risks);
    const stop = timed.findIndex((id) => blocked.includes(id));
    path = timed.slice(0, stop >= 0 ? stop : timed.length);
  }
  if (!path.length) return [];
  const out: Point[] = [];
  for (const p of samples([position, ...m.graph.line(path)], 0.009)) {
    if (
      avoid.some(
        (j) =>
          dist(p, m.nodes[j]) <
          (m.holes.includes(j) ? bore(m, j) : j === m.rotor ? 0.019 : cutRadius) + m.radius,
      ) ||
      out.length > 15
    )
      break;
    if (!out.length || dist(p, out.at(-1)!) > 0.006) out.push(p);
  }
  return out;
}
