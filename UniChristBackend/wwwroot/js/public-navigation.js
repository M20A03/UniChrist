/* Shared accessible institutional navigation. */
(()=>{'use strict';
const nav=document.getElementById('pubNavBar'),toggle=document.getElementById('pubNavToggle');if(!nav||!toggle)return;
const items=[...nav.querySelectorAll('[data-mega-item]')].map(el=>({el,trigger:el.querySelector('.pub-nav-trigger'),panel:el.querySelector('.mega-menu-panel')})).filter(x=>x.trigger&&x.panel),desktop=matchMedia('(min-width:961px)');
let openTimer,closeTimer,pinned=null;
function cancel(){clearTimeout(openTimer);clearTimeout(closeTimer);}
function closeAll(focus){cancel();pinned=null;for(const x of items){x.panel.hidden=true;x.trigger.setAttribute('aria-expanded','false');}if(focus)focus.focus();}
function open(x,pin=false){closeAll();pinned=pin?x:null;x.panel.hidden=false;x.trigger.setAttribute('aria-expanded','true');}
function mobileClose(focus=false){nav.classList.remove('is-open');toggle.setAttribute('aria-expanded','false');closeAll();if(focus)toggle.focus();}
toggle.addEventListener('click',()=>{if(nav.classList.contains('is-open'))mobileClose(true);else{nav.classList.add('is-open');toggle.setAttribute('aria-expanded','true');}});
const list=nav.querySelector('.nav-links-list');if(list&&!list.querySelector('a[href="/search"]')){const li=document.createElement('li'),a=document.createElement('a');li.className='uc-mobile-search';a.className='pub-nav-item';a.href='/search';a.textContent='Search the campus';li.append(a);list.append(li);}
const controls=[...nav.querySelectorAll('.nav-links-list > li > a,.nav-links-list > li > button')];
for(const x of items){
x.trigger.addEventListener('click',()=>{if(!x.panel.hidden&&pinned===x)closeAll();else open(x,true);});
x.trigger.addEventListener('keydown',e=>{if(e.key==='ArrowDown'){e.preventDefault();open(x,true);x.panel.querySelector('a')?.focus();}});
x.panel.addEventListener('keydown',e=>{const links=[...x.panel.querySelectorAll('a')],i=links.indexOf(document.activeElement);if(links.length&&['ArrowDown','ArrowUp'].includes(e.key)){e.preventDefault();links[(i+(e.key==='ArrowDown'?1:links.length-1))%links.length].focus();}});
x.el.addEventListener('pointerenter',e=>{if(!desktop.matches||e.pointerType!=='mouse'||pinned===x)return;cancel();openTimer=setTimeout(()=>open(x),120);});
x.el.addEventListener('pointerleave',e=>{if(!desktop.matches||e.pointerType!=='mouse')return;cancel();if(pinned!==x&&!x.el.contains(document.activeElement))closeTimer=setTimeout(()=>closeAll(),160);});
}
for(const c of controls)c.addEventListener('keydown',e=>{if(!['ArrowRight','ArrowLeft'].includes(e.key))return;e.preventDefault();const visible=controls.filter(a=>a.getClientRects().length),i=visible.indexOf(c);if(i>=0){closeAll();visible[(i+(e.key==='ArrowRight'?1:visible.length-1))%visible.length].focus();}});
document.addEventListener('click',e=>{if(!nav.contains(e.target)&&!toggle.contains(e.target)){if(nav.classList.contains('is-open'))mobileClose();else closeAll();}});
nav.addEventListener('click',e=>{if(!desktop.matches&&e.target.closest('a[href]'))mobileClose();});
window.addEventListener('pageshow',e=>{if(e.persisted)mobileClose();});
document.addEventListener('keydown',e=>{if(e.key!=='Escape')return;const active=items.find(x=>!x.panel.hidden);if(active)closeAll(active.trigger);else if(nav.classList.contains('is-open'))mobileClose(true);});
nav.addEventListener('focusout',e=>{if(e.relatedTarget&&!nav.contains(e.relatedTarget)&&!toggle.contains(e.relatedTarget))closeAll();});
desktop.addEventListener?.('change',()=>{closeAll();if(desktop.matches)mobileClose();});
const normalize=p=>p.replace(/\.html$/,'').replace(/\/$/,'')||'/';
for(const sub of document.querySelectorAll('.fx-subnav,.byc-contact-nav')){const links=[...sub.querySelectorAll('a[href]')],active=links.find(a=>normalize(new URL(a.href).pathname)===normalize(location.pathname));if(active){for(const a of links)a.removeAttribute('aria-current');active.setAttribute('aria-current','page');}}
})();
