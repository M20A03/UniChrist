(() => {
 'use strict';
 const group=document.querySelector('.byc-scene-picker');
 const image=document.getElementById('bycSceneImage'), caption=document.getElementById('bycSceneCaption');
 if(!group||!image||!caption)return;
 const buttons=Array.from(group.querySelectorAll('[data-byc-scene]'));
 let committed=0, displayed=0, request=0;
 async function show(index,commit=false){
   const ticket=++request;
   const scene=buttons[index].dataset;
   if(commit)committed=index;
   buttons.forEach((button,i)=>button.setAttribute('aria-pressed',String(i===committed)));
   if(displayed===index)return;
   const candidate=new Image();
   candidate.src=scene.image;
   try { await candidate.decode(); }
   catch {
     if(ticket===request){
       if(committed===index)committed=displayed;
       buttons.forEach((button,i)=>button.setAttribute('aria-pressed',String(i===committed)));
       caption.querySelector('span').textContent='Photo unavailable. Showing the previous view.';
     }
     return;
   }
   if(ticket!==request)return;
   image.src=scene.image; image.alt=scene.alt;
   caption.querySelector('strong').textContent=scene.title;
   caption.querySelector('span').textContent=scene.caption;
   displayed=index;
 }
 buttons.forEach((button,i)=>{
   button.addEventListener('pointerenter',event=>{if(event.pointerType==='mouse')show(i)});
   button.addEventListener('focus',()=>show(i));
   button.addEventListener('click',()=>show(i,true));
 });
 group.addEventListener('pointerleave',()=>show(committed));
 group.addEventListener('focusout',event=>{if(!group.contains(event.relatedTarget))show(committed)});
})();
(()=>{'use strict';
const story=document.querySelector('[data-helix-story]');
if(!story)return;
const stage=story.querySelector('.byc-helix-stage'),cards=[...story.querySelectorAll('.byc-helix-card')];
const lines=[...story.querySelectorAll('.byc-helix-heading h2 span,.byc-helix-heading h2 em')];
if(!stage||!cards.length)return;
const basePositions=cards.map(card=>Object.fromEntries(['--x','--y','--z','--ry','--rz'].map(name=>[name,card.style.getPropertyValue(name)])));
const reduce=window.matchMedia('(prefers-reduced-motion: reduce)');
const mobile=window.matchMedia('(max-width: 740px)');
const routes=[...document.querySelectorAll('.byc-route-index-grid a')];
let visible=false,active=false,frame=0,observer=null;
const clamp=(v,a,b)=>Math.max(a,Math.min(b,v));
function reset(){
 stage.classList.remove('is-settled');
 story.classList.remove('is-enhanced');
 routes.forEach(a=>a.style.removeProperty('--lift'));
 cards.forEach((card,index)=>{
  for(const name of ['--x','--y','--z','--ry','--rz']){const value=basePositions[index][name];if(value)card.style.setProperty(name,value);else card.style.removeProperty(name);}
  card.querySelectorAll('.byc-helix-slices i').forEach(slice=>{for(const name of ['--slice-x','--slice-y','--slice-z','--slice-ry'])slice.style.removeProperty(name);});
 });
 lines.forEach(line=>line.style.removeProperty('transform'));
}
function render(){
 frame=0;
 if(!visible||reduce.matches||mobile.matches){reset();return;}
 const rect=story.getBoundingClientRect();
 const travel=Math.max(1,story.offsetHeight-window.innerHeight);
 const progress=clamp(-rect.top/travel,0,1);
 const w=stage.clientWidth,h=stage.clientHeight,cardWidth=cards[0].offsetWidth,cardHeight=cards[0].offsetHeight;
 const radiusX=Math.max(0,(w-cardWidth)*.43),radiusY=Math.max(0,(h-cardHeight)*.36);
 const spacing=Math.min(cardWidth+34,(w-cardWidth-12)/3);
 const settle=clamp((progress-.53)/.34,0,1);
 stage.classList.toggle('is-settled',settle===1);
 cards.forEach((card,index)=>{
  const angle=(index/cards.length)*Math.PI*2+progress*Math.PI*2.1-Math.PI/2;
  const orbitX=Math.sin(angle)*radiusX;
  const orbitY=Math.cos(angle)*radiusY+(index-(cards.length-1)/2)*8-progress*42;
  const orbitZ=Math.cos(angle)*112-54;
  // All seven links finish in two unobstructed rows, with the second row centred.
  const row=index<4?0:1;
  const x=orbitX*(1-settle)+(index-(row?5:1.5))*spacing*settle;
  const y=orbitY*(1-settle)+(row-.5)*(cardHeight+18)*settle;
  const z=orbitZ*(1-settle);
  const ry=(-Math.sin(angle)*28)*(1-settle),rz=(Math.sin(angle)*5)*(1-settle);
  card.style.setProperty('--x',x.toFixed(1)+'px');
  card.style.setProperty('--y',y.toFixed(1)+'px');
  card.style.setProperty('--z',z.toFixed(1)+'px');
  card.style.setProperty('--ry',ry.toFixed(1)+'deg');
  card.style.setProperty('--rz',rz.toFixed(1)+'deg');
  card.querySelectorAll('.byc-helix-slices i').forEach((slice,sliceIndex)=>{
   const wave=Math.sin(angle+sliceIndex*.58+progress*3.2);
   const sliceX=wave*3*(1-settle),sliceY=(sliceIndex-1.5)*progress*1.5*(1-settle);
   const sliceZ=Math.cos(angle+sliceIndex*.72)*20*(1-settle);
   const sliceRy=wave*5*(1-settle);
   slice.style.setProperty('--slice-x',sliceX.toFixed(1)+'px');
   slice.style.setProperty('--slice-y',sliceY.toFixed(1)+'px');
   slice.style.setProperty('--slice-z',sliceZ.toFixed(1)+'px');
   slice.style.setProperty('--slice-ry',sliceRy.toFixed(1)+'deg');
  });
 });
 routes.forEach((a,i)=>a.style.setProperty('--lift', (26*(1-clamp((progress-.64-i*.035)/.18,0,1)))+'px'));
 const split=clamp(progress/.44,0,1);
 if(lines[0])lines[0].style.transform='translateX('+(split*18).toFixed(2)+'vw)';
 if(lines[1])lines[1].style.transform='translateX('+(-split*18).toFixed(2)+'vw)';
}
function schedule(){if(!frame)frame=requestAnimationFrame(render);}
function activate(){
 if(active||reduce.matches||mobile.matches)return;
 active=true;story.classList.add('is-enhanced');
 window.addEventListener('scroll',schedule,{passive:true});
 window.addEventListener('resize',schedule,{passive:true});
 schedule();
}
function deactivate(){
 if(active){window.removeEventListener('scroll',schedule);window.removeEventListener('resize',schedule);active=false;}
 if(frame){cancelAnimationFrame(frame);frame=0;}
 if(reduce.matches||mobile.matches)reset();
}
function observe(){
 observer?.disconnect();
 if(reduce.matches||mobile.matches){story.classList.add('is-visible');deactivate();return;}
 if(!('IntersectionObserver'in window)){story.classList.add('is-visible');return;}
 story.classList.add('is-enhanced');
 observer=new IntersectionObserver(entries=>{
  visible=entries.some(entry=>entry.isIntersecting);
  if(visible){story.classList.add('is-visible');activate();}else deactivate();
 },{rootMargin:'120px 0px'});
 observer.observe(story);
}
reduce.addEventListener?.('change',observe);
mobile.addEventListener?.('change',observe);
observe();
window.addEventListener('pageshow',e=>{if(e.persisted)observe();});
window.addEventListener('pagehide',()=>{deactivate();observer?.disconnect();});
})();
