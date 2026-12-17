(()=>{'use strict';
const root=document.querySelector('[data-byc-scene-picker]');
if(!root)return;
const image=root.querySelector('#bycSceneImage'),caption=root.querySelector('#bycSceneCaption'),buttons=[...root.querySelectorAll('[data-byc-scene]')];
if(!image||!caption||!buttons.length)return;
let committed=0,activeRequest=0;
const reduced=matchMedia('(prefers-reduced-motion: reduce)');
reduced.addEventListener?.('change',event=>{if(event.matches){image.style.opacity='1';paint(committed,true);}});
const read=i=>({src:buttons[i].dataset.image,alt:buttons[i].dataset.alt||'Campus photograph',title:buttons[i].dataset.title||buttons[i].textContent.trim(),detail:buttons[i].dataset.caption||''});
function paint(i,commit){
 const scene=read(i),request=++activeRequest;
 buttons.forEach((b,index)=>b.setAttribute('aria-pressed',String(index===(commit?i:committed))));
 if(image.getAttribute('src')===scene.src){caption.querySelector('strong').textContent=scene.title;caption.querySelector('span').textContent=scene.detail;if(commit)committed=i;return;}
 const apply=()=>{if(request!==activeRequest)return;image.src=scene.src;image.alt=scene.alt;caption.querySelector('strong').textContent=scene.title;caption.querySelector('span').textContent=scene.detail;if(commit)committed=i;};
 if(reduced.matches){apply();return;}
 image.style.opacity='.45';
 window.setTimeout(()=>{apply();image.style.opacity='1';},100);
}
buttons.forEach((button,i)=>{
 button.addEventListener('pointerenter',e=>{if(e.pointerType==='mouse')paint(i,false)});
 button.addEventListener('focus',()=>paint(i,false));
 button.addEventListener('click',()=>paint(i,true));
});
root.addEventListener('pointerleave',()=>paint(committed,true));
root.addEventListener('focusout',e=>{if(!root.contains(e.relatedTarget))paint(committed,true)});
image.addEventListener('error',()=>{if(image.getAttribute('src')!==read(committed).src){image.src=read(committed).src;image.alt=read(committed).alt;paint(committed,true);}});
buttons.slice(1).forEach(b=>{const preload=new Image();preload.src=b.dataset.image;});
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
let visible=false,active=false,frame=0,observer=null;
const clamp=(v,a,b)=>Math.max(a,Math.min(b,v));
function reset(){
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
 const radiusX=Math.min(stage.clientWidth*.34,360),radiusY=Math.min(96,stage.clientHeight*.17);
 const spacing=Math.min(stage.clientWidth*.145,150),settle=clamp((progress-.62)/.28,0,1);
 cards.forEach((card,index)=>{
  const angle=(index/cards.length)*Math.PI*2+progress*Math.PI*2.1-Math.PI/2;
  const orbitX=Math.sin(angle)*radiusX;
  const orbitY=Math.cos(angle)*radiusY+(index-(cards.length-1)/2)*8-progress*42;
  const orbitZ=Math.cos(angle)*112-54;
  const x=orbitX*(1-settle)+(index-(cards.length-1)/2)*spacing*settle;
  const y=orbitY*(1-settle);
  const z=orbitZ*(1-settle);
  const ry=(-Math.sin(angle)*28)*(1-settle),rz=(Math.sin(angle)*5)*(1-settle);
  card.style.setProperty('--x',x.toFixed(1)+'px');
  card.style.setProperty('--y',y.toFixed(1)+'px');
  card.style.setProperty('--z',z.toFixed(1)+'px');
  card.style.setProperty('--ry',ry.toFixed(1)+'deg');
  card.style.setProperty('--rz',rz.toFixed(1)+'deg');
  card.querySelectorAll('.byc-helix-slices i').forEach((slice,sliceIndex)=>{
   const wave=Math.sin(angle+sliceIndex*.58+progress*3.2);
   const sliceX=wave*9*(1-settle),sliceY=(sliceIndex-1.5)*progress*4;
   const sliceZ=Math.cos(angle+sliceIndex*.72)*20*(1-settle);
   const sliceRy=wave*5*(1-settle);
   slice.style.setProperty('--slice-x',sliceX.toFixed(1)+'px');
   slice.style.setProperty('--slice-y',sliceY.toFixed(1)+'px');
   slice.style.setProperty('--slice-z',sliceZ.toFixed(1)+'px');
   slice.style.setProperty('--slice-ry',sliceRy.toFixed(1)+'deg');
  });
 });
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
 reset();
}
function observe(){
 if(reduce.matches||mobile.matches){story.classList.add('is-visible');deactivate();return;}
 if(!('IntersectionObserver'in window)){story.classList.add('is-visible');return;}
 observer?.disconnect();
 observer=new IntersectionObserver(entries=>{
  visible=entries.some(entry=>entry.isIntersecting);
  if(visible){story.classList.add('is-visible');activate();}else deactivate();
 },{rootMargin:'120px 0px'});
 observer.observe(story);
}
reduce.addEventListener?.('change',()=>{if(reduce.matches){story.classList.add('is-visible');deactivate();}else observe();});
mobile.addEventListener?.('change',observe);
observe();
window.addEventListener('pagehide',()=>{deactivate();observer?.disconnect();},{once:true});
})();
