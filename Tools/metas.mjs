import fs from 'node:fs'
import {createHash} from 'node:crypto'
const guids=new Set()
for(const path of fs.readdirSync('Assets',{recursive:true}).sort()){
 if(path.endsWith(".gitkeep"))continue;const key=path.replaceAll('\\','/');if(key.endsWith('.meta'))continue
 const p='Assets/'+key
 const dir=fs.statSync(p).isDirectory(),guid=createHash('sha256').update('marble-maze-native-v1/'+key).digest('hex').slice(0,32)
 const type=dir?'DefaultImporter':key.endsWith('.cs')?'MonoImporter':key.endsWith('.asmdef')?'AssemblyDefinitionImporter':/\.(bytes|txt|json)$/.test(key)?'TextScriptImporter':null
 if(!fs.existsSync(p+'.meta'))fs.writeFileSync(p+'.meta','fileFormatVersion: 2\nguid: '+guid+'\n'+(dir?'folderAsset: yes\n':'')+(type?type+':\n  externalObjects: {}\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n':''))
 const id=fs.readFileSync(p+'.meta','utf8').match(/guid: ([a-f0-9]{32})/)[1]
 if(guids.has(id))throw Error('Duplicate '+p)
 guids.add(id)
}
console.log('Asset and folder GUIDs checked:',guids.size)