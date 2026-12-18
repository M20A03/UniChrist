(() => {
  'use strict';
  const list = document.querySelector('[data-print-list]');
  const status = document.querySelector('[data-print-status]');
  if (!list || !status) return;
  const file = document.querySelector('#file');
  const remove = document.querySelector('[data-remove-file]');
  const message = document.querySelector('[data-file-info]');
  function checkFile() {
    const pdf = file.files[0];
    remove.hidden = !pdf;
    const invalid = pdf && (!/\.pdf$/i.test(pdf.name) || pdf.size > 2097152 || pdf.size < 12);
    file.setCustomValidity(invalid ? 'Select a PDF up to 2 MB.' : '');
    message.textContent = !pdf ? '' : invalid ? file.validationMessage : pdf.name + ' · ' + Math.ceil(pdf.size/1024) + ' KB';
  }
  file?.addEventListener('change',checkFile);
  remove?.addEventListener('click',()=>{file.value='';checkFile();file.focus()});
  let timer, pending, stopped = false;
  function schedule() {
    clearTimeout(timer);
    if (!document.hidden && !stopped) timer = setTimeout(refresh,3500);
  }
  async function refresh() {
    if (document.hidden || stopped || pending) return;
    pending = new AbortController();
    const timeout = setTimeout(()=>pending?.abort(),9000);
    try {
      const response = await fetch(location.pathname,{credentials:'same-origin',cache:'no-store',redirect:'manual',signal:pending.signal});
      if (response.type==='opaqueredirect' || [401,403].includes(response.status)) {
        stopped=true;
        status.textContent='Sign in again to view print requests.';
        list.replaceChildren(); return;
      }
      if (!response.ok) throw Error();
      const html=await response.text();
      if (pending.signal.aborted || document.hidden) return;
      const template=document.createElement('template');
      template.innerHTML=html;
      const incoming=template.content.querySelector('[data-print-list]');
      if (!incoming) throw Error();
      const old=new Map([...list.querySelectorAll('[data-job-id]')].map(el=>[el.dataset.jobId,el]));
      let changed=false;
      for (const row of incoming.querySelectorAll('[data-job-id]')) {
        const current=old.get(row.dataset.jobId);
        old.delete(row.dataset.jobId);
        if (!current) {list.querySelector(':scope > p')?.remove();list.append(row);changed=true;}
        else if (row.dataset.jobStatus!==current.dataset.jobStatus || !!row.querySelector('a')!==!!current.querySelector('a')) {
          current.replaceWith(row);changed=true;
        }
      }
      for(const row of old.values()){row.remove();changed=true;}
      if (!list.children.length)list.replaceChildren(...incoming.children);
      if(changed||status.dataset.stale) status.textContent='Print requests updated.';
      delete status.dataset.stale;
    } catch {
      if(!document.hidden){status.textContent='Showing the last saved requests. Retrying automatically.';status.dataset.stale='1';}
    } finally {clearTimeout(timeout);pending=null;schedule();}
  }
  document.addEventListener('visibilitychange',()=>{if(document.hidden){clearTimeout(timer);pending?.abort()}else refresh()});
  window.addEventListener('pagehide',()=>{clearTimeout(timer);pending?.abort()});
  window.addEventListener('pageshow',event=>{if(event.persisted)refresh()});
  window.addEventListener('online',refresh);
  schedule();
})();