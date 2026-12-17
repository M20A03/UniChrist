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
const reduce=matchMedia('(prefers-reduced-motion: reduce)');
const reveal=()=>story.classList.add('is-visible');
if(reduce.matches||!('IntersectionObserver'in window)||matchMedia('(max-width: 740px)').matches){reveal();return;}
story.classList.add('is-enhanced');
const observer=new IntersectionObserver(entries=>{if(entries.some(entry=>entry.isIntersecting)){reveal();observer.disconnect();}},{threshold:.12});
observer.observe(story);
reduce.addEventListener?.('change',event=>{if(event.matches){reveal();observer.disconnect();}});
})();
