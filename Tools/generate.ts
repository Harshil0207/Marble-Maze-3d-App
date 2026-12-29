export const rejections:string[]=[];
import { Clearance, Graph, carve } from './graph.ts';
import { dist, generatorVersion, rng, samples, tau, clearance } from './math.ts';
import type { Point } from './math.ts';
import { rings, grid } from './topology.ts';
export const levelSeed = (level: number) => level * 7919 + 31;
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
  if (level <= 10) return 0;
  if(level>=491) return [1,4,2,6,0,3,1,5,4,6][level-491];
  if (level < 20) return level % 4 ? 1 : 2;
  return [0, 1, 2, 3, 0, 4, 5, 1, 6, 0, 2, 1, 4, 3, 1, 5, 0, 1, 2, 6][(level - 1) % 20];
}
export function generate(level: number, seed = levelSeed(level), demo = false): Maze {
  if (!Number.isInteger(level) || level < 1 || level > 500) throw Error('Invalid level');
  for (let attempt = 0; attempt < 200; attempt++) {
    const random = rng(seed + attempt * 3571),
      w = Math.floor((level - 1) / 50),
      intro = level <= 10 && seed === levelSeed(level) ? level : 0;
    const kind = shapeFor(level),
      dual = kind === 6,
      two = dual && level >= 451;
    const count = level <= 10 ? 4 : level < 126 ? 5 : 6;
    const layout =
      kind === 2 || kind >= 5
        ? grid(level < 75 ? 7 : level < 200 ? 9 : 11, kind === 5, dual, two)
        : rings(
            count,
            kind === 3 ? 8 : kind === 4 ? 6 : 0,
            kind === 3 ? tau / 16 : kind === 4 ? 0 : intro ? tau / 32 : (Math.floor(random() * 8) * tau) / 8,
            kind === 1
          );
    const { nodes, edges, start, goal, outline, extra } = layout;
    const method = carve(layout, level, random, intro);
    const graph = new Graph(layout),
      way = graph.route(start, goal);
    if (way.length < 5 + Math.floor(w * 0.6)) { rejections.push([level,seed,attempt,'short route'].join(',')); continue; }
    const radius = level <= 10 ? 0.014 : level < 126 ? 0.013 : 0.0115;
    const walls = edges
      .filter((e) => !e.open)
      .map((e) => e.wall)
      .concat(layout.divider ?? []);
    const bounds = [...walls, [...outline, outline[0]]];
    const safe = new Clearance(bounds);
    if (edges.some((e) => e.open && !safe.passes(e.path, radius + 0.0004))) { rejections.push([level,seed,attempt,'swept clearance'].join(',')); continue; }
    const starts = [start, ...(extra ? [extra[0]] : [])];
    const reachable = new Set(starts);
    for (const i of reachable) for (const j of graph.neighbors(i)) reachable.add(j);
    if (reachable.size !== nodes.length) { rejections.push([level,seed,attempt,'connectivity'].join(',')); continue; }
    const extraWay = extra ? graph.route(...extra) : [];
    const spare = nodes.map((_, i) => i).filter((i) => !way.includes(i) && !extraWay.includes(i));
    for (let i = spare.length - 1; i > 0; i--) {
      const j = Math.floor(random() * (i + 1));
      [spare[i], spare[j]] = [spare[j], spare[i]];
    }
    if (spare.length < 4) { rejections.push([level,seed,attempt,'few branches'].join(',')); continue; }
    const taken = new Set([start, goal, ...(extra ?? [])]);
    const take = (i: number) => {
      if (i >= 0) taken.add(i);
      return i;
    };
    const pick = (test: (i: number) => boolean = () => true) =>
      take(spare.find((i) => !taken.has(i) && test(i)) ?? -1);
    const along = (f: number) => take(way[Math.floor((way.length - 1) * f)]);
    const gate = w >= 3 && w !== 4 ? take(way.at(-2)!) : -1;
    const key = gate >= 0 && (w === 5 || w >= 7) ? along(0.23) : -1;
    const switches =
      gate >= 0 && (w === 3 || w === 6 || (w === 7 && level > 360) || w === 9) ? [along(0.38)] : [];
    const checkpoint = level > 8 ? along(0.52) : -1;
    const rotor = (w === 2 && level % 2 === 0) || w === 5 || w === 9 ? along(0.7) : -1;
    const bridge =
      (w === 2 && level % 2 !== 0) || w === 5 || w === 6 || w === 8 || w === 9 ? along(0.61) : -1;
    if (
      taken.size !==
      2 + (extra ? 2 : 0) + [gate, key, ...switches, checkpoint, rotor, bridge].filter((i) => i >= 0).length
    )
      { rejections.push([level,seed,attempt,'mechanism overlap'].join(',')); continue; }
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
    if(intro>2) {
      const choices=way.slice(1,-1).filter(i=>i!==checkpoint);
      if(choices.length>=3)stars.splice(0,3,choices[0],choices[Math.floor(choices.length/2)],choices.at(-1)!);
    }
    if (stars.includes(-1) || portals.includes(-1)) { rejections.push([level,seed,attempt,'missing star or portal'].join(',')); continue; }
    stars.forEach(take);
    const holes: number[] = demo ? [38, 16, 24, 34, 2] : [];
    const cutSafe = (i: number) => safe.at(nodes[i]) > cutRadius + 0.0003;
    if (!demo && level >= 3 && level%50!==1) {
      for (const i of spare) {
        if (holes.length >= Math.min(2 + w, 1 + Math.floor(level / 6) + w)) break;
        if (!taken.has(i) && graph.neighbors(i).length === 1 && safe.at(nodes[i]) > radius + 0.003)
          holes.push(i);
      }
    }
    const cuts = [...holes, goal, ...(extra ? [extra[1]] : []), ...(bridge >= 0 ? [bridge] : [])];
    if (!cuts.every((i) => holes.includes(i) || cutSafe(i))) { rejections.push([level,seed,attempt,'unsafe hole'].join(',')); continue; }
    if (stars.some((i) => !graph.route(start, i, [...holes, goal, ...portals]).length)) { rejections.push([level,seed,attempt,'unreachable star'].join(',')); continue; }
    const routes = [way, extraWay].filter((p) => p.length).map((p) => graph.line(p));
    if (
      routes.some((path) =>
        holes.some((i) =>
          path.some((p, j) => j && clearance(nodes[i], path[j - 1], p) < cutRadius + radius)
        )
      )
    )
      { rejections.push([level,seed,attempt,'hazard near solution'].join(',')); continue; }
    const target = Math.ceil(
      16 + Math.max(...routes.map((line) => samples(line, 0.005).length)) * 0.13 + w * 2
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

  throw Error('No valid geometry for ' + level + ' / ' + seed);
}

export function hintPath(
  m: Maze,
  position: Point,
  goal: number,
  needed: number[],
  blocked: number[],
  risks: number[]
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
          (m.holes.includes(j) ? bore(m, j) : j === m.rotor ? 0.019 : cutRadius) + m.radius
      ) ||
      out.length > 15
    )
      break;
    if (!out.length || dist(p, out.at(-1)!) > 0.006) out.push(p);
  }
  return out;
}
