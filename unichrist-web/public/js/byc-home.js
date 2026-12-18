(()=>{'use strict';
const level=document.getElementById('pfLevel'),school=document.getElementById('pfSchool'),query=document.getElementById('pfQuery'),status=document.getElementById('bycPfStatus'),empty=document.getElementById('bycPfEmpty'),reset=document.getElementById('bycPfReset'),more=document.getElementById('bycPfMore');
if(!level||!school||!query||!status||!empty||!reset)return;
const cards=[...document.querySelectorAll('#pfResults .pf-item')],small=matchMedia('(max-width:820px)');let expanded=false,searchFrame=0;
const cardIndex=cards.map(card=>({card,level:card.dataset.level,school:card.dataset.school,text:card.textContent.toLowerCase()}));
function update(){const q=query.value.trim().toLowerCase(),l=level.value,s=school.value,filtering=!!(q||l||s),limit=small.matches?3:4;
const matches=cardIndex.filter(c=>(!l||c.level===l)&&(!s||c.school===s)&&(!q||c.text.includes(q))).map(c=>c.card),shown=(!filtering&&!expanded&&more)?matches.slice(0,limit):matches,visible=new Set(shown);
for(const c of cards)c.hidden=!visible.has(c);
status.textContent=shown.length===matches.length?matches.length+' of '+cards.length+' prototype programmes':'Showing '+shown.length+' of '+matches.length+' prototype programmes';
empty.hidden=matches.length!==0;
if(more){more.hidden=filtering||matches.length<=limit;more.setAttribute('aria-expanded',String(expanded));more.textContent=expanded?'Show fewer programmes':'Show all '+matches.length+' programmes';}
}
for(const el of [level,school])el.addEventListener('change',()=>{expanded=false;update()});
query.addEventListener('input',()=>{expanded=false;cancelAnimationFrame(searchFrame);searchFrame=requestAnimationFrame(update)});
reset.addEventListener('click',()=>{level.value=school.value=query.value='';expanded=false;update();query.focus()});
more?.addEventListener('click',()=>{expanded=!expanded;update();if(!expanded&&more.hidden)query.focus()});function restoreFinder(){
 const saved=history.state?.uniChristFinder;
 if(!saved)return;
 level.value=saved.level;school.value=saved.school;query.value=saved.query;expanded=saved.expanded;update();
 const selected=cards.find(c=>!c.hidden&&c.getAttribute('href')===saved.href);
 if(selected)selected.focus({preventScroll:true});
}
for(const card of cards)card.addEventListener('click',()=>{
 history.replaceState({...history.state,uniChristFinder:{level:level.value,school:school.value,query:query.value,expanded,href:card.getAttribute('href')}},'');
});
window.addEventListener('pageshow',e=>{if(e.persisted||performance.getEntriesByType('navigation')[0]?.type==='back_forward')restoreFinder()});
small.addEventListener?.('change',update);update();
})();
