import { ShapeUtils, Vector2 } from 'three';
import { arc } from './math.ts';
import type { Point } from './math.ts';
import { bore } from './generate.ts';
import type { Maze } from './generate.ts';

// The renderer and Rapier use exactly the same indexed triangle surface.
// The ring winding is CCW in x/z, so flip Earcut's result for +Y.
export function floorMesh(m: Maze) {
  const loops = m.cuts.map((i) =>
    arc(bore(m, i), 0, Math.PI * 2, 0.0035)
      .slice(0, -1)
      .map((p) => ({ x: p.x + m.nodes[i].x, z: p.z + m.nodes[i].z }))
  );
  const xy = (p: Point) => new Vector2(p.x, p.z);
  const triangles = ShapeUtils.triangulateShape(
    m.outline.map(xy),
    loops.map((l) => l.map(xy))
  );
  const points = [...m.outline, ...loops.flat()];
  return {
    vertices: new Float32Array(points.flatMap((p) => [p.x, 0, p.z])),
    indices: new Uint32Array(triangles.flatMap(([a, b, c]) => [a, c, b])),
    loops,
  };
}
