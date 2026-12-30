// Run via stdin from the browser project's root, using its installed Vite.
import {build} from 'vite';
import fs from 'node:fs';
const outDir=process.env.MAZE_ASSETS;
if (!outDir || !outDir.endsWith('WebBuild\\assets')) throw Error('Missing asset directory');
const levels=JSON.parse(fs.readFileSync('public/levels.json'));
if(levels.length!==500)throw Error('Expected 500 levels');
await build({build:{outDir,emptyOutDir:true},plugins:[{
  name:'offline-android', enforce:'pre',
  transform(code,id){
    if(id.endsWith('/src/main.ts')){
      if(!code.includes('navigator.serviceWorker.register'))throw Error('Review offline startup');
      return code.replace('if (import.meta.env.PROD &&','if (false &&');
    }
    if(id.endsWith('/src/game/Game.ts')){
      const next=code.replace(/const link = document.createElement\('a'\);[\s\S]*?1500\);/,'AndroidMaze.exportSave(JSON.stringify(this.save));');
      if(next===code)throw Error('Review Android save export');
      return next;
    }
  }
}]});