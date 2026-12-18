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
 const height=stage.clientHeight;
 const positions=[[0,0],[-.31,-.21],[.31,.21],[.18,-.20],[-.18,.20],[.33,-.22],[-.33,.22]];
 const ease=progress*progress*(3-2*progress);
 layers.forEach((layer,index)=>{
  const depth=Number(layer.dataset.depth);
  const [u,v]=positions[index];
  const scale=index ? 1+ease*(depth-1)*.25 : 1+ease*1.34;
  const drift=1+ease*depth*.27;
  layer.style.transform='translate3d(calc(-50% + '+(u*width*drift).toFixed(2)+'px),calc(-50% + '+(v*height*drift).toFixed(2)+'px),0) scale('+scale.toFixed(3)+')';
  layer.style.opacity=index?String(clamp((1-ease)*2.8,0,1)):'1';
 });
 if(caption)caption.textContent=progress<.6?'The courtyard, rooftop pitch and paths after dark.':'Between classes · the outdoor chessboard on the student avenue.';
}
function schedule(){if(!frame)frame=requestAnimationFrame(render);}
function activate(){
 if(active)return;active=true;root.classList.add('is-moving');
 window.addEventListener('scroll',schedule,{passive:true});
 window.addEventListener('resize',schedule,{passive:true});
 schedule();
}
function deactivate(){
 if(!active)return;active=false;root.classList.remove("is-moving");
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
window.addEventListener('pageshow',schedule);
})();