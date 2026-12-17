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
  const admin=await newPage();await login(admin,'CI-BROWSER-ADMIN','/admin/users');completed.push('Admin sign-in');
  await go(admin,'/admin/setup');
  await formAction(admin,'/admin/setup/department',{school:'CI School',department:'CI Department'});await feedback(admin,'Project configuration saved.');
  await formAction(admin,'/admin/setup/block',{code:'CI-BLOCK',name:'CI Block',floors:2});await feedback(admin,'Project configuration saved.');
  await formAction(admin,'/admin/setup/room',{number:'CI-101',floor:1,type:'CLASSROOM',capacity:40},{blockId:'CI-BLOCK'});await feedback(admin,'Project configuration saved.');
  await formAction(admin,'/admin/setup/parking',{code:'CI-SLOT',vehicleType:'FOUR_WHEELER'},{blockId:'CI-BLOCK'});await feedback(admin,'Project configuration saved.');
  await formAction(admin,'/admin/setup/vendor',{name:'CI Outlet'},{blockId:'CI-BLOCK'});await feedback(admin,'Project configuration saved.');
  await formAction(admin,'/admin/setup/item',{name:'CI Food',category:'SNACKS',price:'12.50',stock:3},{vendorId:'CI Outlet'});await feedback(admin,'Project configuration saved.');
  await go(admin,'/admin/users');
  for(const [id,role] of [['CI-STUDENT','STUDENT'],['CI-STUDENT-2','STUDENT'],['CI-HOD','HOD'],['CI-FACULTY','FACULTY']]){
   await formAction(admin,'/admin/users/create',{identity:id,name:id,role,section:'CI-A',semester:1,password:credential},{department:'CI Department'});
   await feedback(admin,'Project account created.');
  }
  const istNow=new Date(Date.now()+330*60000),sessionDate=istNow.toISOString().slice(0,10),dayName=['SUNDAY','MONDAY','TUESDAY','WEDNESDAY','THURSDAY','FRIDAY','SATURDAY'][istNow.getUTCDay()];
  await go(admin,'/admin/setup');
  await formAction(admin,'/admin/setup/schedule',{code:'CI-LIVE',title:'CI Live Course',section:'CI-A',day:dayName,period:1,start:'08:00',end:'09:00'},{facultyId:'CI-FACULTY',roomId:'CI-BLOCK · CI-101'});
  await feedback(admin,'Project configuration saved.');
  await go(admin,'/admin/database-health');await feedback(admin,'Passed');completed.push('Admin setup and MySQL health');
  await go(admin,'/admin/menu');
  const photoForm=admin.locator('section.uc-card').filter({hasText:'CI Food'}).locator('form[action="/admin/menu/photo"]');
  const fixture=await admin.locator('h1').screenshot();
  await photoForm.locator('[name=file]').setInputFiles({name:'ci.png',mimeType:'image/png',buffer:fixture});
  await submit(admin,photoForm);await feedback(admin,'Project menu photo saved.');
  completed.push('Approved photo upload');
  const student=await newPage();await login(student,'CI-STUDENT','/student/profile');
  await formAction(student,'/student/profile',{phoneNumber:'1234567890'});await feedback(student,'Contact details updated.');
  await go(student,'/student/profile');assert.equal(await student.locator('#phoneNumber').inputValue(),'1234567890');
  for(const route of ['/admin/users','/hod/analytics','/faculty/requests','/admin/database-health']){
   await student.goto(base+route,{waitUntil:'domcontentloaded'});assert.notEqual(new URL(student.url()).pathname,route);
  }
  completed.push('Student profile persistence and cross-role denial');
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
  completed.push('Cafeteria menu photo, cart, token, history and cancellation');
  const pastDay=new Date(Date.now()-86400000+330*60000).toISOString().slice(0,10);
  await go(student,'/student/parking/reservations?day='+pastDay+'&hour=0');
  await feedback(student,'This interval is not bookable.');
  assert.equal(await student.locator('form[action="/student/parking/reservations"][method=post]').count(),0);
  await go(student,'/student/parking/reservations');
  const parking=student.locator('form[action="/student/parking/reservations"][method=post]');
  await selectLabel(parking,'slotId','CI-SLOT · FOUR_WHEELER');await fill(parking,{vehicleType:'FOUR_WHEELER',registration:'CITEST1234'});await submit(student,parking);await feedback(student,'confirmed.');
  const booking=student.locator('article').filter({hasText:'CITEST1234'});assert.equal(await booking.count(),1);
  await submit(student,booking.locator('form[action="/parking/reservations/cancel"]'));await feedback(student,'CANCELLED');
  completed.push('Parking reservation and cancellation');
  const tomorrow=new Date(Date.now()+86400000+330*60000).toISOString().slice(0,10);
  await go(student,'/student/forms');await formAction(student,'/student/forms',{formType:'BLUE',absenceDate:tomorrow,reason:'CI browser leave'});
  await feedback(student,'submitted for review.');
  const hod=await newPage();await login(hod,'CI-HOD','/hod/analytics');await feedback(hod,'CI-STUDENT');
  const leave=hod.locator('article').filter({hasText:'CI browser leave'});await Promise.all([hod.waitForNavigation({waitUntil:'domcontentloaded'}),leave.getByRole('button',{name:'Approve'}).click()]);
  await go(student,'/student/forms');await feedback(student,'APPROVED');
  await go(student,'/notifications');await feedback(student,'Leave request: APPROVED');
  completed.push('HOD leave approval and student notification');
  const faculty=await newPage();await login(faculty,'CI-FACULTY','/faculty/attendance');completed.push('Faculty sign-in');
  await go(student,'/student/attendance');
  const studentTwo=await newPage();await login(studentTwo,'CI-STUDENT-2','/student/attendance');
  const registerFilter=faculty.locator('form[method="get"][action="/faculty/attendance"]');
  await selectLabel(registerFilter,'scheduleId',`CI-LIVE · CI-A · ${dayName} · Period 1`);
  await fill(registerFilter,{date:sessionDate});await submit(faculty,registerFilter);
  assert.equal(await faculty.locator('[data-attendance-row]').count(),2,'faculty should see exactly the two assigned synthetic students');
  const attendanceForm=faculty.locator('form[data-attendance-register]');
  await attendanceForm.locator('[data-attendance-status]').nth(0).selectOption('present');
  await attendanceForm.locator('[data-attendance-status]').nth(1).selectOption('absent');
  await submit(faculty,attendanceForm);await feedback(faculty,'Attendance updated for the selected class session.');
  await student.locator('#studentAttendanceRows tr[data-record-id]').first().waitFor({state:'visible',timeout:15000});
  await studentTwo.locator('#studentAttendanceRows tr[data-record-id]').first().waitFor({state:'visible',timeout:15000});
  assert.match(await student.locator('#studentAttendanceRows tr[data-record-id]').first().innerText(),/Present/,'student one should receive only their present record');
  assert.match(await studentTwo.locator('#studentAttendanceRows tr[data-record-id]').first().innerText(),/Absent/,'student two should receive only their absent record');
  assert.match(await student.locator('[data-academic-status]').innerText(),/updated/i,'student one should receive a live update');
  assert.match(await studentTwo.locator('[data-academic-status]').innerText(),/updated/i,'student two should receive a live update');
  completed.push('Faculty batch attendance live-sync and two-student record isolation');
  const scheduleId=await faculty.locator('#scheduleId').inputValue(),marksRoute='/faculty/marks?scheduleId='+scheduleId;
  await go(faculty,marksRoute);
  let scoreForm=faculty.locator('form[action="/faculty/marks"][method="post"]').first();
  await fill(scoreForm,{term:'CIA-1',assessment:'Unit Test',score:'0',maximum:'20'});
  await submit(faculty,scoreForm);await feedback(faculty,'Assessment saved.');
  await go(student,'/student/marks');await go(studentTwo,'/student/marks');
  await student.locator('#studentScoreRows tr[data-record-id]').first().waitFor({state:'visible',timeout:15000});
  assert.match(await student.locator('#studentScoreRows tr[data-record-id]').first().innerText(),/0\\s*\\/\\s*20/,'zero is a valid saved score');
  assert.equal(await studentTwo.locator('#studentScoreRows tr[data-record-id]').count(),0,'student two must not receive student one assessment');
  await go(faculty,marksRoute);
  scoreForm=faculty.locator('form[action="/faculty/marks"][method="post"]').first();
  await fill(scoreForm,{term:'CIA-1',assessment:'Unit Test',score:'14.5',maximum:'20'});
  await submit(faculty,scoreForm);await feedback(faculty,'Assessment saved.');
  await student.waitForFunction(()=>document.querySelector('#studentScoreRows tr[data-record-id]')?.textContent.includes('14.5'),null,{timeout:15000});
  assert.match(await student.locator('#studentScoreRows tr[data-record-id]').first().innerText(),/14\\.5\\s*\\/\\s*20/,'a corrected score should replace the previous score');
  assert.equal(await studentTwo.locator('#studentScoreRows tr[data-record-id]').count(),0,'corrected score must remain private to student one');
  await go(faculty,marksRoute);
  scoreForm=faculty.locator('form[action="/faculty/marks"][method="post"]').first();
  const overMaximum=String(20.5);
  await fill(scoreForm,{term:'CIA-1',assessment:'Unit Test',score:overMaximum,maximum:'20'});
  await submit(faculty,scoreForm);await feedback(faculty,'Invalid assessment, scope, score or concurrent change.');
  assert.match(await faculty.locator('body').innerText(),/14\\.5\\s*\\/\\s*20/,'invalid score must not overwrite the last valid result');
  assert.match(await student.locator('#studentScoreRows tr[data-record-id]').first().innerText(),/14\\.5\\s*\\/\\s*20/,'student view must retain the last valid score');
  assert.equal(await studentTwo.locator('#studentScoreRows tr[data-record-id]').count(),0,'student two must never see student one score');
  completed.push('Zero score, correction, invalid-score rejection and cross-student privacy isolation');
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
  console.log('PASS: '+completed.join(' | '));
 }finally{await browser.close();fs.writeFileSync(evidence+'/result.json',JSON.stringify({scope:'Real HTTP application, isolated MySQL, synthetic users',completed},null,2));}
}
main().catch(error=>{console.error(error.message);process.exitCode=1;});
