// Reproducible dependency-free logic checks. Not a browser test.
const assert = require("node:assert/strict");
const fs = require("node:fs");
const path = require("node:path");
const vm = require("node:vm");
const root = path.resolve(__dirname, "..");
const load = p => fs.readFileSync(path.join(root,p),"utf8");
function el(value=""){return {value,textContent:"",style:{},hidden:false,handlers:{},addEventListener(n,f){this.handlers[n]=f;},focus(){this.focused=true;},select(){this.selected=true;},setCustomValidity(v){this.validity=v;},reportValidity(){this.reported=true;}};}
async function main(){
const home=load("UniChristBackend/wwwroot/js/byc-home.js"),contact=load("UniChristBackend/wwwroot/js/byc-contact.js");
const h=Object.fromEntries(["pfLevel","pfSchool","pfQuery","bycPfStatus","bycPfEmpty","bycPfReset"].map(k=>[k,el()]));
const cards=[{dataset:{level:"UG",school:"science"},textContent:"BCA Computing",style:{}},{dataset:{level:"PG",school:"science"},textContent:"MSc Data",style:{}},{dataset:{level:"UG",school:"business"},textContent:"BBA",style:{}}];
vm.runInNewContext(home,{document:{getElementById:id=>h[id],querySelectorAll:()=>cards}});
assert.equal(h.bycPfStatus.textContent,"3 of 3 prototype programmes");
h.pfLevel.value="UG";h.pfLevel.handlers.change();assert(cards[1].style.display==="none"&&cards[0].style.display===""&&cards[2].style.display==="");
h.pfSchool.value="business";h.pfSchool.handlers.change();assert(cards[2].style.display===""&&cards[0].style.display==="none");
h.pfQuery.value="missing";h.pfQuery.handlers.input();assert(!h.bycPfEmpty.hidden&&h.bycPfStatus.textContent.startsWith("0 "));
h.bycPfReset.handlers.click();assert(h.bycPfEmpty.hidden&&h.pfQuery.focused&&cards.every(c=>c.style.display===""));
const a=Object.fromEntries(["dirQ","dirStatus","contactPreviewForm","cpTopic","cpMsg","cpDraft","cpStatus","cpCopy","cpMail","cpCopyStatus"].map(k=>[k,el()]));
const rows=[{textContent:"Campus telephone",style:{}},{textContent:"Library",style:{}}];let clipboard="";
vm.runInNewContext(contact,{document:{getElementById:id=>a[id],querySelectorAll:()=>rows},navigator:{clipboard:{writeText:async v=>{clipboard=v;}}}});
a.dirQ.value="lib";a.dirQ.handlers.input();assert(rows[0].style.display==="none"&&a.dirStatus.textContent==="1 contacts shown");
a.dirQ.value="missing";a.dirQ.handlers.input();assert(a.dirStatus.textContent.includes("No matching"));
a.cpMsg.value="   ";a.contactPreviewForm.handlers.submit({preventDefault(){}});assert(a.cpMsg.reported&&a.cpMsg.validity);
a.cpTopic.value="Campus visit";a.cpMsg.value="Can I visit? A&B <script>";let prevented=false;
a.contactPreviewForm.handlers.submit({preventDefault(){prevented=true;}});assert(prevented&&a.cpDraft.value.includes("A&B <script>")&&!a.cpStatus.hidden);
assert(a.cpMail.href.includes("A%26B%20%3Cscript%3E")&&a.cpMail.href.startsWith("mailto:mail.yeshwanthpur@christuniversity.in?"));
await a.cpCopy.handlers.click();assert(clipboard===a.cpDraft.value&&a.cpCopyStatus.textContent==="Draft copied.");
a.cpMsg.handlers.input();assert(a.cpStatus.hidden);
assert(home===load("unichrist-web/public/js/byc-home.js")&&contact===load("unichrist-web/public/js/byc-contact.js"));
console.log("PASS: 13 flagship logic checks. Browser verification still required.");
}
main().catch(e=>{console.error(e);process.exitCode=1;});
