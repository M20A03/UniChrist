(()=>{'use strict';
const root=document.querySelector('[data-campus-zoom]');
if(!root)return;
const stage=root.querySelector('.campus-zoom-stage');
const layers=[...root.querySelectorAll('.campus-zoom-layer')];
const caption=root.querySelector('[data-campus-zoom-caption]');
if(!stage||!layers.length)return;
const reduce=window.matchMedia('(prefers-reduced-motion: reduce)');
const mobile=window.matchMedia('(max-width: 760px)');
let visible=false,frame=0,active=false;
const clamp=(v,min,max)=>Math.max(min,Math.min(max,v));
const reset=()=>{layers.forEach(layer=>{layer.style.transform='';layer.style.opacity='';});};
function render(){
 frame=0;
 if(!visible||reduce.matches||mobile.matches){reset();return;}
 const rect=root.getBoundingClientRect();
 const travel=Math.max(1,root.offsetHeight-window.innerHeight);
 const progress=clamp(-rect.top/travel,0,1);
 const width=stage.clientWidth;
 const radius=Math.min(width*.31,330);
 layers.forEach((layer,index)=>{
  const depth=clamp(Number(layer.dataset.depth)||5,1,9);
  const angle=(index/7)*Math.PI*2+progress*Math.PI*1.15-Math.PI/2;
  const x=Math.sin(angle)*radius+(index-3)*2;
  const y=Math.cos(angle)*Math.min(90,stage.clientHeight*.16)+(progress-.5)*(index-3)*34;
  const z=Math.cos(angle)*110+(depth-5)*14+progress*(depth-5)*18;
  const scale=1+progress*(depth-1)*.085;
  const rotateY=-Math.sin(angle)*17;
  const rotateZ=Math.sin(angle)*4;
  layer.style.transform='translate3d(calc(-50% + '+x.toFixed(1)+'px),calc(-50% + '+y.toFixed(1)+'px),'+z.toFixed(1)+'px) rotateY('+rotateY.toFixed(1)+'deg) rotateZ('+rotateZ.toFixed(1)+'deg) scale('+scale.toFixed(3)+')';
  layer.style.opacity=String(clamp(1-Math.max(0,progress-.88)*2.8,0,1));
 });
 if(caption){
  const messages=['The student avenue and everyday campus life.','Architecture, learning spaces and the rhythm of the day.','The campus after rain and into the evening.'];
  caption.textContent=messages[progress<.34?0:progress<.7?1:2];
 }
}
function schedule(){if(!frame)frame=requestAnimationFrame(render);}
function activate(){
 if(active)return;active=true;
 window.addEventListener('scroll',schedule,{passive:true});
 window.addEventListener('resize',schedule,{passive:true});
 schedule();
}
function deactivate(){
 if(!active)return;active=false;
 window.removeEventListener('scroll',schedule);
 window.removeEventListener('resize',schedule);
 if(frame){cancelAnimationFrame(frame);frame=0;}
 reset();
}
if(reduce.matches||mobile.matches){reset();}
if('IntersectionObserver'in window){
 const observer=new IntersectionObserver(entries=>{
  visible=entries.some(entry=>entry.isIntersecting);
  if(visible&&!reduce.matches&&!mobile.matches)activate();else deactivate();
 },{rootMargin:'120px 0px'});
 observer.observe(root);
 reduce.addEventListener?.('change',()=>{if(reduce.matches)deactivate();else if(visible&&!mobile.matches)activate();});
 mobile.addEventListener?.('change',()=>{if(mobile.matches)deactivate();else if(visible&&!reduce.matches)activate();});
}else{visible=true;if(!reduce.matches&&!mobile.matches)activate();}
window.addEventListener('pagehide',deactivate,{once:true});
})();