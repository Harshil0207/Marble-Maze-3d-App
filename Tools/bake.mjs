import fs from 'node:fs'
import {gzipSync} from 'node:zlib'
import {createHash} from 'node:crypto'
import {generate,bore,rejections} from './generate.ts'
import {floorMesh} from './floor.ts'
import {clearance,dist,shapes,samples} from './math.ts'
import assert from 'node:assert/strict'
import {fileURLToPath} from 'node:url'
process.chdir(fileURLToPath(new URL('../',import.meta.url)))
const worlds=['Oak Workshop','Walnut Library','Bamboo Garden','Marble Palace','Frozen Lake','Clockwork Foundry','Forgotten Temple','Circuit Lab','Orbital Observatory','Master Labyrinth']
const hash=s=>createHash('sha256').update(s).digest('hex'), seen=new Set(), manifest=[], csv=['id,seed,layoutSHA256,minSampledMarginMm,reachableStars,structural,physx,manual,jointPlan,failureReason']
const area=p=>p.reduce((s,v,i)=>{let q=p[(i+1)%p.length];return s+(v.x*q.z-v.z*q.x)/2},0)
for(let level=1;level<=500;level++){
 const m=generate(level), {seed,nodes,walls,outline,start,goal,way,stars,holes,key,gate,checkpoint,rotor,bridge,magnet,portals,switches,extra=[],radius,cuts,w}=m
 const ids=String(level).padStart(3,'0'), lock=[key,...switches].filter(i=>i>=0)
 assert.equal(new Set(stars).size,3)
 const edges=m.graph.links.flat().filter((e,i,a)=>a.indexOf(e)===i).map(({a,b,path})=>({a,b,path}))
 // A constructive walk returns from each side excursion before entering either cup.
 const walk=[start];let closed=lock.length?[gate]:[]
 for(const i of [...lock,...stars,goal]){
   if(!lock.includes(i))closed=[]
   let path=m.graph.route(walk.at(-1),i,[...holes,...portals,...closed,...(i===goal?[]:[goal])])
   assert(path.length,ids+' unreachable '+i); walk.push(...path.slice(1))
 }
 const lines=[m.graph.line(walk),...(extra.length?[m.graph.line(m.graph.route(...extra))]:[])]
 let margin=1,hazard=1
 for(let line of lines){
   assert(line.length>1&&m.safe.passes(line,radius+.00035),ids)
   for(let p of samples(line,.002))margin=Math.min(margin,m.safe.at(p)-radius)
   for(let i=1;i<line.length;i++)for(let h of holes)hazard=Math.min(hazard,clearance(nodes[h],line[i-1],line[i])-bore(m,h)-radius)
 }
 assert(hazard>0,ids+' hazard')
 if(checkpoint>=0)assert(m.safe.at(nodes[checkpoint])>radius)
 const loops=[...cuts.map(i=>({node:i,r:bore(m,i)}))]
 const floor=floorMesh(m), pts=Array.from(floor.vertices), index=Array.from(floor.indices)
 let total=0
 for(let i=0;i<index.length;i+=3){
 const a=index.slice(i,i+3).map(j=>({x:pts[j*3],z:pts[j*3+2]}))
 total-=area(a)
 }
 assert(Math.abs(total-Math.abs(area(outline))+floor.loops.reduce((s,l)=>s+Math.abs(area(l)),0))<1e-6,ids+' area')
 // Orientation-independent signature of wall endpoints in a frame fixed to the spawn.
 const vec=nodes[start],sig=[1,-1].map(sign=>walls.map(l=>[l[0],l.at(-1)].map(p=>[Math.round((p.x*vec.x+p.z*vec.z)*1e7),sign*Math.round((p.x*vec.z-p.z*vec.x)*1e7)]).sort().join('/')).sort().join(';')).sort()[0]
 assert(!seen.has(sig),ids+' duplicate');seen.add(sig)
 let length=0,turns=0
 for(let i=1;i<way.length;i++){
 let a=nodes[way[i-1]],b=nodes[way[i]],c=nodes[way[i+1]]
 length+=dist(a,b);if(c&&Math.abs((a.x-b.x)*(c.z-b.z)-(a.z-b.z)*(c.x-b.x))>.001)turns++
 }
 const upper=w===8&&level%3===0
 const features={upper,ice:w===4,fragile:w===6,sliding:w===5||w===8,rotating:w===9,dropHeight:upper?.084:0,rotorPeriod:rotor<0?0:5.6}
 const metadata={features,id:ids,level,seed,version:2,attempt:m.attempt,world:worlds[w],w,method:m.method,shape:shapes[m.kind],par:m.target+10,length,turns,choices:way.filter(i=>m.graph.neighbors(i).length>2).length,hazard,margin,window:rotor<0?0:2.6,stars,starIds:stars.map((_,i)=>ids+'-'+i),key,gate,switches,checkpoint,extra}
 const data=JSON.stringify({...metadata,nodes,walls:walls.map(path=>({path})),outline,edges,start,goal,way,walk,holes,rotor,bridge,magnet,portals,radius,loops,pts,index},(_,v)=>typeof v==='number'?+v.toFixed(8):v)
 const digest=hash(data)
 fs.writeFileSync('Assets/MarbleMaze/Resources/Boards/'+ids+'.bytes',gzipSync(data))
 manifest.push({...metadata,hash:digest})
 csv.push([ids,seed,digest,(margin*1000).toFixed(3),3,'pass','unverified','unverified',extra.length?'unverified':'n/a',''].join(','))
}
fs.writeFileSync('Assets/MarbleMaze/Data/Campaign.json',JSON.stringify({worlds,levels:manifest},null,2))
fs.writeFileSync('Reports/validation.csv',csv.join('\n')+'\n')
fs.writeFileSync('Reports/rejected.csv','level,seed,attempt,reason\n'+rejections.join('\n')+'\n')
console.log(seen.size,'unique layouts, structural routes and surface areas passed')