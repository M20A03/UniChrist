# Original acceptance matrix — partial evidence, not final acceptance

Historical manual baseline: 50 pass, 16 fail, 18 pending. Isolated results below map only directly supported assertions to original cases, at 4b6a534eebbcb7e29d5085db87a22c0ae033d2e8; they are not a new production run. All production rows remain blocked/unverified. PASS means the described isolated behavior was exercised, not that the entire module or physical device was certified. Detailed evidence resides in the linked run and repository test source.

| ID | Module | Expected behavior | Historical | Isolated | Actual/evidence | Production |
|---|---|---|---|---|---|---|
| T01 | Homepage | Homepage loads works | PASS | PASS | [exported MVC campus experience sub-suite passed in Chromium, Firefox and WebKit at 390/700/1440 widths; overall run later stopped on an HTTP-test fixture value mismatch](https://github.com/M20A03/UniChrist/actions/runs/50187988747) | BLOCKED |
| T02 | Homepage | Smooth animations works | PASS | PASS | [exported MVC campus experience sub-suite passed in Chromium, Firefox and WebKit at 390/700/1440 widths; overall run later stopped on an HTTP-test fixture value mismatch](https://github.com/M20A03/UniChrist/actions/runs/50187988747) | BLOCKED |
| T03 | Homepage | Campus photos works | PASS | PASS | [exported MVC campus experience sub-suite passed in Chromium, Firefox and WebKit at 390/700/1440 widths; overall run later stopped on an HTTP-test fixture value mismatch](https://github.com/M20A03/UniChrist/actions/runs/50187988747) | BLOCKED |
| T04 | Homepage | Navigation works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T05 | Homepage | Dedicated pages works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T06 | Homepage | Images and sections works | PASS | PASS | [exported MVC campus experience sub-suite passed in Chromium, Firefox and WebKit at 390/700/1440 widths; overall run later stopped on an HTTP-test fixture value mismatch](https://github.com/M20A03/UniChrist/actions/runs/50187988747) | BLOCKED |
| T07 | Homepage | Return home works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T08 | Homepage | Professional appearance works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T09 | Authentication | Student login works | PASS | PASS | [Synthetic student sign-in](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T10 | Authentication | Faculty login works | PASS | PASS | [Synthetic faculty sign-in](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T11 | Authentication | HOD login works | FAIL | PASS | [Synthetic HOD sign-in](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T12 | Authentication | Admin login works | FAIL | PASS | [Synthetic administrator sign-in](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T13 | Authentication | Invalid credentials works | FAIL | NOT_EXECUTED | Not re-executed | BLOCKED |
| T14 | Authentication | Logout works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T15 | Authentication | Session refresh works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T16 | Authentication | Protect logged-out routes works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T17 | Authentication | Student role isolation works | FAIL | PASS | [Student denied tested privileged routes](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T18 | Student | Dashboard works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T19 | Student | Profile works | FAIL | PASS | [Phone update and reread](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T20 | Student | Attendance works | PASS | PASS | [isolated Kestrel/MySQL HTTP journey verified batch attendance, student-specific live attendance updates, valid zero score save and corrected 14.5 score appearing in the student row; the run later stopped on an over-escaped test regex, fixed for rerun](https://github.com/M20A03/UniChrist/actions/runs/50188538267) | BLOCKED |
| T21 | Student | Timetable works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T22 | Student | Leave submission works | PASS | PASS | [Synthetic leave submission](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T23 | Student | Leave status works | PENDING | PASS | [Approved status visible](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T24 | Student | Announcements works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T25 | Student | Notifications works | PENDING | PASS | [Leave notification visible](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T26 | Student | Refresh persistence works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T27 | Faculty | Dashboard works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T28 | Faculty | Student information works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T29 | Faculty | Attendance works | PASS | PASS | [isolated Kestrel/MySQL HTTP journey verified batch attendance, student-specific live attendance updates, valid zero score save and corrected 14.5 score appearing in the student row; the run later stopped on an over-escaped test regex, fixed for rerun](https://github.com/M20A03/UniChrist/actions/runs/50188538267) | BLOCKED |
| T30 | Faculty | Leave processing works | PASS | PASS | [Faculty review and status persisted](https://github.com/M20A03/UniChrist/actions/runs/49419745285) | BLOCKED |
| T31 | Faculty | Announcements works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T32 | Faculty | Academic information works | PASS | PARTIAL | [isolated HTTP journey saved zero and corrected 14.5 marks and the student row received the update; the run exposed a formatting mismatch (`14.50` live vs `14.5` server-rendered), fixed in `5b010d5`; rerun pending](https://github.com/M20A03/UniChrist/actions/runs/50189139304) | [isolated Kestrel/MySQL HTTP journey verified batch attendance, student-specific live attendance updates, valid zero score save and corrected 14.5 score appearing in the student row; the run later stopped on an over-escaped test regex, fixed for rerun](https://github.com/M20A03/UniChrist/actions/runs/50188538267) | BLOCKED |
| T33 | Faculty | Student portal updates works | PASS | PARTIAL | [isolated HTTP journey saved zero and corrected 14.5 marks and the student row received the update; the run exposed a formatting mismatch (`14.50` live vs `14.5` server-rendered), fixed in `5b010d5`; rerun pending](https://github.com/M20A03/UniChrist/actions/runs/50189139304) | [isolated Kestrel/MySQL HTTP journey verified batch attendance, student-specific live attendance updates, valid zero score save and corrected 14.5 score appearing in the student row; the run later stopped on an over-escaped test regex, fixed for rerun](https://github.com/M20A03/UniChrist/actions/runs/50188538267) | BLOCKED |
| T34 | HOD/Admin | HOD dashboard works | PENDING | PASS | [HOD dashboard HTTP 200 and scoped roster](https://github.com/M20A03/UniChrist/actions/runs/49419745285) | BLOCKED |
| T35 | HOD/Admin | Departments works | PENDING | NOT_EXECUTED | Not re-executed | BLOCKED |
| T36 | HOD/Admin | Leave workflow works | PENDING | PASS | [HOD approves student leave](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T37 | HOD/Admin | Student management works | PENDING | NOT_EXECUTED | Not re-executed | BLOCKED |
| T38 | HOD/Admin | Faculty management works | PENDING | NOT_EXECUTED | Not re-executed | BLOCKED |
| T39 | HOD/Admin | Permissions works | PENDING | NOT_EXECUTED | Not re-executed | BLOCKED |
| T40 | HOD/Admin | CRUD works | PENDING | NOT_EXECUTED | Not re-executed | BLOCKED |
| T41 | HOD/Admin | Persistence works | PENDING | NOT_EXECUTED | Not re-executed | BLOCKED |
| T42 | Cafeteria | Outlets works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T43 | Cafeteria | Dedicated menus works | FAIL | PASS | [Outlet menu opened](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T44 | Cafeteria | Food images/prices works | FAIL | NOT_EXECUTED | Not re-executed | BLOCKED |
| T45 | Cafeteria | Add to cart works | FAIL | PASS | [Cart add](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T46 | Cafeteria | Change quantity/remove works | PASS | PASS | [Remove and re-add with total](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T47 | Cafeteria | Place order works | PASS | PASS | [Order submitted](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T48 | Cafeteria | Pickup token works | FAIL | PASS | [Pickup token rendered](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T49 | Cafeteria | History works | FAIL | PASS | [Order history visible](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T50 | Cafeteria | Cancel works | FAIL | PASS | [Cancellation reflected](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T51 | Cafeteria | Stock validation works | FAIL | PASS | [Concurrent last-item stock check](https://github.com/M20A03/UniChrist/actions/runs/49419745285) | BLOCKED |
| T52 | Cafeteria | Status updates works | PENDING | NOT_EXECUTED | Not re-executed | BLOCKED |
| T53 | Printing | Page works | PASS | PASS | [Printing page HTTP 200](https://github.com/M20A03/UniChrist/actions/runs/49419745285) | BLOCKED |
| T54 | Printing | PDF upload works | PASS | PASS | [Synthetic PDF submitted and invalid file rejected](https://github.com/M20A03/UniChrist/actions/runs/49419745285) | BLOCKED |
| T55 | Printing | Preferences works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T56 | Printing | Pricing works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T57 | Printing | Submit works | PASS | PASS | [Print submission and workflow](https://github.com/M20A03/UniChrist/actions/runs/49419745285) | BLOCKED |
| T58 | Printing | History/status works | PASS | PASS | [Quote, accept, complete and document deletion checked](https://github.com/M20A03/UniChrist/actions/runs/49419745285) | BLOCKED |
| T59 | Parking | Availability works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T60 | Parking | Booking works | FAIL | PASS | [Reservation created](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T61 | Parking | Vehicle details works | FAIL | PASS | [Vehicle registration shown](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T62 | Parking | Conflict prevention works | FAIL | PASS | [Concurrent slot booking; ownership cancellation](https://github.com/M20A03/UniChrist/actions/runs/49419745285) | BLOCKED |
| T63 | Parking | History/cancellation works | FAIL | PASS | [Booking history and cancellation](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T64 | Clubs/events | Events page works | PASS | PASS | [exported MVC campus experience sub-suite passed in Chromium, Firefox and WebKit at 390/700/1440 widths; overall run later stopped on an HTTP-test fixture value mismatch](https://github.com/M20A03/UniChrist/actions/runs/50187988747) | BLOCKED |
| T65 | Clubs/events | Campus clubs works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T66 | Clubs/events | CUYBC details works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T67 | Clubs/events | Event detail works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T68 | Clubs/events | Registration works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T69 | Clubs/events | Past/upcoming works | PASS | PASS | [exported MVC campus experience sub-suite passed in Chromium, Firefox and WebKit at 390/700/1440 widths; overall run later stopped on an HTTP-test fixture value mismatch](https://github.com/M20A03/UniChrist/actions/runs/50187988747) | BLOCKED |
| T70 | Mobile | iPhone 15 works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T71 | Mobile | Navigation works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T72 | Mobile | No horizontal overflow works | PASS | PARTIAL | [Five student routes plus events/gallery at 390, 700 and 1440 widths; partial coverage only](https://github.com/M20A03/UniChrist/actions/runs/50187988747) | BLOCKED |
| T73 | Mobile | Text/images fit works | PASS | PARTIAL | [Seven gallery layers loaded and campus experience layouts checked at 390, 700 and 1440 widths; remaining mobile routes not covered](https://github.com/M20A03/UniChrist/actions/runs/50187988747) | BLOCKED |
| T74 | Mobile | Touch targets works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T75 | Mobile | Dashboard works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T76 | Mobile | Forms works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T77 | Mobile | Animation performance works | PASS | NOT_EXECUTED | Not re-executed | BLOCKED |
| T78 | Integration | Refresh persistence works | PENDING | PARTIAL | [Profile refreshed; partial coverage only](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T79 | Integration | Relogin persistence works | PENDING | NOT_EXECUTED | Not re-executed | BLOCKED |
| T80 | Integration | Cross-portal updates works | PENDING | PARTIAL | [HOD to student leave update; partial coverage only](https://github.com/M20A03/UniChrist/actions/runs/49419745286) | BLOCKED |
| T81 | Integration | No unexpected errors works | PENDING | PARTIAL | [No uncaught page errors on homepage, events and gallery across Chromium, Firefox and WebKit; other routes remain untested](https://github.com/M20A03/UniChrist/actions/runs/50187988747) | BLOCKED |
| T82 | Integration | Loading states works | PENDING | NOT_EXECUTED | Not re-executed | BLOCKED |
| T83 | Integration | Network failure handling works | PENDING | PARTIAL | [Phase 3 feed 503 retry and 401 session-expiry behavior tested in Chromium, Firefox and WebKit](https://github.com/M20A03/UniChrist/actions/runs/50186167701); broader app network paths remain untested | BLOCKED |
| T84 | Integration | No duplicate submissions works | PENDING | PARTIAL | [Duplicate checkout, leave and print guards; partial coverage only](https://github.com/M20A03/UniChrist/actions/runs/49419745285) | BLOCKED |
