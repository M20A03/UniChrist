(()=>{const d=document.getElementById('media-dialog');if(!d)return;const items=[...document.querySelectorAll('[data-media-category]')],filters=[...document.querySelectorAll('[data-media-filter]')];filters.forEach(b=>b.addEventListener('click',()=>{filters.forEach(x=>x.setAttribute('aria-pressed',String(x===b)));items.forEach(x=>x.hidden=b.dataset.mediaFilter!=='all'&&x.dataset.mediaCategory!==b.dataset.mediaFilter);document.getElementById('media-count').textContent=items.filter(x=>!x.hidden).length+' photographs'}));
 let opener,links=[],index=0;
 function show(i){
   index=(i+links.length)%links.length;
   const link=links[index],img=link.querySelector('img'),full=document.getElementById('media-full');
   full.src=link.href;full.alt=img.alt;
   document.getElementById('media-caption').textContent=(index+1)+' / '+links.length+' · '+img.alt;
 }
 document.querySelectorAll('.media-open').forEach(link=>link.addEventListener('click',event=>{
   const grid=link.closest('.campus-contact-sheet,.media-gallery-grid');
   if(!grid||!d.showModal||event.ctrlKey||event.metaKey||event.shiftKey)return;
   event.preventDefault();opener=link;
   links=[...grid.querySelectorAll('.media-open')].filter(x=>!x.closest('[hidden]'));
   for(const b of d.querySelectorAll('.media-steps button'))b.disabled=links.length<2;
   show(links.indexOf(link));d.showModal();
 }));
 d.querySelector('#media-prev')?.addEventListener('click',()=>show(index-1));
 d.querySelector('#media-next')?.addEventListener('click',()=>show(index+1));
 d.addEventListener('keydown',event=>{
   if(['ArrowLeft','ArrowRight'].includes(event.key)){event.preventDefault();show(index+(event.key==='ArrowLeft'?-1:1))}
 });
 document.getElementById('media-close').addEventListener('click',()=>d.close());
 d.addEventListener('close',()=>opener?.focus());
})();