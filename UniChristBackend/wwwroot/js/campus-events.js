(()=>{'use strict';
for(const catalogue of document.querySelectorAll('[data-ce-catalogue]')){
 const q=catalogue.querySelector('[data-ce-search]'),cat=catalogue.querySelector('[data-ce-category]'),status=catalogue.querySelector('[data-ce-status]');
 const cards=[...catalogue.querySelectorAll('[data-ce-item]')],count=catalogue.querySelector('[data-ce-count]'),empty=catalogue.querySelector('[data-ce-empty]');
 const carousel=catalogue.querySelector('[data-ce-carousel]'),wheel=carousel?.querySelector('[data-ce-wheel]');
 const title=carousel?.querySelector('[data-ce-active-title]'),date=carousel?.querySelector('[data-ce-active-date]'),meta=carousel?.querySelector('[data-ce-active-meta]'),venue=carousel?.querySelector('[data-ce-active-venue]'),description=carousel?.querySelector('[data-ce-active-description]'),link=carousel?.querySelector('[data-ce-active-link]'),position=carousel?.querySelector('[data-ce-position]'),announcement=carousel?.querySelector('[data-ce-announcement]');
 const previous=carousel?.querySelector('[data-ce-previous]'),next=carousel?.querySelector('[data-ce-next]');
 const clubs=carousel?.hasAttribute('data-clubs');
 let visible=[],active=0,dragStart=null,scrollFrame=0,tiltX=0,tiltY=0;
 const mobile=window.matchMedia('(max-width: 760px)');
 const reduced=window.matchMedia('(prefers-reduced-motion: reduce)');

 function record(card){
  const heading=card.querySelector('h3'),dateNode=card.querySelector('.ce-date'),metaNode=card.querySelector('.ce-meta');
  const paragraphs=[...card.querySelectorAll('.ce-body>p')].filter(p=>p!==dateNode&&p!==metaNode);
  const action=card.querySelector('.ce-actions .ce-primary')||card.querySelector('.ce-actions a');
  return {title:heading?.textContent.trim()||'Campus record',date:dateNode?.textContent.trim()||card.dataset.category,meta:metaNode?.textContent.trim()||'',venue:clubs?'':card.dataset.venue||card.querySelector('.ce-venue')?.textContent.trim()||'Venue not confirmed in the source record.',description:paragraphs[0]?.textContent.trim()||'',href:action?.getAttribute('href')||'',action:action?.textContent.trim(),category:card.dataset.category||'Campus'};
 }
 function updateWheelTransform(){
  if(!wheel||!visible.length)return;
  const rotation=-active*360/visible.length;
  wheel.style.transform='translate(-50%,-50%) translateZ(calc(-1 * var(--ce-radius))) rotateX('+(rotation+tiltX).toFixed(2)+'deg) rotateY('+tiltY.toFixed(2)+'deg)';
 }
 function renderWheel(){
  if(!carousel||!wheel)return;
  wheel.replaceChildren();
  const n=visible.length;
  visible.forEach((card,i)=>{
   const data=record(card),face=document.createElement('div');
   face.className='ce-wheel-card';face.setAttribute('aria-hidden','true');
   face.style.setProperty('--ce-angle',(i*360/n)+'deg');
   face.style.setProperty('--ce-index',String(i));
   const kind=document.createElement('span');kind.textContent=data.category;
   const heading=document.createElement('strong');heading.textContent=data.title;
   const when=document.createElement('small');when.textContent=data.date;
   const place=document.createElement('small');place.textContent=data.venue;
   face.append(kind,heading,when,place);wheel.append(face);
  });
  wheel.style.setProperty('--ce-count',String(n));
  const radius=Math.max(128,n*32);wheel.style.setProperty('--ce-radius',radius+'px');
 }
 function show(index,announce,syncScroll=true){
  if(!visible.length||!carousel)return;
  active=(index+visible.length)%visible.length;
  const data=record(visible[active]);
  title.textContent=data.title;date.textContent=data.date;meta.textContent=data.meta;if(venue)venue.textContent=data.venue;description.textContent=data.description;link.href=data.href;
  link.hidden=!data.href;
  link.textContent=clubs?data.action:'View event details →';
  position.textContent=(active+1)+' / '+visible.length;
  updateWheelTransform();
  [...wheel.children].forEach((node,i)=>node.toggleAttribute('data-active',i===active));
  if(announce&&announcement)announcement.textContent=(clubs?'Club ':'Event ')+(active+1)+' of '+visible.length+': '+data.title;
  if(syncScroll&&mobile.matches&&stage){
   const activeCard=wheel.children[active];
   if(activeCard){const left=activeCard.offsetLeft+activeCard.offsetWidth/2-stage.clientWidth/2;if(Math.abs(stage.scrollLeft-left)>2)stage.scrollLeft=Math.max(0,left);}
  }
  previous.disabled=next.disabled=visible.length<2;
 }
 function setVisible(rows){
  const previousCard=visible[active];visible=rows;active=Math.max(0,visible.indexOf(previousCard));
  if(carousel)carousel.hidden=!visible.length;
  if(!visible.length){wheel?.replaceChildren();return;}
  renderWheel();show(active,false);
 }
 function update(){
  const term=q?.value.trim().toLocaleLowerCase()||'';let matches=[];
  for(const card of cards){
   const match=(!term||card.textContent.toLocaleLowerCase().includes(term))&&(!cat?.value||card.dataset.category===cat.value)&&(!status?.value||card.dataset.status===status.value);
   card.hidden=!match;if(match)matches.push(card);
  }
  if(count)count.textContent=matches.length+' of '+cards.length+' records';
  if(empty)empty.hidden=matches.length!==0;
  const list=catalogue.querySelector('.ce-all-events');
  if(list&&(term||cat?.value||status?.value))list.open=true;
  setVisible(matches);
 }
 previous?.addEventListener('click',()=>show(active-1,true));
 next?.addEventListener('click',()=>show(active+1,true));
 carousel?.addEventListener('keydown',event=>{
  if(event.altKey||event.ctrlKey||event.metaKey||/^(INPUT|SELECT|TEXTAREA)$/.test(event.target.tagName))return;
  if(event.key==='ArrowLeft'||event.key==='ArrowUp'){event.preventDefault();show(active-1,true);}
  else if(event.key==='ArrowRight'||event.key==='ArrowDown'){event.preventDefault();show(active+1,true);}
 });
 const stage=carousel?.querySelector('.ce-wheel-stage');
 stage?.addEventListener('pointerdown',event=>{if((mobile.matches&&event.pointerType==='touch')||event.button!==0)return;stage.setPointerCapture?.(event.pointerId);dragStart={x:event.clientX,y:event.clientY};});
 stage?.addEventListener('pointerup',event=>{
  if(!dragStart)return;const dx=event.clientX-dragStart.x,dy=event.clientY-dragStart.y;dragStart=null;
  if(!mobile.matches&&Math.abs(dy)>40&&Math.abs(dy)>Math.abs(dx))show(active+(dy<0?1:-1),true);
  else if(Math.abs(dx)>36&&Math.abs(dx)>Math.abs(dy)*1.2)show(active+(dx<0?1:-1),true);
 });
 stage?.addEventListener('pointercancel',()=>{dragStart=null;});
 stage?.addEventListener('pointermove',event=>{
  if(event.pointerType!=='mouse'||mobile.matches||reduced.matches)return;
  const rect=stage.getBoundingClientRect();
  tiltY=-((event.clientX-rect.left)/Math.max(1,rect.width)-.5)*5;
  tiltX=((event.clientY-rect.top)/Math.max(1,rect.height)-.5)*5;
  updateWheelTransform();
 });
 stage?.addEventListener('pointerleave',()=>{tiltX=0;tiltY=0;updateWheelTransform();});
 stage?.addEventListener('scroll',()=>{
  if(!mobile.matches||scrollFrame)return;
  scrollFrame=requestAnimationFrame(()=>{
   scrollFrame=0;const center=stage.scrollLeft+stage.clientWidth/2;
   let nearest=0,distance=Infinity;
   [...wheel.children].forEach((card,index)=>{const middle=card.offsetLeft+card.offsetWidth/2;const delta=Math.abs(middle-center);if(delta<distance){distance=delta;nearest=index;}});
   if(nearest!==active)show(nearest,false,false);
  });
 },{passive:true});
 mobile.addEventListener('change',()=>show(active,false));
 reduced.addEventListener('change',()=>{tiltX=tiltY=0;updateWheelTransform()});
 q?.addEventListener('input',update);cat?.addEventListener('change',update);status?.addEventListener('change',update);
 update();
}
})();