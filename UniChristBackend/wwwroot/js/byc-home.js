(()=>{'use strict';
const level=document.getElementById('pfLevel'),school=document.getElementById('pfSchool'),query=document.getElementById('pfQuery'),status=document.getElementById('bycPfStatus'),empty=document.getElementById('bycPfEmpty'),reset=document.getElementById('bycPfReset'),more=document.getElementById('bycPfMore');
if(!level||!school||!query||!status||!empty||!reset)return;
const cards=[...document.querySelectorAll('#pfResults .pf-item')],small=matchMedia('(max-width:820px)');let expanded=false;
function update(){const q=query.value.trim().toLowerCase(),l=level.value,s=school.value,filtering=!!(q||l||s),limit=small.matches?3:4;
const matches=cards.filter(c=>(!l||c.dataset.level===l)&&(!s||c.dataset.school===s)&&(!q||c.textContent.toLowerCase().includes(q))),shown=(!filtering&&!expanded&&more)?matches.slice(0,limit):matches,visible=new Set(shown);
for(const c of cards)c.hidden=!visible.has(c);
status.textContent=shown.length===matches.length?matches.length+' of '+cards.length+' prototype programmes':'Showing '+shown.length+' of '+matches.length+' prototype programmes';
empty.hidden=matches.length!==0;
if(more){more.hidden=filtering||matches.length<=limit;more.setAttribute('aria-expanded',String(expanded));more.textContent=expanded?'Show fewer programmes':'Show all '+matches.length+' programmes';}
}
for(const el of [level,school])el.addEventListener('change',()=>{expanded=false;update()});
query.addEventListener('input',()=>{expanded=false;update()});
reset.addEventListener('click',()=>{level.value=school.value=query.value='';expanded=false;update();query.focus()});
more?.addEventListener('click',()=>{expanded=!expanded;update()});small.addEventListener?.('change',update);update();
})();
