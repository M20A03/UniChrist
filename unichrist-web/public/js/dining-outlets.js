(()=>{'use strict';
const $=id=>document.getElementById(id),buttons=[...document.querySelectorAll('[data-outlet]')],cards=[...document.querySelectorAll('[data-vendor]')],cats=[...document.querySelectorAll('[data-dx-category]')];
if(!buttons.length||!$('search'))return;
let outlet=buttons[0],cat='';
function apply(){
 const q=$('search').value.toLowerCase().trim();
 let n=0;for(const c of cards){const visible=c.dataset.vendor===outlet.dataset.outlet&&(!cat||c.dataset.category===cat)&&c.dataset.search.toLowerCase().includes(q);c.hidden=!visible;if(visible)n++;}
 $('dx-empty').hidden=n>0;
 const parts=outlet.querySelectorAll('small');$('dx-menu-title').textContent=outlet.querySelector('strong').textContent;$('dx-menu-location').textContent=parts[0].textContent+' · '+parts[1].textContent;
 if($('dx-menu-count'))$('dx-menu-count').textContent=n+' sample menu item'+(n===1?'':'s');
}
function choose(b,writeUrl=false){outlet=b;buttons.forEach(x=>x.setAttribute('aria-pressed',String(x===b)));cat='';$('search').value='';cats.forEach(x=>x.setAttribute('aria-pressed',String(!x.dataset.dxCategory)));apply();
 if(writeUrl){const url=new URL(location.href);url.searchParams.set('outlet',b.dataset.outlet);history.replaceState(null,'',url);$('dx-menu-title').focus({preventScroll:true});if(matchMedia('(max-width:760px)').matches)$('dx-menu-title').scrollIntoView({block:'start'});}
}
buttons.forEach(b=>b.addEventListener('click',()=>choose(b,true)));cats.forEach(b=>b.addEventListener('click',()=>{cat=b.dataset.dxCategory;cats.forEach(x=>x.setAttribute('aria-pressed',String(x===b)));apply()}));
$('search').addEventListener('input',apply);
const outletSearch=$('dx-outlet-search');if(outletSearch)outletSearch.addEventListener('input',()=>{const q=outletSearch.value.trim().toLowerCase();let n=0;buttons.forEach(b=>{b.hidden=!b.textContent.toLowerCase().includes(q);if(!b.hidden)n++});$('dx-outlet-count').textContent=n+' of '+buttons.length+' sample outlets';});
const requested=new URLSearchParams(location.search).get('outlet');choose(buttons.find(b=>b.dataset.outlet===requested)||buttons[0]);
})();