/* Optional: node test.cjs. Simulates DOM and mouse events; not hardware testing. */
const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict'),path=require('node:path');
const code=fs.readFileSync(path.join(__dirname,'index.html'),'utf8').match(/<script>([\s\S]*?)<\/script>/)[1];
const events={},els={},noop=()=>{},ctx=new Proxy({createLinearGradient:()=>({addColorStop:noop})},{get:(o,k)=>o[k]||noop});
const vals={mode:'smooth',activation:'hold',fov:'30',speed:'12',sense:'2'};
const doc={pointerLockElement:null,addEventListener:(n,f)=>(events[n]??=[]).push(f),getElementById:id=>els[id]??={value:vals[id],textContent:'',classList:{toggle:noop},addEventListener:noop,getContext:()=>ctx}};
let callback;const win={};const sandbox={document:doc,window:win,innerWidth:1280,innerHeight:800,devicePixelRatio:1,performance:{now:()=>0},addEventListener:noop,requestAnimationFrame:f=>callback=f};
vm.createContext(sandbox);vm.runInContext(code,sandbox);
const a=win.AimCore,p={x:0,y:0,z:0},v={yaw:0,pitch:0},center={x:0,y:0,z:10,r:1},side={x:10,y:0,z:0,r:1};
assert.equal(a.selectTarget(p,v,[side,center],.5),center);
assert.equal(a.selectTarget(p,v,[side],.5),null);
assert(a.rayHit(p,v,center));assert(!a.rayHit(p,v,side));
assert(Math.abs(a.track(v,{yaw:1,pitch:.2},'snap',12,.016).yaw-1)<1e-10);
const smooth=a.track(v,{yaw:1,pitch:.2},'smooth',12,.016).yaw;assert(smooth>0&&smooth<1);
assert(Math.abs(a.track({yaw:3.13,pitch:0},{yaw:-3.13,pitch:0},'smooth',12,.016).yaw)>3);
function fire(name,e={}){for(const f of events[name]||[])f(e)}
doc.pointerLockElement=els.arena;fire('pointerlockchange');els.mode.value='snap';
fire('mousemove',{movementX:50,movementY:0});assert(Math.abs(vm.runInContext('view.yaw',sandbox)-.1)<1e-10);
fire('mousedown',{button:2});callback(16);assert.equal(els.status.textContent,'AUTO AIM: LOCKED');
fire('mousedown',{button:0});assert.equal(els.hits.textContent,1);assert.equal(els.shots.textContent,1);
fire('keydown',{code:'F2',repeat:false,preventDefault:noop});assert.equal(els.status.textContent,'AUTO AIM: OFF');
doc.pointerLockElement=null;fire('pointerlockchange');assert.equal(vm.runInContext('locked',sandbox),false);
console.log('PASS: 7 math checks; simulated mouse movement, tracking, firing, F2 toggle, release.');
