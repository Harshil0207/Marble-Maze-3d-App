// Check every ELF segment inside a locally extracted APK or bundle.
import fs from 'node:fs'
import path from 'node:path'
import assert from 'node:assert/strict'
const root=process.argv[2];assert(root,'Pass an extracted package directory')
let count=0
for(let f of fs.readdirSync(root,{recursive:true}).filter(p=>p.endsWith('.so'))){
 const bytes=fs.readFileSync(path.join(root,f))
 assert(bytes.readUInt32LE()===0x464c457f&&bytes[4]===2&&bytes[5]===1,'Expected little-endian ELF64: '+f)
 const u64=i=>Number(bytes.readBigUInt64LE(i))
 let valid=0
 for(let i=0;i<bytes.readUInt16LE(56);i++){
    const offset=u64(32)+i*bytes.readUInt16LE(54)
    if(bytes.readUInt32LE(offset)!==1)continue
    assert(u64(offset+48)>=16384&&(u64(offset+8)-u64(offset+16))%16384===0,'Misaligned PT_LOAD: '+f)
    valid++
 }
 assert(valid>0);count++;console.log(f,valid,'LOAD segments')
}
assert(count>0,'No native libraries found')
console.log(count,'ELF64 libraries passed')