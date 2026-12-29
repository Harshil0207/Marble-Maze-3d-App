import fs from 'node:fs'
import {chromium} from 'playwright-core'
const browser=await chromium.launch({channel:'chrome',headless:true})
const page=await browser.newPage()
const dir='Assets/MarbleMaze/Art/'
for(let f of fs.readdirSync('Tools/Maps')){
 const data=await page.evaluate(async url=>{
 let img=new Image;img.src=url;await img.decode()
 let c=document.createElement('canvas');c.width=c.height=Math.min(1024,img.width)
 let x=c.getContext('2d');x.drawImage(img,0,0,c.width,c.height)
 let orig=c.toDataURL()
 let d=x.getImageData(0,0,c.width,c.height)
 for(let i=0;i<d.data.length;i+=4){d.data[i+3]=255-d.data[i];d.data[i]=d.data[i+1]=d.data[i+2]=0}
 x.putImageData(d,0,0)
 return [orig,c.toDataURL()]
 },'data:image/webp;base64,'+fs.readFileSync('Tools/Maps/'+f).toString('base64'))
 fs.writeFileSync(dir+f.replace('.webp','.png'),Buffer.from(data[0].split(',')[1],'base64'))
 if(f.includes('rough'))fs.writeFileSync(dir+'smooth.png',Buffer.from(data[1].split(',')[1],'base64'))
}
for(let name of ['background','foreground','mono','icon','feature','shadow','button','studio']){
const b=await page.evaluate(name=>{
 let c=document.createElement('canvas'),x=c.getContext('2d'),f=name==='feature'
 c.width=f||name==='studio'?1024:512;c.height=f?500:512
 let grad=(a,b,c,d,...cols)=>{let g=x.createLinearGradient(a,b,c,d);cols.forEach((col,i)=>g.addColorStop(i/(cols.length-1),col));return g}
 if(name==='studio'){
 x.fillStyle=grad(0,0,0,512,'#becfe7','#586579','#181418','#b78655','#432414')
 x.fillRect(0,0,1024,512)
 for(let i of [50,470,750]){x.fillStyle=i===470?'#fff4df':'#f4ffff';x.fillRect(i,90,i===750?45:175,121)}
 }else if(name==='button'){
 x.fillStyle='white';x.beginPath();x.roundRect(0,0,512,512,82);x.fill()
 }else if(name==='shadow'){
 let g=x.createRadialGradient(256,256,0,256,256,256);g.addColorStop(0,'#000c');g.addColorStop(1,'#0000');x.fillStyle=g;x.fillRect(0,0,512,512)
 }else{
 if(!['foreground','mono'].includes(name)){
 x.fillStyle=grad(0,0,512,512,'#563424','#211510');x.fillRect(0,0,c.width,512)
 }
 if(f){x.font='900 107px Arial';x.fillStyle='#fff3dc';x.fillText('MARBLE',465,203);x.fillStyle='#efbb5b';x.fillText('MAZE 3D',465,307);x.font='30px Arial';x.fillStyle='#fff3dc';x.fillText('Tilt. Navigate. Master the Maze.',465,372)}
 if(name!=='background'){
 x.translate(f?233:256,252)
 if(name==='icon'||f)x.scale(1.29,1.29)
 x.strokeStyle=name==='mono'?'white':grad(0,-163,0,163,'#fff0ba','#d89944','#ffe18c');x.lineWidth=18;x.lineCap='round'
 for(let [r,a,b] of [[151,2.36,7.94],[106,-.61,4.7],[61,1.9,6.95]]){x.beginPath();x.arc(0,0,r,a,b);x.stroke()}
 let g=x.createRadialGradient(-81,101,1,-66,133,40);['white','#ccdbea','#394457','#141016','#c89d71'].forEach((s,i)=>g.addColorStop(i/4,s))
 x.fillStyle=name==='mono'?'white':g;x.beginPath();x.arc(-66,133,34,0,7);x.fill()
 }}
 return c.toDataURL().split(',')[1]
},name)
fs.writeFileSync((['feature','icon'].includes(name)?'Play/':dir)+name+'.png',Buffer.from(b,'base64'))
}
await browser.close()