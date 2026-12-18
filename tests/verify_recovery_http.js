// Real Kestrel + disposable MySQL. Never run against a deployed or official campus service.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const {chromium} = require('playwright');
const base = process.env.BASE_URL;
const credential = process.env.CI_BROWSER_PASSWORD;
assert.equal(base,'http://127.0.0.1:5099');
assert.ok(credential && credential.length>=16);
const evidence='artifacts/recovery-http';
fs.mkdirSync(evidence,{recursive:true});
const completed=[];
const startedRun=Date.now();
const milestones=[];
function record(label){
 const now=Date.now();
 milestones.push({utc:new Date(now).toISOString(),elapsedMs:now-startedRun,label});
 completed.push(label);
}
async function main(){
 const browser=await chromium.launch({headless:true});
 try{
  async function newPage(){
   const ctx=await browser.newContext({viewport:{width:390,height:844}});
   await ctx.route('**/*',route=>route.request().url().startsWith(base+'/')?route.continue():route.abort());
   return ctx.newPage();
  }
  async function go(page,path){const r=await page.goto(base+path,{waitUntil:'domcontentloaded'});assert.ok(r&&r.ok(),path+' HTTP '+r?.status());}
  async function submit(page,form){await Promise.all([page.waitForNavigation({waitUntil:'domcontentloaded'}),form.locator('button[type=submit],button:not([type])').first().click()]);}
  async function fill(form,values){for(const [name,value] of Object.entries(values)){const field=form.locator('[name="'+name+'"]');if(await field.evaluate(el=>el.tagName==='SELECT'))await field.selectOption(String(value));else await field.fill(String(value));}}
  async function selectLabel(form,name,label){await form.locator('[name="'+name+'"]').selectOption({label});}
  async function login(page,id,target){await go(page,'/Account/Login?returnUrl='+encodeURIComponent(target));const f=page.locator('#loginForm');await fill(f,{registerNumberOrEmail:id,password:credential});await submit(page,f);assert.equal(new URL(page.url()).pathname,target);}
  async function feedback(page,phrase){assert.ok((await page.locator('body').innerText()).includes(phrase),phrase);}
  async function formAction(page,route,values,labels={}){const form=page.locator('form[action="'+route+'"]').first();await fill(form,values);for(const [name,label] of Object.entries(labels))await selectLabel(form,name,label);await submit(page,form);}
  const admin=await newPage();await login(admin,'CI-BROWSER-ADMIN','/admin/users');record('Admin sign-in');
  await go(admin,'/admin/setup');
  await formAction(admin,'/admin/setup/department',{school:'CI School',department:'CI Department'});await feedback(admin,'Project configuration saved.');
  await formAction(admin,'/admin/setup/block',{code:'CI-BLOCK',name:'CI Block',floors:2});await feedback(admin,'Project configuration saved.');
  await formAction(admin,'/admin/setup/room',{number:'CI-ROOM',floor:1,type:'CLASSROOM',capacity:30},{blockId:'CI-BLOCK'});await feedback(admin,'Project configuration saved.');
  await formAction(admin,'/admin/setup/parking',{code:'CI-SLOT',vehicleType:'FOUR_WHEELER'},{blockId:'CI-BLOCK'});await feedback(admin,'Project configuration saved.');
  await formAction(admin,'/admin/setup/vendor',{name:'CI Outlet'},{blockId:'CI-BLOCK'});await feedback(admin,'Project configuration saved.');
  await formAction(admin,'/admin/setup/item',{name:'CI Food',category:'SNACKS',price:'12.50',stock:3},{vendorId:'CI Outlet'});await feedback(admin,'Project configuration saved.');
  await go(admin,'/admin/users');
  for(const [id,role] of [['CI-STUDENT','STUDENT'],['CI-STUDENT-OTHER','STUDENT'],['CI-PRINT','PRINT_STAFF'],['CI-HOD','HOD'],['CI-FACULTY','FACULTY']]){
   await formAction(admin,'/admin/users/create',{identity:id,name:id,role,section:'CI-A',semester:1,password:credential},{department:'CI Department'});
   await feedback(admin,'Project account created.');
  }
  await go(admin,'/admin/setup');
  const scheduleForm=admin.locator('form[action="/admin/setup/schedule"]');
  const facultyId=await scheduleForm.locator('[name="facultyId"] option').filter({hasText:'CI-FACULTY'}).getAttribute('value');
  const roomId=await scheduleForm.locator('[name="roomId"] option').filter({hasText:'CI-ROOM'}).getAttribute('value');
  assert.ok(facultyId&&roomId,'CI faculty and room must be available for the test timetable');
  await fill(scheduleForm,{facultyId,roomId,code:'CI101',title:'CI Attendance Session',section:'CI-A',day:'MONDAY',period:1,start:'14:00',end:'15:00'});
  await submit(admin,scheduleForm);await feedback(admin,'Project configuration saved.');
  record('Assigned CI faculty timetable');
  await go(admin,'/admin/database-health');await feedback(admin,'Passed');record('Admin setup and MySQL health');
  await go(admin,'/admin/menu');
  const photoForm=admin.locator('section.uc-card').filter({hasText:'CI Food'}).locator('form[action="/admin/menu/photo"]');
  const fixture=await admin.locator('h1').screenshot();
  await photoForm.locator('[name=file]').setInputFiles({name:'ci.png',mimeType:'image/png',buffer:fixture});
  await submit(admin,photoForm);await feedback(admin,'Project menu photo saved.');
  record('Approved photo upload');
  const student=await newPage();await login(student,'CI-STUDENT','/student/profile');
  const studentOther=await newPage();await login(studentOther,'CI-STUDENT-OTHER','/student/attendance');
  await formAction(student,'/student/profile',{phoneNumber:'1234567890'});await feedback(student,'Contact details updated.');
  await go(student,'/student/profile');assert.equal(await student.locator('#phoneNumber').inputValue(),'1234567890');
  for(const route of ['/admin/users','/hod/analytics','/faculty/requests','/admin/database-health']){
   await student.goto(base+route,{waitUntil:'domcontentloaded'});assert.notEqual(new URL(student.url()).pathname,route);
  }
  record('Student profile persistence and cross-role denial');
  await go(student,'/student/cafeteria');
  await Promise.all([student.waitForNavigation({waitUntil:'domcontentloaded'}),student.getByRole('link',{name:'View menu'}).first().click()]);
  const food=student.locator('#menu-order');await food.getByRole('button',{name:'Add to cart'}).first().click();
  assert.match(await student.locator('#cart-summary').innerText(),/12\.50/);
  await food.locator('img').first().scrollIntoViewIfNeeded();
  await student.waitForFunction(()=>{const i=document.querySelector('#menu-order img');return i&&i.complete&&i.naturalWidth>0;});
  await food.getByRole('button',{name:'Remove one CI Food from cart'}).click();
  assert.match(await student.locator('#cart-summary').innerText(),/0 items/);
  assert.ok(await student.locator('#checkout').isDisabled());
  await food.getByRole('button',{name:'Add to cart'}).first().click();
  await submit(student,food);await feedback(student,'pickup token');
  const order=student.locator('article').filter({hasText:'CI Food'}).first();
  assert.match(await order.innerText(),/Pickup token: [1-9]/);
  await submit(student,order.locator('form[action="/student/cafeteria/cancel"]'));await feedback(student,'CANCELLED');
  record('Cafeteria menu photo, cart, token, history and cancellation');
  const pastDay=new Date(Date.now()-86400000+330*60000).toISOString().slice(0,10);
  await go(student,'/student/parking/reservations?day='+pastDay+'&hour=0');
  await feedback(student,'This interval is not bookable.');
  assert.equal(await student.locator('form[action="/student/parking/reservations"][method=post]').count(),0);
  await go(student,'/student/parking/reservations');
  const parking=student.locator('form[action="/student/parking/reservations"][method=post]');
  await selectLabel(parking,'slotId','CI-SLOT · FOUR_WHEELER');await fill(parking,{vehicleType:'FOUR_WHEELER',registration:'CITEST1234'});await submit(student,parking);await feedback(student,'confirmed.');
  const booking=student.locator('article').filter({hasText:'CITEST1234'});assert.equal(await booking.count(),1);
  await submit(student,booking.locator('form[action="/parking/reservations/cancel"]'));await feedback(student,'CANCELLED');
  record('Parking reservation and cancellation');
  const tomorrow=new Date(Date.now()+86400000+330*60000).toISOString().slice(0,10);
  const faculty=await newPage();await login(faculty,'CI-FACULTY','/faculty/requests');record('Faculty sign-in');
  const leaveDraft=await student.context().newPage();
  await go(leaveDraft,'/student/forms');
  await leaveDraft.locator('#lfReason').fill('Synthetic unsent draft');
  await go(student,'/student/forms');await formAction(student,'/student/forms',{formType:'BLUE',absenceDate:tomorrow,reason:'CI browser leave'});
  await feedback(student,'submitted for review.');
  await leaveDraft.locator('[data-leave-id]').waitFor({timeout:12000});
  assert.equal(await leaveDraft.locator('#lfReason').inputValue(),'Synthetic unsent draft');
  await leaveDraft.close();
  const hod=await newPage();await login(hod,'CI-HOD','/hod/analytics');await feedback(hod,'CI-STUDENT');
  const leave=hod.locator('article').filter({hasText:'CI browser leave'});await Promise.all([hod.waitForNavigation({waitUntil:'domcontentloaded'}),leave.getByRole('button',{name:'Approve'}).click()]);
  await student.locator('[data-leave-status]').filter({hasText:'APPROVED'}).waitFor({timeout:12000});
  await feedback(student,'0 pending in recent history');
  await go(student,'/notifications');await feedback(student,'Leave request: APPROVED');
  record('HOD leave approval and student notification, second-tab request history with draft preserved');
  await faculty.locator('#review-kind').selectOption('YELLOW');
  await go(student,'/student/forms');
  const yellowStart=Date.now();
  await formAction(student,'/student/forms',{formType:'YELLOW',absenceDate:tomorrow,reason:'CI yellow request'});
  const yellow=faculty.locator('#review-rows article[data-kind=YELLOW]');
  await yellow.waitFor({timeout:12000});
  const queueLatency=Date.now()-yellowStart;
  await yellow.locator('textarea').fill('CI review note');
  faculty.once('dialog',dialog=>dialog.accept());
  const decisionStart=Date.now();
  await Promise.all([faculty.waitForNavigation({waitUntil:'domcontentloaded'}),yellow.getByRole('button',{name:'Reject'}).click()]);
  assert.equal(await faculty.locator('#review-kind').inputValue(),'YELLOW');
  await student.locator('[data-leave-status]').filter({hasText:'REJECTED'}).waitFor({timeout:12000});
  const reviewLatency=Date.now()-decisionStart;
  await feedback(student,'CI review note');
  await feedback(student,'0 pending in recent history');
  await go(student,'/notifications');await feedback(student,'Leave request: REJECTED');
  record('Yellow leave reached filtered queue in '+queueLatency+' ms, rejection reached open history in '+reviewLatency+' ms and inbox readback matched');
  await faculty.locator('#review-kind').selectOption('BLUE');
  await go(student,'/student/forms');
  await formAction(student,'/student/forms',{formType:'BLUE',absenceDate:tomorrow,reason:'CI concurrent review'});
  await go(hod,'/hod/analytics');
  const raceId=await student.locator('[data-leave-id]').filter({hasText:'CI concurrent review'}).getAttribute('data-leave-id');
  const reviewData=async page=>{
   const form=page.locator('article form').filter({has:page.locator('input[name=requestId][value="'+raceId+'"]')});
   await form.waitFor({timeout:12000});
   return form.evaluate(el=>({url:el.action,fields:Object.fromEntries(new FormData(el))}));
  };
  const reviewers=[hod,faculty];
  const attempts=await Promise.all(reviewers.map(reviewData));
  const decisions=['APPROVED','REJECTED'];
  const results=await Promise.all(reviewers.map((p,i)=>p.request.post(attempts[i].url,{form:{...attempts[i].fields,decision:decisions[i],note:'Decision '+i}}).then(async r=>{assert.ok(r.ok());return r.text();})));
  assert.equal(results.filter(body=>/already (been reviewed|updated)/.test(body)).length,1,'one stale reviewer must be refused');
  const winner=results.findIndex((body,i)=>body.includes('Request #'+raceId+' '+decisions[i].toLowerCase()+'.'));
  assert.ok(winner>=0);
  const stable=student.locator('[data-leave-id="'+raceId+'"]');
  await stable.locator('[data-leave-status]').filter({hasText:decisions[winner]}).waitFor({timeout:12000});
  await student.reload({waitUntil:'domcontentloaded'});
  assert.equal(await stable.count(),1);
  assert.equal(await stable.locator('[data-leave-note]').innerText(),'Decision '+winner);
  assert.equal(await stable.locator('[data-leave-status]').innerText(),decisions[winner]);
  assert.deepEqual(await (await studentOther.request.get(base+'/student/forms/status')).json(),[]);
  record('Concurrent HOD and faculty decisions saved exactly one matching result and note, with cross-student isolation');
  const indiaNow=new Date(Date.now()+330*60000);
  const daysBack=(indiaNow.getUTCDay()+6)%7;
  indiaNow.setUTCDate(indiaNow.getUTCDate()-daysBack);
  const attendanceDate=indiaNow.toISOString().slice(0,10);
  await go(student,'/student/attendance');
  await go(studentOther,'/student/attendance');
  await go(faculty,'/faculty/attendance');
  const scheduleId=await faculty.locator('#scheduleId option').filter({hasText:'CI101'}).getAttribute('value');
  assert.ok(scheduleId,'CI faculty attendance schedule must be assigned');
  const attendanceUrl='/faculty/attendance?scheduleId='+scheduleId+'&date='+attendanceDate;
  await go(faculty,attendanceUrl);
  assert.equal(await faculty.locator('[data-attendance-row]').count(),2,'The assigned section should show both synthetic students');
  async function rowFor(page,name){
   const rows=page.locator('[data-attendance-row]');
   for(let index=0;index<await rows.count();index++){
    if((await rows.nth(index).locator('td').first().innerText()).trim()===name)return rows.nth(index);
   }
   throw new Error('Attendance register row missing for '+name);
  }
  async function checkRegisterInput(locator){
   assert.ok(await locator.evaluate(el=>{
    const box=el.getBoundingClientRect(), table=el.closest('table');
    return box.left>=0&&box.right<=innerWidth+1&&box.height>=44&&table.scrollWidth<=table.clientWidth+4;
   }),'Each register control must fit its mobile row without sideways scrolling');
  }
  const details=faculty.locator('.live-overview');
  assert.equal(await details.evaluate(el=>el.open),false);
  await details.locator('summary').focus();
  await faculty.keyboard.press('Enter');
  assert.equal(await details.evaluate(el=>el.open),true);
  await faculty.keyboard.press('Enter');
  const controlRow=await rowFor(faculty,'CI-STUDENT');
  let targetRow=await rowFor(faculty,'CI-STUDENT-OTHER');
  await checkRegisterInput(controlRow.locator('[data-attendance-status]'));
  assert.equal(await controlRow.locator('[data-attendance-status]').inputValue(),'unmarked');
  assert.equal(await targetRow.locator('[data-attendance-status]').inputValue(),'unmarked');
  assert.equal(await faculty.locator('[data-attendance-save]').isDisabled(),true,'Unmarked students must not be pre-saved as present or absent');
  await studentOther.waitForFunction(()=>document.querySelector('[data-live-status]')?.textContent.includes('Live updates connected'),null,{timeout:7000});
  const emptyFeed=await studentOther.evaluate(async()=>{const response=await fetch('/notifications/feed',{credentials:'same-origin',cache:'no-store'});if(!response.ok)throw new Error('Initial notification feed failed');return response.json();});
  assert.equal(emptyFeed.notifications.length,0,'The target student must begin with an empty notification feed');
  await targetRow.locator('[data-attendance-status]').selectOption('present');
  const started=Date.now();
  await submit(faculty,faculty.locator('form[data-attendance-register]'));
  await feedback(faculty,'Attendance updated for the selected class session.');
  await studentOther.waitForFunction(()=>document.querySelector('#studentAttendanceSummary')?.textContent.includes('1 of 1 sessions'),null,{timeout:7000});
  const attendanceLatency=Date.now()-started;
  assert.ok(attendanceLatency<=5000,'The first academic notification must reach an open student page within 5 seconds; measured '+attendanceLatency+'ms');
  await studentOther.waitForFunction(()=>document.querySelector('#studentAttendanceRows tr')?.textContent.includes('Present'),null,{timeout:5000});
  assert.equal(await student.locator('#studentAttendanceRows tr').count(),0,'A different student must not receive this attendance record');
  const controlSnapshot=await student.evaluate(async()=>{const response=await fetch('/student/academic/records',{credentials:'same-origin',cache:'no-store'});if(!response.ok)throw new Error('Control-student snapshot failed');return response.json();});
  assert.equal(controlSnapshot.attendance.length,0,'The control student must not read the target student\'s academic record');
  await studentOther.screenshot({path:evidence+'/student-other-attendance-live.png',fullPage:true});
  await faculty.screenshot({path:evidence+'/faculty-attendance-register.png',fullPage:true});
  targetRow=await rowFor(faculty,'CI-STUDENT-OTHER');
  await targetRow.locator('[data-attendance-status]').selectOption('absent');
  await submit(faculty,faculty.locator('form[data-attendance-register]'));
  await studentOther.waitForFunction(()=>document.querySelector('#studentAttendanceSummary')?.textContent.includes('0 of 1 sessions'),null,{timeout:7000});
  await studentOther.waitForFunction(()=>document.querySelector('#studentAttendanceRows tr')?.textContent.includes('Absent'),null,{timeout:5000});
  assert.equal(await student.locator('#studentAttendanceRows tr').count(),0);
  await go(faculty,attendanceUrl);
  targetRow=await rowFor(faculty,'CI-STUDENT-OTHER');
  await targetRow.locator('[data-attendance-status]').selectOption('unmarked');
  await submit(faculty,faculty.locator('form[data-attendance-register]'));
  await studentOther.waitForFunction(()=>document.querySelector('#studentAttendanceSummary')?.textContent.trim()==='No records'&&document.querySelectorAll('#studentAttendanceRows tr').length===0,null,{timeout:7000});
  assert.equal(await student.locator('#studentAttendanceRows tr').count(),0);
  record('Three-state faculty register, first-notification live sync within 5 seconds and cross-student isolation');
  // Recreate 20 legal weekly meetings on the assigned weekday within the service's 180-day window.
  for(let week=0;week<20;week++){
   const day=new Date(indiaNow.getTime()-week*7*86400000).toISOString().slice(0,10);
   await go(faculty,attendanceUrl.replace(attendanceDate,day));
   const row=await rowFor(faculty,'CI-STUDENT-OTHER');
   await row.locator('[data-attendance-status]').selectOption(week<17?'present':'absent');
   await submit(faculty,faculty.locator('form[data-attendance-register]'));
   await feedback(faculty,'Attendance updated for the selected class session.');
  }
  await studentOther.waitForFunction(()=>document.querySelector('#studentAttendanceSummary')?.textContent.includes('17 of 20 sessions'),null,{timeout:10000});
  const dash=await studentOther.context().newPage();
  await go(dash,'/student/dashboard');
  await dash.waitForFunction(()=>document.querySelector('[data-academic-summary]')?.textContent.includes('85.0%'));
  await go(faculty,attendanceUrl);
  const before=await studentOther.locator('#studentAttendanceRows tr').evaluateAll(rows=>rows.map(r=>[r.dataset.recordId,r.textContent]));
  assert.equal(before.length,20);
  const correction=await rowFor(faculty,'CI-STUDENT-OTHER');
  await correction.locator('[data-attendance-status]').selectOption('absent');
  const startCorrection=Date.now();
  await submit(faculty,faculty.locator('form[data-attendance-register]'));
  await feedback(faculty,'Attendance updated for the selected class session.');
  await Promise.all([
   studentOther.waitForFunction(()=>document.querySelector('#studentAttendanceSummary')?.textContent.includes('16 of 20 sessions · 80.0%'),null,{timeout:10000}),
   dash.waitForFunction(()=>document.querySelector('[data-academic-summary]')?.textContent.includes('80.0%'),null,{timeout:10000})
  ]);
  const delay=Date.now()-startCorrection;
  assert.match(await studentOther.locator('[data-attendance-plan]').textContent(),/next 7 consecutive sessions to reach 23 of 27/);
  await studentOther.locator('[data-course]').selectOption('CI101');
  assert.match(await studentOther.locator('[data-study-count]').textContent(),/16 of 20/);
  await studentOther.locator('[data-clear-filter]').click();
  const after=await studentOther.locator('#studentAttendanceRows tr').evaluateAll(rows=>rows.map(r=>[r.dataset.recordId,r.textContent]));
  assert.equal(after.length,20);
  assert.deepEqual(after.map(r=>r[0]).sort(),before.map(r=>r[0]).sort());
  assert.equal(after.filter(([id,value])=>new Map(before).get(id)!==value).length,1);
  assert.equal(await student.locator('#studentAttendanceRows tr').count(),0);
  await studentOther.screenshot({path:evidence+'/attendance-80.png',fullPage:true});
  await dash.close();
  record('Attendance correction 17/20 to 16/20, stable IDs and open dashboard in '+delay+' ms; first record '+attendanceLatency+' ms');
  await go(studentOther,'/student/marks');
  await go(student,'/student/marks');
  const marksUrl='/faculty/marks?scheduleId='+scheduleId+'&term=CIA-1&assessment=CIA-1&maximum=20';
  await go(faculty,marksUrl);
  async function markRowFor(page,name){
   const rows=page.locator('[data-mark-row]');
   for(let index=0;index<await rows.count();index++){if((await rows.nth(index).innerText()).includes(name))return rows.nth(index);}
   throw new Error('Marks register row missing for '+name);
  }
  let targetMarkRow=await markRowFor(faculty,'CI-STUDENT-OTHER');
  let scoreInput=targetMarkRow.locator('[data-mark-score]');
  await checkRegisterInput(scoreInput);
  await scoreInput.fill('0');
  await submit(faculty,faculty.locator('form[data-marks-register]'));
  await feedback(faculty,'Scores saved. Students can see the updated results immediately.');
  await studentOther.waitForFunction(()=>document.querySelector('[data-academic-summary]')?.textContent.includes('1 recent assessment record'),null,{timeout:7000});
  await studentOther.waitForFunction(()=>document.querySelector('#studentScoreRows tr')?.textContent.includes('0 / 20'),null,{timeout:5000});
  assert.equal(await studentOther.locator('#studentScoreRows tr').count(),1,'A zero score must be retained as a real score, not treated as blank');
  assert.equal(await student.locator('#studentScoreRows tr').count(),0,'A different student must not see the assessment');
  let scoreControlSnapshot=await student.evaluate(async()=>{const response=await fetch('/student/academic/records',{credentials:'same-origin',cache:'no-store'});if(!response.ok)throw new Error('Control-student score snapshot failed');return response.json();});
  assert.equal(scoreControlSnapshot.scores.length,0,'The control student must not read the target student\'s score');
  await studentOther.screenshot({path:evidence+'/student-marks-zero-live.png',fullPage:true});
  record('Marks zero score saved and visible to the target student');
  await go(faculty,marksUrl);
  targetMarkRow=await markRowFor(faculty,'CI-STUDENT-OTHER');
  scoreInput=targetMarkRow.locator('[data-mark-score]');
  await scoreInput.fill('14.5');
  await submit(faculty,faculty.locator('form[data-marks-register]'));
  await studentOther.waitForFunction(()=>document.querySelector('#studentScoreRows tr')?.textContent.includes('14.5 / 20'),null,{timeout:7000});
  assert.equal(await studentOther.locator('#studentScoreRows tr').count(),1,'Correcting a score must update the existing record rather than create a duplicate');
  assert.equal(await studentOther.locator('[data-academic-summary]').innerText().then(text=>text.includes('1 recent assessment record')),true);
  await studentOther.locator('[data-period]').selectOption('CIA-1');
  assert.match(await studentOther.locator('[data-study-count]').textContent(),/1 matching assessment/);
  await studentOther.locator('details.study-plan summary').click();
  const gradePlan=studentOther.locator('[data-grade-plan]');
  await gradePlan.locator('input').nth(0).fill('0');
  await gradePlan.locator('input').nth(1).fill('10');
  assert.equal(await gradePlan.evaluate(f=>f.checkValidity()),false);
  await gradePlan.locator('input').nth(0).fill('3');
  await gradePlan.locator('[data-add]').click();
  await gradePlan.locator('input').nth(2).fill('1');
  await gradePlan.locator('input').nth(3).fill('6');
  await gradePlan.locator('button[type=submit]').click();
  assert.match(await gradePlan.locator('output').textContent(),/9.00/);
  await studentOther.locator('[data-clear-filter]').click();
  await studentOther.screenshot({path:evidence+'/student-marks-corrected-live.png',fullPage:true});
  record('Marks correction 14.5/20 updated the same record');
  assert.equal(await student.locator('#studentScoreRows tr').count(),0);
  scoreControlSnapshot=await student.evaluate(async()=>{const response=await fetch('/student/academic/records',{credentials:'same-origin',cache:'no-store'});if(!response.ok)throw new Error('Control-student score snapshot failed');return response.json();});
  assert.equal(scoreControlSnapshot.scores.length,0);
  await go(faculty,marksUrl);
  targetMarkRow=await markRowFor(faculty,'CI-STUDENT-OTHER');
  scoreInput=targetMarkRow.locator('[data-mark-score]');
  await scoreInput.fill('21');
  assert.equal(await scoreInput.evaluate(input=>input.checkValidity()),false,'21/20 must be rejected');
  const rejected=await faculty.locator('form[data-marks-register]').evaluate(async form=>{
    const response=await fetch(form.action,{method:'POST',body:new FormData(form),credentials:'same-origin'});
    return (await response.text()).includes("save the assessment register");
  });
  assert.ok(rejected,'Server should reject an out-of-range assessment');
  const saved=await studentOther.evaluate(async()=> (await (await fetch('/student/academic/records',{cache:'no-store'})).json()).scores);
  assert.equal(saved.length,1);
  assert.equal(Number(saved[0].score),14.5);
  record('21/20 rejected by form and server; server still reports 14.5/20');
  await scoreInput.fill('');
  await submit(faculty,faculty.locator('form[data-marks-register]'));
  await studentOther.waitForFunction(()=>{const empty=document.querySelector('[data-academic-empty]');return document.querySelectorAll('#studentScoreRows tr').length===0&&empty&&!empty.hidden&&empty.textContent.includes('No assessment results have been recorded for this student yet.');},null,{timeout:7000});
  assert.equal(await student.locator('#studentScoreRows tr').count(),0);
  await studentOther.screenshot({path:evidence+'/student-marks-cleared-live.png',fullPage:true});
  record('Faculty batch marks register, zero-versus-blank, same-row correction, clear and cross-student isolation');
  await go(studentOther,'/student/timetable?span=week');
  assert.ok((await studentOther.locator('.study-agenda').innerText()).includes('CI101'));
  await go(studentOther,'/student/resources');
  await go(studentOther,'/student/examinations');
  await studentOther.locator('#exam-date').fill('2026-12-21');
  assert.equal(await studentOther.locator('#examScheduleWrap tbody tr').count(),1);
  await go(studentOther,'/student/map?room=CI');
  assert.equal(await studentOther.locator('#mapSearch').inputValue(),'CI');
  record('Course and term filters, 85% estimate, weighted grade estimate, student timetable, exam filter and map search');
  {
   // Exercise the existing time lookup after the override window without changing the server clock.
   await go(studentOther,'/student/faculty?search=CI-FACULTY');
   await go(faculty,'/faculty/location');
   const started=Date.now();
   await formAction(faculty,'/faculty/location/override',{statusType:'IN_MEETING',assignedRoomId:roomId,notes:'CI private planning note',durationMinutes:15});
   const preview=faculty.locator('tr').filter({hasText:'CI-FACULTY'});
   assert.match(await preview.innerText(),/IN_MEETING/);
   const lookup=studentOther.locator('[data-study-results] tr').filter({hasText:'CI-FACULTY'});
   await lookup.filter({hasText:'IN_MEETING'}).waitFor({timeout:12000});
   const elapsed=Date.now()-started;
   assert.match(await lookup.innerText(),/CI-ROOM/);
   assert.ok(!(await studentOther.content()).includes('CI private planning note'));
   const later=new Date(Date.now()+346*60000);
   const day=['SUNDAY','MONDAY','TUESDAY','WEDNESDAY','THURSDAY','FRIDAY','SATURDAY'][later.getUTCDay()];
   await go(studentOther,'/student/faculty?search=CI-FACULTY&day='+day+'&time='+later.toISOString().slice(11,16));
   assert.doesNotMatch(await lookup.innerText(),/IN_MEETING/);
   assert.match(await lookup.innerText(),/AVAILABLE|IN_CLASS/);
   record('Availability reached student in '+elapsed+' ms, private note absent and time lookup after the 15-minute window returned to schedule');
  }
  // Track a published class resource through withdrawal without opening any third-party site.
  await go(studentOther,'/student/resources');
  await go(faculty,'/faculty/resources');
  await formAction(faculty,'/faculty/resources',{scheduleId,title:'CI resource',kind:'NOTES',url:'https://christuniversity.in/'});
  await feedback(faculty,'Resource published.');
  const resource=studentOther.locator('article[data-course="CI101"] a').first();
  const resourcePath=await resource.getAttribute('href');
  assert.ok(resourcePath.startsWith('/student/resources/'));
  const redirect=await studentOther.request.get(base+resourcePath,{maxRedirects:0});
  assert.equal(redirect.status(),302);
  assert.equal(redirect.headers()['location'],'https://christuniversity.in/');
  await submit(faculty,faculty.locator('form[action="/faculty/resources/withdraw"]').first());
  await feedback(faculty,'Resource withdrawn.');
  assert.equal((await studentOther.request.get(base+resourcePath,{maxRedirects:0})).status(),404);
  await resource.waitFor({state:'detached',timeout:12000});
  assert.equal(await resource.count(),0);
  record('Class resource available to assigned student and denied after withdrawal');
  // Private notices use the existing department and section roster, never the public catalogue.
  {
   await go(admin,'/admin/users');
   for (const [identity,role] of [['CI-OUTSIDE','STUDENT'],['CI-REVIEWER','FACULTY']]){
    await formAction(admin,'/admin/users/create',{identity,name:identity,role,section:'CI-B',semester:1,password:credential},{department:'CI Department'});
    await feedback(admin,'Project account created.');
   }
   const outside=await newPage(), reviewer=await newPage();
   const reader='/student/announcements', writer='/faculty/announcements';
   await login(outside,'CI-OUTSIDE',reader);
   await login(reviewer,'CI-REVIEWER',writer);
   await go(studentOther,reader);
   await go(faculty,writer);
   const feed=async p=> (await p.request.get(base+'/notifications/feed')).json();
   const original=(await feed(studentOther)).unread;
   await studentOther.waitForFunction(()=>document.querySelector('[data-live-status]').textContent.includes('Live updates connected'));
   await studentOther.context().setOffline(true);
   await studentOther.locator('[data-live-refresh]').click();
   await studentOther.waitForFunction(()=>document.querySelector('[data-live-status]').textContent.includes('Connection unavailable'),null,{timeout:12000});
   await studentOther.context().setOffline(false);
   await studentOther.waitForFunction(()=>document.querySelector('[data-live-status]').textContent.includes('Live updates connected'),null,{timeout:12000});
   record('Offline notification feed recovered on reconnect');
   const form=faculty.locator('form[action="'+writer+'"]');
   await fill(form,{scheduleId,title:'CI private meeting',body:'CI private content <strong>plain text</strong>'});
   const fields=async el=>el.evaluate(e=>Object.fromEntries(new FormData(e)));
   const payload=await fields(form);
   const start=Date.now();
   await submit(faculty,form);
   await feedback(faculty,'Published to 2 enrolled students.');
   const published=studentOther.locator('#class-messages article');
   await published.waitFor({timeout:12500});
   const elapsed=Date.now()-start;
   assert.equal(await published.count(),1);
   assert.ok((await published.innerText()).includes('<strong>plain text</strong>'));
   const id=await published.getAttribute('data-notice');
   const direct=base+reader+'/'+id;
   assert.equal((await student.request.get(direct)).status(),200);
   assert.equal((await outside.request.get(direct)).status(),404);
   assert.equal((await outside.request.get(base+resourcePath,{maxRedirects:0})).status(),404);
   assert.equal(await outside.locator('#class-messages article').count(),0);
   assert.equal((await feed(outside)).notifications.some(item=>item.kind==='CLASS'),false);
   const unread=await feed(studentOther);
   assert.equal(unread.unread,original+1);
   assert.equal(unread.notifications.filter(item=>item.kind==='CLASS').length,1);
   assert.equal(unread.notifications.find(item=>item.kind==='CLASS').path,reader+'/'+id);
   const duplicate=await faculty.request.post(base+writer,{form:payload});
   assert.ok((await duplicate.text()).includes('already been submitted'));
   assert.equal((await feed(studentOther)).unread,original+1);
   for(const route of ['/news','/announcements','/']){
    const page=await outside.request.get(base+route);
    assert.equal(page.status(),200);
    assert.ok(!(await page.text()).includes('CI private meeting'));
   }
   const csrf=await reviewer.locator('input[name=__RequestVerificationToken]').first().getAttribute('value');
   const forbidden=async (route,body)=>assert.equal((await reviewer.request.post(base+route,{form:{...body,__RequestVerificationToken:csrf},maxRedirects:0})).status(),404);
   await forbidden(writer,{...payload,requestKey:'b52534ae-db85-4793-90db-2c18362d4c65'});
   const row=faculty.locator('article[data-notice="'+id+'"]');
   await row.locator('summary').click();
   const update=row.locator('form');
   await fill(update,{title:'CI revised meeting',body:'Revised time'});
   const old={...await fields(update),operation:'edit'};
   await forbidden(writer+'/change',old);
   await forbidden(writer+'/change',{...old,operation:'withdraw'});
   await submit(faculty,update);
   await feedback(faculty,'Announcement updated.');
   await published.filter({hasText:'CI revised meeting'}).waitFor({timeout:12500});
   assert.equal((await feed(studentOther)).unread,original+1);
   const stale=await faculty.request.post(base+writer+'/change',{form:{...old,operation:'withdraw'}});
   assert.ok((await stale.text()).includes('notice has changed'));
   await row.locator('summary').click();
   await Promise.all([faculty.waitForNavigation({waitUntil:'domcontentloaded'}),row.getByRole('button',{name:'Withdraw notice'}).click()]);
   await feedback(faculty,'Announcement withdrawn.');
   await published.waitFor({state:'detached',timeout:12500});
   assert.equal((await studentOther.request.get(direct)).status(),404);
   assert.equal((await feed(studentOther)).unread,original);
   assert.ok(!(await feed(studentOther)).notifications.some(item=>item.kind==='CLASS'));
   await outside.close();await reviewer.close();
   record('Private notice reached enrolled section in '+elapsed+' ms, duplicate, stale version, other section and other author denied, public pages clean, edit and withdrawal synced with inbox');
  }
  await go(student,'/student/grievance');
  await formAction(student,'/student/grievance',{category:'CAMPUS_WIFI',priority:'MEDIUM',ticketSubject:'CI network request',description:'Synthetic test in the isolated student workspace'});
  await feedback(student,'CI network request');
  await go(studentOther,'/student/grievance');
  assert.equal((await studentOther.locator('body').innerText()).includes('CI network request'),false);
  record('Grievance creation and private student history');
  {
   await go(faculty,'/faculty/grievances');
   const ticket=faculty.locator('tr').filter({hasText:'CI network request'});
   const history=student.locator('[data-ticket]').filter({hasText:'CI network request'});
   const draft=student.locator('form[action="/student/grievance"] [name=ticketSubject]');
   await draft.fill('Another unsent issue');
   for (const status of ['IN_PROGRESS','RESOLVED']){
    const form=ticket.locator('form');
    await fill(form,{newStatus:status,resolutionNotes:status==='RESOLVED'?'CI connection restored':''});
    await submit(faculty,form);
    await history.locator('[data-ticket-status]').filter({hasText:status}).waitFor({timeout:12500});
   }
   assert.equal(await draft.inputValue(),'Another unsent issue');
   assert.match(await history.innerText(),/CI connection restored/);
   await history.locator('summary').click();
   assert.match(await history.innerText(),/PENDING[\s\S]*IN_PROGRESS[\s\S]*RESOLVED/);
   assert.ok(!(await history.innerText()).includes('Ticket submitted by student.'));
   await go(student,'/notifications');
   await feedback(student,'Grievance updated: RESOLVED');
   record('Department grievance progressed to resolution, student history and inbox matched, staff audit text excluded and draft retained');
  }
  {
   const peers=[student,studentOther], route='/student/parking/reservations';
   const registrations=['CIWIN100','CIWIN200'];
   await Promise.all(peers.map(async (page,i)=>{
    await go(page,route+'?day='+tomorrow+'&hour=13');
    const form=page.locator('form[action="'+route+'"][method=post]');
    await selectLabel(form,'slotId','CI-SLOT · FOUR_WHEELER');
    await fill(form,{vehicleType:'FOUR_WHEELER',registration:registrations[i]});
   }));
   await Promise.all(peers.map(page=>submit(page,page.locator('form[action="'+route+'"][method=post]'))));
   const active=page=>page.locator('article').filter({hasText:/CIWIN/}).filter({hasText:'RESERVED'});
   const totals=await Promise.all(peers.map(p=>active(p).count()));
   assert.equal(totals[0]+totals[1],1);
   const owner=peers[totals.indexOf(1)],loser=peers[totals.indexOf(0)];
   const reservation=await active(owner).locator('input[name=id]').inputValue();
   const csrf=await loser.locator('input[name=__RequestVerificationToken]').first().inputValue();
   const denied=await loser.request.post(base+'/parking/reservations/cancel',{form:{id:reservation,__RequestVerificationToken:csrf}});
   assert.ok((await denied.text()).includes('Reservation not found or no longer cancellable'));
   await go(admin,'/admin/parking/reservations');
   assert.equal(await active(admin).count(),1);
   await submit(owner,active(owner).locator('form'));
   await feedback(owner,'Reservation cancelled.');
   await admin.reload({waitUntil:'domcontentloaded'});
   assert.equal(await active(admin).count(),0);
   record('Simultaneous requests for the same parking interval produced one booking, non-owner refused and owner cancellation reconciled with staff');
  }
  {
   const clickDecision=async (page,button)=>Promise.all([page.waitForNavigation({waitUntil:'domcontentloaded'}),button.click()]);
   const managed='/admin/campus-workflows';
   const review=async type=>{
    await go(admin,managed);
    const form=admin.locator('form[action="/admin/campus-workflows/review"]').filter({has:admin.locator('input[name=type][value="'+type+'"]')});
    await clickDecision(admin,form.locator('button[value=true]'));
    await feedback(admin,'Project record updated.');
   };
   for(const kind of ['STORE','EVENT','CLUB']){
    const route=kind==='STORE'?'/student/bookstore':'/student/registrations/'+kind.toLowerCase();
    await go(admin,managed);
    await formAction(admin,managed+'/offering',{kind,title:'CI '+kind,description:'Single place',capacity:1,price:kind==='STORE'?10:0});
    await feedback(admin,'Project record updated.');
    await go(student,route);
    await go(studentOther,route);
    const request=page=>page.locator('article').filter({hasText:'CI '+kind}).locator('form[action="/student/reservations"]');
    const original=await request(student).evaluate(el=>Object.fromEntries(new FormData(el)));
    await submit(student,request(student));
    await feedback(student,'Project record saved.');
    await submit(studentOther,request(studentOther));
    await feedback(studentOther,'Request could not be saved');
    const repeat=await student.request.post(base+'/student/reservations',{form:original});
    assert.ok((await repeat.text()).includes('Request could not be saved'));
    await review('RESERVATION');
    await go(student,route);
    await feedback(student,'CI '+kind+' · APPROVED');
    await go(studentOther,route);
    assert.equal(await request(studentOther).count(),0);
    assert.ok(!(await studentOther.locator('body').innerText()).includes('APPROVED'));
    record(kind+' single place, stale request and retry refused, approval and private history');
   }
   await go(student,'/student/lostfound');
   await formAction(student,'/student/lostfound/report',{kind:'FOUND',title:'CI test notebook',location:'CI lobby'});
   await go(studentOther,'/student/lostfound');
   assert.ok(!(await studentOther.locator('body').innerText()).includes('CI test notebook'));
   await review('REPORT');
   await go(student,'/student/lostfound');
   assert.equal(await student.locator('form[action="/student/lostfound/claim"]').count(),0);
   await go(studentOther,'/student/lostfound');
   await formAction(studentOther,'/student/lostfound/claim',{evidence:'CI synthetic detail'});
   await review('CLAIM');
   await go(studentOther,'/student/lostfound');
   await feedback(studentOther,'CI test notebook · APPROVED');
   await go(student,'/student/lostfound');
   await feedback(student,'CLOSED');
   assert.ok(!(await student.locator('body').innerText()).includes('CI synthetic detail'));
   record('Lost property moderation, claimant ownership, private evidence and closure');
   await go(admin,'/admin/users');
   for(const [identity,role] of [['CI-KITCHEN','VENDOR'],['CI-CARE','MEDICAL_STAFF'],['CI-GUARD','SECURITY_STAFF']]){
    await formAction(admin,'/admin/users/create',{identity,name:identity,role,section:'CI-A',semester:1,password:credential},{department:'CI Department'});
    await feedback(admin,'Project account created.');
   }
   await go(student,'/student/medical');
   await formAction(student,'/student/medical',{date:tomorrow,slot:'MORNING'});
   await feedback(student,'Project record saved.');
   await formAction(student,'/student/medical',{date:tomorrow,slot:'MORNING'});
   await feedback(student,'Request could not be saved');
   await go(studentOther,'/student/medical');
   await feedback(studentOther,'No requests.');
   const care=await newPage();await login(care,'CI-CARE','/medical/requests');
   await clickDecision(care,care.locator('form[action="/medical/requests"] button[value=true]'));
   await go(student,'/student/medical');
   await feedback(student,'MORNING · APPROVED');
   await care.close();
   record('Private appointment duplicate refused, other student isolated and medical staff approval visible');
   await go(admin,'/admin/setup');
   await formAction(admin,'/admin/setup/assign-vendor',{},{userId:'CI-KITCHEN',vendorId:'CI Outlet'});
   await feedback(admin,'Project configuration saved.');
   const kitchen=await newPage();
   await login(kitchen,'CI-KITCHEN','/vendor/orders');
   await go(student,'/student/cafeteria');
   await clickDecision(student,student.getByRole('link',{name:'View menu'}).first());
   const cart=student.locator('#menu-order');
   await cart.getByRole('button',{name:'Add to cart'}).first().click();
   const submitted=await cart.evaluate(el=>Object.fromEntries(new FormData(el)));
   // The client loses the reply after the first server commit. Retry the original logical request.
   await student.request.post(base+'/student/cafeteria/order',{form:submitted,maxRedirects:0});
   await student.request.post(base+'/student/cafeteria/order',{form:submitted,maxRedirects:0});
   const open=student.locator('[data-order][data-state="PLACED"]');
   await open.waitFor({timeout:12500});
   assert.equal(await open.count(),1);
   const id=await open.getAttribute('data-order');
   const mine=student.locator('[data-order="'+id+'"]');
   const staff=kitchen.locator('[data-order="'+id+'"]');
   await staff.waitFor({timeout:12500});
   assert.equal(await cart.locator('input[name^=quantities]').first().inputValue(),'1');
   for(const state of ['PREPARING','READY_FOR_PICKUP','COMPLETED']){
    await clickDecision(kitchen,staff.locator('button[value="'+state+'"]'));
    await mine.filter({hasText:state}).waitFor({timeout:12500});
   }
   await go(studentOther,'/student/cafeteria');
   assert.equal(await studentOther.locator('[data-order="'+id+'"]').count(),0);
   await kitchen.close();
   record('Dining retry with same key, live vendor queue, preserved cart, preparation, ready, pickup and order ownership');
  }
  const desk=await newPage();
  await login(desk,'CI-PRINT','/printing/desk');
  await go(student,'/student/printing');
  const print=student.locator('form[action="/student/printing"]');
  const file=print.locator('input[type=file]');
  const documentPage=await newPage();
  await documentPage.setContent('<h1>UniChrist synthetic print test</h1>');
  const pdf=await documentPage.pdf({format:'A4'});
  await documentPage.close();
  async function upload(buffer) {
    await file.setInputFiles({name:'sample.pdf',mimeType:'application/pdf',buffer});
    await fill(print,{pages:1,copies:2,mode:'BW_DOUBLE',binding:'STAPLE'});
    await submit(student,print);
  }
  async function action(page,value){
    await Promise.all([page.waitForNavigation({waitUntil:'domcontentloaded'}),page.locator('[data-job-id] button[value="'+value+'"]').first().click()]);
    await feedback(page,'Project record saved.');
  }
  await upload(Buffer.from('Synthetic invalid file without a PDF header'));
  await feedback(student,'Request could not be saved.');
  assert.equal(await student.locator('[data-job-id]').count(),0);
  await upload(pdf);
  await feedback(student,'Project record saved.');
  const attachment=await student.locator('[data-job-id] a').first().getAttribute('href');
  const ownerFile=await student.request.get(base+attachment);
  assert.deepEqual(await ownerFile.body(),pdf);
  assert.equal((await studentOther.request.get(base+attachment,{maxRedirects:0})).status(),404);
  await desk.locator('[data-job-status="PENDING"]').waitFor({timeout:12000});
  await fill(desk.locator('form[action="/printing/review"]'),{verifiedPages:1,quote:12});
  await action(desk,'QUOTE');
  await student.locator('[data-job-status="QUOTED"]').waitFor({timeout:12000});
  await action(student,'ACCEPT');
  await desk.locator('[data-job-status="APPROVED"]').waitFor({timeout:12000});
  await action(desk,'COMPLETE');
  await student.locator('[data-job-status="COMPLETED"]').waitFor({timeout:12000});
  assert.equal((await student.request.get(base+attachment,{maxRedirects:0})).status(),404);
  record('Print PDF validation, ownership, staff quote, student acceptance, completion and file removal');
  await submit(student,student.locator('form[action="/Account/LogoutPost"]').first());
  const privateResponse=await student.request.get(base+'/student/profile',{maxRedirects:0});
  assert.ok([302,401,403].includes(privateResponse.status()));
  await login(student,'CI-STUDENT','/student/profile');
  assert.equal(await student.locator('#phoneNumber').inputValue(),'1234567890');
  await go(student,'/student/printing');
  assert.equal(await student.locator('[data-job-status="COMPLETED"]').count(),1);
  record('Sign-out blocks private access and profile and print history survive a new session');
  for(const width of [320,390,768,1440,1920]){
   await student.setViewportSize({width,height:900});
   for(const route of ['/student/profile','/student/cafeteria','/student/parking/reservations','/student/forms','/notifications']){
    await go(student,route);
    assert.ok(await student.evaluate(()=>document.documentElement.scrollWidth<=innerWidth+4),route+' horizontal overflow at '+width);
   }
  }
  await student.setViewportSize({width:390,height:844});
  await go(student,'/student/profile');
  await student.screenshot({path:evidence+'/student-profile.png',fullPage:true});
  await admin.screenshot({path:evidence+'/admin-menu.png',fullPage:true});
  // Exercise actual Razor pages with authenticated synthetic contexts. Never capture login fields.
  const guest=await newPage();
  await go(guest,'/Account/Login?returnUrl=/student/profile');
  const failedLogin=guest.locator('#loginForm');
  await fill(failedLogin,{registerNumberOrEmail:'CI-STUDENT',password:'Deliberately-incorrect-synthetic-password'});
  await submit(guest,failedLogin);
  assert.ok(await failedLogin.isVisible(),'Failed sign-in must stay on the sign-in page');
  const routes={
   student:['dashboard','attendance','marks','timetable','faculty','forms','resources','examinations',
    'cafeteria','bookstore','library','parking','parking/reservations','medical','lostfound','grievance',
    'events','registrations/event','clubs','registrations/club','map','transit','printing','directory','idcard','profile','announcements'],
   faculty:['dashboard','timetable','location','attendance','marks','resources','requests','grievances','announcements'],
   hod:['dashboard','faculty','approvals','analytics'],
   admin:['dashboard','users','approvals','bookings','parking/reservations','menu','campus-workflows','logs','database-health','setup'],
   vendor:['orders'],printing:['desk'],medical:['requests'],security:['parking']
  };
  const actors={student,faculty,hod,admin,vendor:await newPage(),printing:desk,medical:await newPage(),security:await newPage()};
  await login(actors.vendor,'CI-KITCHEN','/vendor/orders');
  await login(actors.medical,'CI-CARE','/medical/requests');
  await login(actors.security,'CI-GUARD','/security/parking');
  const findings=[],problems=[];
  const out=evidence+'/signed-in';
  fs.mkdirSync(out,{recursive:true});
  for(const [role,actor] of Object.entries(actors)){
   const paths=routes[role].map(suffix=>'/'+role+'/'+suffix);
   if(role==='student')paths.push('/notifications');
   for(const route of paths){
    const denial=await guest.request.get(base+route,{maxRedirects:0});
    const guestStatus=denial.status();
    if(![302,303,401,403].includes(guestStatus))problems.push(route+' unexpected guest HTTP '+guestStatus);
    await denial.dispose();
    await actor.setViewportSize({width:390,height:844});
    const response=await actor.goto(base+route,{waitUntil:'load'});
    const destination=new URL(actor.url()).pathname;
    if(!response?.ok() || /login|denied|error/i.test(destination)){
     problems.push(route+' HTTP '+response?.status()+' at '+destination);
     continue;
    }
    for(const width of [390,320,393,852,1440]){
     await actor.setViewportSize({width,height:width===393?852:width===852?393:width===390?844:900});
     await actor.evaluate(()=>new Promise(resolve=>requestAnimationFrame(()=>requestAnimationFrame(()=>resolve()))));
     const metrics=await actor.evaluate(()=>({
      title:!!document.title.trim(),content:document.body.innerText.trim().length>20,
      overflow:Math.max(0,document.documentElement.scrollWidth-innerWidth),
      brokenLinks:document.querySelectorAll('a[href="#"]').length,
      navigationMs:Math.round(performance.getEntriesByType('navigation')[0].domContentLoadedEventEnd)
     }));
     findings.push({role,route,destination,width,guestStatus,status:response.status(),...metrics});
     if(!metrics.content||!metrics.title||metrics.overflow>4||metrics.brokenLinks)
      problems.push(route+' '+width+'px '+JSON.stringify(metrics));
     if(width===390||width===1440)await actor.screenshot({
      path:out+'/'+route.slice(1).replaceAll('/','--')+'-'+width+'.png',fullPage:true,
      animations:'disabled',mask:[actor.locator('input[type=password]')]
     });
    }
   }
  }
  fs.writeFileSync(out+'/routes.json',JSON.stringify({findings,problems},null,2));
  assert.deepEqual(problems,[]);
  assert.equal(new Set(findings.map(x=>x.route)).size,55);
  record('Invalid sign-in denied, 55 authenticated routes checked at five widths with guest controls and 110 screenshots');
  console.log('PASS: '+completed.join(' | '));
 }finally{await browser.close();fs.writeFileSync(evidence+'/result.json',JSON.stringify({scope:'Real HTTP application, isolated MySQL, synthetic users',completed,milestones},null,2));}
}
main().catch(error=>{console.error(error.stack||error.message);process.exitCode=1;});
