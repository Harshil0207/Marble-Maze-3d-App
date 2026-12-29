import assert from 'node:assert/strict'
import fs from 'node:fs'
import {gunzipSync} from 'node:zlib'
import {createHash} from 'node:crypto'
import {fileURLToPath} from 'node:url'
import {dist,clearance} from './math.ts'
process.chdir(fileURLToPath(new URL('../',import.meta.url)))
const {levels,worlds}=JSON.parse(fs.readFileSync('Assets/MarbleMaze/Data/Campaign.json'))
const report=fs.readFileSync('Reports/validation.csv','utf8').trim().split(/\r?\n/)
assert.equal(report.length,501)
assert.equal(levels.length,500)
const hashes=new Set()
let dual=0,min=1
for(let i=0;i<500;i++){
 const item=levels[i],id=String(i+1).padStart(3,'0')
 const data=gunzipSync(fs.readFileSync('Assets/MarbleMaze/Resources/Boards/'+id+'.bytes'))
 const m=JSON.parse(data),hash=createHash('sha256').update(data).digest('hex')
 assert.equal(hash,item.hash);assert.equal(report[i+1].split(',')[2],hash)
 assert.equal(m.world,worlds[Math.floor(i/50)])
 assert.equal(m.id,id);assert.equal(m.version,2)
 assert.equal(m.walk[0],m.start);assert.equal(m.walk.at(-1),m.goal)
 assert.equal(new Set(m.stars).size,3)
 assert(m.stars.every(n=>m.walk.includes(n)))
 assert(!m.walk.slice(0,-1).includes(m.goal))
 assert(!m.walk.some(n=>m.portals.includes(n)||m.holes.includes(n)))
 assert(m.loops.every(loop=>loop.r>m.radius))
 assert(m.index.every(n=>n>=0&&n<m.pts.length/3))
 const swept=[...m.walls.map(x=>x.path),[...m.outline,m.outline[0]]].flatMap(path=>path.slice(1).map((b,i)=>[path[i],b]))
 const segment=(a,b,c,d)=>{
   let side=(p,q,s)=>(s.x-p.x)*(q.z-p.z)-(s.z-p.z)*(q.x-p.x)
   if(side(a,b,c)*side(a,b,d)<0&&side(c,d,a)*side(c,d,b)<0)return 0
   return Math.min(clearance(a,c,d),clearance(b,c,d),clearance(c,a,b),clearance(d,a,b))
 }
 let reached=new Set(), flags=[m.key,...m.switches].filter(n=>n>=0)
 for(let j=0;j<m.walk.length;j++){
    let b=m.walk[j]
    if(b===m.gate)assert(flags.every(n=>reached.has(n)))
    reached.add(b)
    if(j===0)continue
    let a=m.walk[j-1],e=m.edges.find(e=>e.a===a&&e.b===b||e.b===a&&e.a===b)
    assert(e)
    for(let k=1;k<e.path.length;k++){
      let p=e.path[k-1],q=e.path[k]
      for(let [x,y] of swept){
        if(Math.max(p.x,q.x)+.032<Math.min(x.x,y.x)||Math.min(p.x,q.x)-.032>Math.max(x.x,y.x)||Math.max(p.z,q.z)+.032<Math.min(x.z,y.z)||Math.min(p.z,q.z)-.032>Math.max(x.z,y.z))continue
        let delta=segment(p,q,x,y)-.0045-m.radius
        assert(delta>.00034,id+' wall intrusion');min=Math.min(min,delta)
      }
    }
 }
 if(m.extra.length)dual++
 hashes.add(hash)
}
assert.equal(hashes.size,500)
let sizes=[[360,800],[412,915],[800,360],[915,412],[768,1024],[1920,1080],[330,736]]
for(let [w,h] of sizes)for(let home of [true,false]){
 let x=w>h?w*(home?.55:.72):w,y=w>h?h:h*(home?.46:.66)
 assert(Math.min(x,y)>240)
}
console.log('500 unique payloads verified against manifest and CSV. All primary walks visit all three stars and satisfy key and switch order.')
console.log('Smallest primary swept wall margin in mm:',(min*1000).toFixed(4))
console.log('Paired boards requiring joint PhysX validation:',dual)
console.log('7 framing rectangle arithmetic checks passed. No rendering or device simulation performed.')