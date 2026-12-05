/**
 * UniChrist Complete Frontend User Journeys & Interactive Workflows
 * Replaces all toast-only buttons and undefined handlers with genuine
 * detail views, validated forms, review steps, and demo confirmations.
 */
(function (global) {
    'use strict';

    function ensureModalRoot() {
        let root = document.getElementById('uni-journey-modal');
        if (root) return root;

        root = document.createElement('div');
        root.id = 'uni-journey-modal';
        root.className = 'uni-journey-backdrop';
        root.setAttribute('role', 'dialog');
        root.setAttribute('aria-modal', 'true');
        root.style.cssText = 'display:none; position:fixed; inset:0; z-index:3000; background:rgba(11,35,67,0.58); align-items:center; justify-content:center; padding:16px;';
        root.innerHTML = `
            <div class="uni-journey-panel" style="background:#FFFFFF; width:min(720px, 100%); max-height:90vh; overflow-y:auto; border-radius:6px; border:1px solid #E2E8F0; box-shadow:0 20px 48px rgba(11,35,67,0.22);">
                <div style="display:flex; justify-content:space-between; align-items:center; padding:16px 22px; border-bottom:1px solid #E2E8F0; background:#F6F5F1;">
                    <div>
                        <div id="uj-breadcrumb" style="font-size:11.5px; color:#64748B; font-weight:600; margin-bottom:2px;"></div>
                        <h2 id="uj-title" style="font-family:'Source Serif 4', Georgia, serif; font-size:22px; color:#0B2343; margin:0;"></h2>
                    </div>
                    <button type="button" onclick="UniChristJourneys.close()" aria-label="Close dialog" style="background:#FFFFFF; border:1px solid #CBD5E1; width:34px; height:34px; border-radius:4px; font-size:18px; color:#0B2343; cursor:pointer;">&times;</button>
                </div>
                <div id="uj-body" style="padding:22px;"></div>
            </div>
        `;
        root.addEventListener('click', function (e) {
            if (e.target === root) UniChristJourneys.close();
        });
        document.body.appendChild(root);
        return root;
    }

    function openModal(breadcrumb, title, bodyHtml) {
        const root = ensureModalRoot();
        document.getElementById('uj-breadcrumb').textContent = breadcrumb;
        document.getElementById('uj-title').textContent = title;
        document.getElementById('uj-body').innerHTML = bodyHtml;
        root.style.display = 'flex';
    }

    function closeModal() {
        const root = document.getElementById('uni-journey-modal');
        if (root) root.style.display = 'none';
    }

    function downloadTextOrSampleFile(filename, content) {
        const blob = new Blob([content], { type: 'text/plain;charset=utf-8' });
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = filename;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
    }

    const PROGRAMMES = {
        bca: {
            title: 'Bachelor of Computer Applications (BCA)',
            school: 'School of Sciences • Dept. of Computer Science',
            level: 'Undergraduate (3 Years / 4 Years Honours)',
            eligibility: 'Pass in 10+2 / PUC from any recognized board with minimum 50% aggregate.',
            overview: 'Provides a strong theoretical and practical foundation in Data Structures, Database Management Systems, Operating Systems, Web Engineering, and Applied AI at the Bangalore Yeshwanthpur Campus.',
            curriculum: ['Relational Database Systems (MySQL & Normalization)', 'Data Structures & Algorithms in C/Java', 'ASP.NET Core & Full-Stack Web Development', 'Computer Networks & Cloud Foundations'],
            careers: ['Software Engineer', 'Database Administrator', 'Cloud & DevOps Analyst', 'Systems Architect']
        },
        bsc_ds: {
            title: 'B.Sc in Data Science & Statistics',
            school: 'School of Sciences • Dept. of Data Science',
            level: 'Undergraduate (3 Years / 4 Years Honours)',
            eligibility: 'Pass in 10+2 with Mathematics / Statistics / Computer Science.',
            overview: 'Integrates statistical inference, machine learning, Python/R computing, and large-scale data engineering.',
            curriculum: ['Probability & Statistical Inference', 'Machine Learning & Predictive Modelling', 'Big Data Pipelines & SQL', 'Data Visualization'],
            careers: ['Data Scientist', 'Business Intelligence Analyst', 'Quantitative Researcher']
        },
        bba: {
            title: 'Bachelor of Business Administration (BBA / FinTech)',
            school: 'School of Business & Management',
            level: 'Undergraduate (3 Years / 4 Years Honours)',
            eligibility: 'Pass in 10+2 / PUC in any stream with Selection Process (ET/PI).',
            overview: 'Develops managerial leadership, corporate finance acumen, and financial technology fluency through case studies and industry projects.',
            curriculum: ['Financial Accounting & Corporate Finance', 'Quantitative Techniques for Management', 'Digital Banking & FinTech Systems', 'Strategic Management'],
            careers: ['Management Trainee', 'FinTech Product Analyst', 'Corporate Strategy Associate']
        },
        bcom: {
            title: 'B.Com (Applied Finance & Accountancy)',
            school: 'School of Commerce, Finance & Accountancy',
            level: 'Undergraduate (3 Years / 4 Years Honours)',
            eligibility: 'Pass in 10+2 / PUC from a recognized board.',
            overview: 'Aligns university degree rigor with international professional pathways in accounting, taxation, and corporate governance.',
            curriculum: ['Financial Reporting & Auditing', 'Corporate & Indirect Taxation', 'Cost & Management Accounting', 'Financial Markets'],
            careers: ['Chartered / Certified Accountant Track', 'Audit & Assurance Analyst', 'Investment Operations']
        },
        mca: {
            title: 'Master of Computer Applications (MCA)',
            school: 'School of Sciences • Dept. of Computer Science',
            level: 'Postgraduate (2 Years)',
            eligibility: 'Recognized Bachelor degree with minimum 50% aggregate and Mathematics/CS background.',
            overview: 'Advanced postgraduate programme focused on enterprise software architecture, distributed systems, cybersecurity, and research.',
            curriculum: ['Enterprise Application Architecture', 'Advanced DBMS & Distributed Storage', 'Applied Deep Learning', 'Industry Capstone Internship'],
            careers: ['Senior Software Developer', 'Solutions Architect', 'Security Engineer']
        }
    };

    const ARTICLES = {
        convocation: {
            title: 'Annual Academic Convocation & Honours Ceremony at BYC',
            office: 'Office of the Registrar • 28 Nov 2026',
            body: 'The Bangalore Yeshwanthpur Campus hosted the annual academic honours convocation celebrating graduating cohorts across Sciences, Business, Commerce, and Humanities. Faculty mentors and academic leaders emphasized ethical scholarship and community service.',
            related: ['Admissions 2026–27 Open Across All Schools', 'Extended Central Library Hours During Exam Period']
        },
        research_grant: {
            title: 'Interdisciplinary Seed Research Grants Awarded for 2026–27',
            office: 'Centre for Research • 24 Nov 2026',
            body: 'Four faculty-led research teams at BYC received institutional seed grants supporting healthcare sensor telemetry, sustainable campus logistics, and regional language NLP.',
            related: ['National Symposium on Applied Computing', 'Call for Student Research Abstracts']
        }
    };

    const UniChristJourneys = {
        close: closeModal,

        openProgrammeDetail(key) {
            const p = PROGRAMMES[key] || PROGRAMMES.bca;
            openModal('Academics / School Directory / Programme Detail', p.title, `
                <div style="display:flex; flex-direction:column; gap:16px;">
                    <div style="font-size:13px; font-weight:600; color:#164B82;">${p.school} • ${p.level}</div>
                    <p style="font-size:14.5px; color:#182230; line-height:1.65; margin:0;">${p.overview}</p>
                    <div style="background:#F6F5F1; padding:14px; border-radius:4px; border-left:3px solid #C5A059;">
                        <strong style="font-size:13px; color:#0B2343;">Eligibility Criteria</strong>
                        <p style="font-size:13.5px; color:#475569; margin:4px 0 0;">${p.eligibility}</p>
                    </div>
                    <div>
                        <strong style="font-size:13px; color:#0B2343;">Core Curriculum Highlights</strong>
                        <ul style="margin:8px 0 0 18px; font-size:13.5px; color:#475569; line-height:1.7;">
                            ${p.curriculum.map(c => `<li>${c}</li>`).join('')}
                        </ul>
                    </div>
                    <div>
                        <strong style="font-size:13px; color:#0B2343;">Career Pathways</strong>
                        <div style="display:flex; flex-wrap:wrap; gap:8px; margin-top:8px;">
                            ${p.careers.map(c => `<span style="background:#EFF6FF; color:#164B82; font-size:12px; font-weight:600; padding:4px 10px; border-radius:4px;">${c}</span>`).join('')}
                        </div>
                    </div>
                    <div style="display:flex; justify-content:flex-end; gap:10px; padding-top:12px; border-top:1px solid #E2E8F0;">
                        <button class="btn-inst-secondary" onclick="UniChristJourneys.close()">Back to Academics</button>
                        <button class="btn-inst-primary" onclick="UniChristJourneys.close(); navigateTo('page-admissions');">Proceed to Admissions</button>
                    </div>
                </div>
            `);
        },

        openNewsArticle(key) {
            const art = ARTICLES[key] || ARTICLES.convocation;
            openModal('University News / Press Release', art.title, `
                <div style="display:flex; flex-direction:column; gap:14px;">
                    <div style="font-size:12.5px; color:#64748B; font-weight:600;">${art.office}</div>
                    <p style="font-size:15px; color:#182230; line-height:1.7; margin:0;">${art.body}</p>
                    <div style="background:#F6F5F1; padding:14px; border-radius:4px;">
                        <strong style="font-size:13px; color:#0B2343;">Related Notices</strong>
                        <ul style="margin:6px 0 0 18px; font-size:13px; color:#475569;">
                            ${art.related.map(r => `<li>${r}</li>`).join('')}
                        </ul>
                    </div>
                    <div style="display:flex; justify-content:flex-end; padding-top:10px;">
                        <button class="btn-inst-primary" onclick="UniChristJourneys.close()">Close Article</button>
                    </div>
                </div>
            `);
        },

        openAssignmentUpload(title, course) {
            openModal('Student ERP / Assignments / Submit Work', `Submit Assignment: ${title}`, `
                <form onsubmit="UniChristJourneys._submitAssignment(event, '${title.replace(/'/g, "\\'")}', '${course.replace(/'/g, "\\'")}')">
                    <p style="font-size:13.5px; color:#475569; margin-top:0;">Course: <strong>${course}</strong> • Accepted format: PDF (Demo Upload Preview)</p>
                    <div style="margin-bottom:14px;">
                        <label style="display:block; font-size:13px; font-weight:600; margin-bottom:6px;">Select Submission File</label>
                        <input id="uj-assign-file" type="file" accept=".pdf,.doc,.docx" required style="width:100%; padding:8px; border:1px solid #CBD5E1; border-radius:4px;" />
                    </div>
                    <div style="margin-bottom:16px;">
                        <label style="display:block; font-size:13px; font-weight:600; margin-bottom:6px;">Submission Remarks</label>
                        <textarea id="uj-assign-notes" rows="3" placeholder="Optional note for faculty evaluator..." style="width:100%; padding:8px; border:1px solid #CBD5E1; border-radius:4px;"></textarea>
                    </div>
                    <div style="display:flex; justify-content:flex-end; gap:10px;">
                        <button type="button" class="btn-inst-secondary" onclick="UniChristJourneys.close()">Cancel</button>
                        <button type="submit" class="btn-inst-primary">Review &amp; Submit (Demo)</button>
                    </div>
                </form>
            `);
        },

        _submitAssignment(e, title, course) {
            e.preventDefault();
            const fileInput = document.getElementById('uj-assign-file');
            const filename = fileInput && fileInput.files[0] ? fileInput.files[0].name : 'assignment_submission.pdf';
            const sub = UniChristDemoService.createSubmission({
                prefix: 'ASG',
                type: 'Assignment',
                title: `${title} (${course})`,
                file: filename,
                status: 'SUBMITTED (DEMO)'
            });
            document.getElementById('uj-body').innerHTML = `
                <div style="padding:16px; background:#F0FDF4; border:1px solid #BBF7D0; border-radius:4px; color:#166534; margin-bottom:16px;">
                    <strong>Demo Submission Recorded</strong> — Reference: <code>${sub.id}</code><br/>
                    File: ${filename} (${sub.createdAt})
                </div>
                <p style="font-size:13px; color:#475569;">This demonstration submission is stored in browser-local demo state.</p>
                <button class="btn-inst-primary" onclick="UniChristJourneys.close()">Done</button>
            `;
        },

        openResourcePreview(title, size) {
            openModal('Student ERP / Notes & PYQs / Preview', title, `
                <div style="display:flex; flex-direction:column; gap:14px;">
                    <div style="background:#F6F5F1; padding:14px; border-radius:4px; font-size:13.5px; color:#182230;">
                        <strong>Resource:</strong> ${title}<br/>
                        <strong>Package Size:</strong> ${size}<br/>
                        <strong>Status:</strong> Verified Academic Demonstration Study Pack
                    </div>
                    <p style="font-size:13.5px; color:#475569; margin:0;">
                        Includes unit-wise lecture summaries, relational schema diagrams, SQL practice queries, and model question papers.
                    </p>
                    <div style="display:flex; justify-content:flex-end; gap:10px;">
                        <button class="btn-inst-secondary" onclick="UniChristJourneys.close()">Close</button>
                        <button class="btn-inst-primary" onclick="UniChristJourneys._downloadStudyPack('${title.replace(/'/g, "\\'")}')">Download Sample Pack</button>
                    </div>
                </div>
            `);
        },

        _downloadStudyPack(title) {
            const safeName = title.toLowerCase().replace(/[^a-z0-9]+/g, '_') + '_sample.txt';
            downloadTextOrSampleFile(safeName, `CHRIST (Deemed to be University) - Bangalore Yeshwanthpur Campus\nSAMPLE STUDY RESOURCE (DEMONSTRATION)\nTitle: ${title}\nGenerated: ${new Date().toISOString()}\n`);
            if (typeof showToast === 'function') showToast(`Downloaded ${safeName}`);
        },

        openBookingFlow(kind, facilityName, meta) {
            openModal(`Student ERP / ${kind === 'hall' ? 'Hall Booking' : kind === 'sports' ? 'Sports Facilities' : 'Classroom'} / Reserve`, facilityName, `
                <form onsubmit="UniChristJourneys._submitBooking(event, '${kind}', '${facilityName.replace(/'/g, "\\'")}')">
                    <p style="font-size:13.5px; color:#475569; margin-top:0;">${meta}</p>
                    <div style="display:grid; grid-template-columns:1fr 1fr; gap:12px; margin-bottom:14px;">
                        <div>
                            <label style="display:block; font-size:13px; font-weight:600; margin-bottom:6px;">Date</label>
                            <input id="uj-bk-date" type="date" required value="2026-12-05" style="width:100%; padding:8px; border:1px solid #CBD5E1; border-radius:4px;" />
                        </div>
                        <div>
                            <label style="display:block; font-size:13px; font-weight:600; margin-bottom:6px;">Time Slot</label>
                            <select id="uj-bk-slot" style="width:100%; padding:8px; border:1px solid #CBD5E1; border-radius:4px;">
                                <option>09:00 AM – 11:00 AM</option>
                                <option>11:30 AM – 01:30 PM</option>
                                <option>02:00 PM – 04:00 PM</option>
                                <option>05:00 PM – 06:30 PM</option>
                            </select>
                        </div>
                    </div>
                    <div style="margin-bottom:16px;">
                        <label style="display:block; font-size:13px; font-weight:600; margin-bottom:6px;">Purpose / Club or Class</label>
                        <input id="uj-bk-purpose" type="text" required placeholder="e.g., 4BCA DBMS Project Review" style="width:100%; padding:8px; border:1px solid #CBD5E1; border-radius:4px;" />
                    </div>
                    <div style="display:flex; justify-content:flex-end; gap:10px;">
                        <button type="button" class="btn-inst-secondary" onclick="UniChristJourneys.close()">Cancel</button>
                        <button type="submit" class="btn-inst-primary">Confirm Demo Reservation</button>
                    </div>
                </form>
            `);
        },

        _submitBooking(e, kind, facilityName) {
            e.preventDefault();
            const bk = UniChristDemoService.createBooking({
                kind,
                facility: facilityName,
                date: document.getElementById('uj-bk-date').value,
                slot: document.getElementById('uj-bk-slot').value,
                purpose: document.getElementById('uj-bk-purpose').value
            });
            document.getElementById('uj-body').innerHTML = `
                <div style="padding:16px; background:#F0FDF4; border:1px solid #BBF7D0; border-radius:4px; color:#166534; margin-bottom:16px;">
                    <strong>Demo Reservation Confirmed</strong><br/>
                    Reference: <code>${bk.id}</code> • ${bk.facility}<br/>
                    Schedule: ${bk.date} (${bk.slot})
                </div>
                <button class="btn-inst-primary" onclick="UniChristJourneys.close()">Done</button>
            `;
        },

        openCafeteriaMenu(hallName) {
            const menus = {
                'Main Food Court': [
                    { id: 'caf-1', name: 'South Indian Masala Dosa & Filter Coffee', price: 75 },
                    { id: 'caf-2', name: 'Paneer Tikka Rice Bowl', price: 120 },
                    { id: 'caf-3', name: 'Fresh Lime Soda', price: 35 }
                ],
                'Campus Café': [
                    { id: 'caf-4', name: 'Veg Club Sandwich & Cold Coffee', price: 110 },
                    { id: 'caf-5', name: 'Pasta Arrabbiata', price: 130 },
                    { id: 'caf-6', name: 'Masala Chai', price: 25 }
                ]
            };
            const items = menus[hallName] || menus['Main Food Court'];
            const renderCart = () => {
                const state = UniChristDemoService.getState();
                const total = state.cart.reduce((s, i) => s + i.price * i.qty, 0);
                return `
                    <div style="display:flex; flex-direction:column; gap:12px;">
                        ${items.map(it => `
                            <div style="display:flex; justify-content:space-between; align-items:center; padding:10px 12px; border:1px solid #E2E8F0; border-radius:4px;">
                                <div>
                                    <div style="font-weight:600; font-size:14px; color:#0B2343;">${it.name}</div>
                                    <div style="font-size:12.5px; color:#475569;">₹${it.price}</div>
                                </div>
                                <button class="btn-inst-secondary" style="height:34px; padding:0 12px; font-size:12.5px;" onclick="UniChristDemoService.addToCart({id:'${it.id}', name:'${it.name.replace(/'/g, "\\'")}', price:${it.price}, source:'${hallName}'}); UniChristJourneys.openCafeteriaMenu('${hallName}');">Add to Cart</button>
                            </div>
                        `).join('')}
                        <div style="margin-top:8px; padding:14px; background:#F6F5F1; border-radius:4px;">
                            <strong style="font-size:13.5px; color:#0B2343;">Demo Order Cart (${state.cart.length} item types • Total ₹${total})</strong>
                            ${state.cart.length === 0 ? '<div style="font-size:13px; color:#64748B; margin-top:4px;">Your cart is empty. Add items above to place a demonstration pre-order.</div>' : `
                                <ul style="margin:8px 0; padding-left:18px; font-size:13px;">
                                    ${state.cart.map((c, idx) => `<li>${c.name} × ${c.qty} — ₹${c.price * c.qty} <a href="#" onclick="UniChristDemoService.removeFromCart(${idx}); UniChristJourneys.openCafeteriaMenu('${hallName}'); return false;" style="color:#991B1B; margin-left:6px;">Remove</a></li>`).join('')}
                                </ul>
                                <button class="btn-inst-primary" style="width:100%; margin-top:8px;" onclick="UniChristJourneys._checkoutDemo('${hallName}')">Place Demo Pre-Order (₹${total})</button>
                            `}
                        </div>
                    </div>
                `;
            };
            openModal(`Student ERP / Cafeterias / ${hallName}`, `${hallName} — Menu & Pre-Order`, renderCart());
        },

        openStoreProduct(name, price, hasSizes) {
            openModal('Student ERP / University Store / Product Detail', name, `
                <form onsubmit="UniChristJourneys._addStoreAndCheckout(event, '${name.replace(/'/g, "\\'")}', ${price})">
                    <p style="font-size:14px; color:#475569; margin-top:0;">Official CHRIST University Merchandise • Unit Price: <strong>₹${price}</strong></p>
                    <div style="display:grid; grid-template-columns:1fr 1fr; gap:12px; margin-bottom:16px;">
                        <div>
                            <label style="display:block; font-size:13px; font-weight:600; margin-bottom:6px;">${hasSizes ? 'Select Size' : 'Edition'}</label>
                            <select id="uj-store-opt" style="width:100%; padding:8px; border:1px solid #CBD5E1; border-radius:4px;">
                                ${hasSizes ? '<option>S</option><option selected>M</option><option>L</option><option>XL</option>' : '<option>Standard 500ml</option>'}
                            </select>
                        </div>
                        <div>
                            <label style="display:block; font-size:13px; font-weight:600; margin-bottom:6px;">Quantity</label>
                            <input id="uj-store-qty" type="number" min="1" max="5" value="1" style="width:100%; padding:8px; border:1px solid #CBD5E1; border-radius:4px;" />
                        </div>
                    </div>
                    <div style="display:flex; justify-content:flex-end; gap:10px;">
                        <button type="button" class="btn-inst-secondary" onclick="UniChristJourneys.close()">Cancel</button>
                        <button type="submit" class="btn-inst-primary">Confirm Demo Store Order</button>
                    </div>
                </form>
            `);
        },

        _addStoreAndCheckout(e, name, price) {
            e.preventDefault();
            const opt = document.getElementById('uj-store-opt').value;
            const qty = parseInt(document.getElementById('uj-store-qty').value, 10) || 1;
            UniChristDemoService.addToCart({ id: 'str-' + name, name, price, option: opt, qty, source: 'Christ Store' });
            this._checkoutDemo('Christ University Store');
        },

        _checkoutDemo(source) {
            const ord = UniChristDemoService.checkoutCart(source);
            if (!ord) return;
            document.getElementById('uj-body').innerHTML = `
                <div style="padding:16px; background:#F0FDF4; border:1px solid #BBF7D0; border-radius:4px; color:#166534; margin-bottom:16px;">
                    <strong>Demo Order Confirmed</strong> — Reference: <code>${ord.id}</code><br/>
                    Total: ₹${ord.total} • Status: ${ord.status}
                </div>
                <p style="font-size:13px; color:#475569;">No real payment was processed. This is an academic demonstration order.</p>
                <button class="btn-inst-primary" onclick="UniChristJourneys.close()">Done</button>
            `;
        },

        openAccommodationDetail(name, rent, meta) {
            const state = UniChristDemoService.getState();
            const isSaved = state.savedAccommodations.includes(name);
            openModal('Student ERP / Accommodation / Property Detail', name, `
                <div style="display:flex; flex-direction:column; gap:14px;">
                    <div style="font-size:14px; color:#164B82; font-weight:600;">${rent} • ${meta}</div>
                    <p style="font-size:14px; color:#475569; margin:0;">Note: Off-campus listings are provided for student convenience only and are not officially endorsed by the University unless explicitly stated.</p>
                    <form onsubmit="UniChristJourneys._submitEnquiry(event, '${name.replace(/'/g, "\\'")}')">
                        <label style="display:block; font-size:13px; font-weight:600; margin-bottom:6px;">Request Callback / Availability Check (Demo)</label>
                        <input id="uj-enq-phone" type="text" required placeholder="Your contact email or demo note" style="width:100%; padding:8px; border:1px solid #CBD5E1; border-radius:4px; margin-bottom:12px;" />
                        <div style="display:flex; justify-content:space-between; gap:10px; flex-wrap:wrap;">
                            <button type="button" class="btn-inst-secondary" onclick="UniChristDemoService.toggleSavedAccommodation('${name.replace(/'/g, "\\'")}'); UniChristJourneys.openAccommodationDetail('${name.replace(/'/g, "\\'")}', '${rent}', '${meta.replace(/'/g, "\\'")}')">
                                ${isSaved ? 'Saved in Bookmarks' : 'Bookmark Listing'}
                            </button>
                            <button type="submit" class="btn-inst-primary">Submit Demo Enquiry</button>
                        </div>
                    </form>
                </div>
            `);
        },

        _submitEnquiry(e, name) {
            e.preventDefault();
            const sub = UniChristDemoService.createSubmission({ prefix: 'ENQ', type: 'Accommodation Enquiry', title: name, status: 'ENQUIRY LOGGED (DEMO)' });
            document.getElementById('uj-body').innerHTML = `
                <div style="padding:16px; background:#F0FDF4; border:1px solid #BBF7D0; border-radius:4px; color:#166534; margin-bottom:16px;">
                    <strong>Demo Enquiry Logged</strong> — Reference: <code>${sub.id}</code> for ${name}.
                </div>
                <button class="btn-inst-primary" onclick="UniChristJourneys.close()">Done</button>
            `;
        },

        openClaimOrApplication(kind, title, desc) {
            openModal(`Student ERP / ${kind}`, title, `
                <form onsubmit="UniChristJourneys._submitGenericApp(event, '${kind.replace(/'/g, "\\'")}', '${title.replace(/'/g, "\\'")}')">
                    <p style="font-size:14px; color:#475569; margin-top:0;">${desc}</p>
                    <div style="margin-bottom:14px;">
                        <label style="display:block; font-size:13px; font-weight:600; margin-bottom:6px;">Applicant / Student Name</label>
                        <input type="text" value="Aarav Menon (2540001 - Demo)" required style="width:100%; padding:8px; border:1px solid #CBD5E1; border-radius:4px;" />
                    </div>
                    <div style="margin-bottom:16px;">
                        <label style="display:block; font-size:13px; font-weight:600; margin-bottom:6px;">Details / Verification Note</label>
                        <textarea id="uj-app-note" rows="3" required placeholder="Provide supporting details..." style="width:100%; padding:8px; border:1px solid #CBD5E1; border-radius:4px;"></textarea>
                    </div>
                    <div style="display:flex; justify-content:flex-end; gap:10px;">
                        <button type="button" class="btn-inst-secondary" onclick="UniChristJourneys.close()">Cancel</button>
                        <button type="submit" class="btn-inst-primary">Submit Application (Demo)</button>
                    </div>
                </form>
            `);
        },

        _submitGenericApp(e, kind, title) {
            e.preventDefault();
            const sub = UniChristDemoService.createSubmission({ prefix: 'APP', type: kind, title, status: 'SUBMITTED (DEMO)' });
            document.getElementById('uj-body').innerHTML = `
                <div style="padding:16px; background:#F0FDF4; border:1px solid #BBF7D0; border-radius:4px; color:#166534; margin-bottom:16px;">
                    <strong>Demo Submission Confirmed</strong><br/>
                    Reference: <code>${sub.id}</code> • ${title}
                </div>
                <button class="btn-inst-primary" onclick="UniChristJourneys.close()">Done</button>
            `;
        },

        openSampleHallTicket() {
            openModal('Student ERP / Examinations / Sample Hall Ticket', 'End Semester Hall Ticket (SAMPLE — NOT VALID)', `
                <div style="border:2px dashed #9A7B38; padding:20px; border-radius:6px; background:#FFFBEB; margin-bottom:16px;">
                    <div style="text-align:center; font-weight:700; color:#991B1B; letter-spacing:1px; margin-bottom:10px;">SAMPLE — NOT VALID FOR EXAM ENTRY</div>
                    <div style="font-size:14px; color:#0B2343; line-height:1.7;">
                        <strong>Name:</strong> Aarav Menon (Demo Profile)<br/>
                        <strong>Register No:</strong> 2540001 • 4BCA B<br/>
                        <strong>Campus:</strong> Bangalore Yeshwanthpur Campus (BYC)<br/>
                        <strong>Subjects:</strong> Database Management Systems, Operating Systems, Web Engineering
                    </div>
                </div>
                <div style="display:flex; justify-content:flex-end; gap:10px;">
                    <button class="btn-inst-secondary" onclick="UniChristJourneys.close()">Close</button>
                    <button class="btn-inst-primary" onclick="UniChristJourneys._downloadStudyPack('Sample_Hall_Ticket_2540001')">Download Sample Copy</button>
                </div>
            `);
        }
    };

    // Required Global Functions (fixing all undefined inline handlers)
    global.exportAttendanceReport = function () {
        const total = document.getElementById('att-total')?.value || '120';
        const attended = document.getElementById('att-attended')?.value || '105';
        const pct = total > 0 ? ((attended / total) * 100).toFixed(2) : '0.00';
        const report = [
            'CHRIST (DEEMED TO BE UNIVERSITY) — BANGALORE YESHWANTHPUR CAMPUS',
            'SAMPLE ATTENDANCE COMPLIANCE REPORT (NOT VALID FOR OFFICIAL USE)',
            '----------------------------------------------------------------',
            'Student: Aarav Menon (Demo Profile • Reg: 2540001)',
            `Total Classes Conducted: ${total}`,
            `Total Classes Attended: ${attended}`,
            `Computed Percentage: ${pct}% (Minimum Required: 85.00%)`,
            `Generated: ${new Date().toLocaleString()}`
        ].join('\n');
        downloadTextOrSampleFile('Sample_Attendance_Report_2540001.txt', report);
        openModal('Student ERP / Attendance / Report Preview', 'Attendance Report Exported (Sample)', `
            <pre style="background:#F6F5F1; padding:14px; border-radius:4px; font-size:12.5px; overflow-x:auto;">${report}</pre>
            <button class="btn-inst-primary" onclick="UniChristJourneys.close()">Done</button>
        `);
    };

    global.submitBlueForm = function () {
        const from = document.getElementById('bf-from')?.value || '';
        const to = document.getElementById('bf-to')?.value || '';
        const clinic = document.getElementById('bf-clinic')?.value || '';
        const reason = document.getElementById('bf-reason')?.value || '';
        if (!from || !to || !reason.trim()) {
            openModal('Student ERP / Blue Form / Validation', 'Missing Required Fields', `
                <p style="color:#991B1B; font-size:14px;">Please select From/To dates and enter the medical reason before submitting.</p>
                <button class="btn-inst-primary" onclick="UniChristJourneys.close()">Back to Form</button>
            `);
            return;
        }
        const sub = UniChristDemoService.createSubmission({
            prefix: 'BF',
            type: 'Blue Form (Medical)',
            title: `${reason.trim()} (${clinic || 'Medical Certificate'})`,
            dates: `${from} to ${to}`,
            student: 'Aarav Menon (2540001 - Demo)',
            status: 'PENDING_HOD'
        });
        openModal('Student ERP / Blue Form / Confirmation', 'Blue Form Submitted (Demo)', `
            <div style="padding:16px; background:#F0FDF4; border:1px solid #BBF7D0; border-radius:4px; color:#166534; margin-bottom:14px;">
                <strong>Medical Leave Request Logged</strong><br/>
                Reference: <code>${sub.id}</code> • Dates: ${sub.dates}<br/>
                Status: Pending HOD Review
            </div>
            <button class="btn-inst-primary" onclick="UniChristJourneys.close()">Done</button>
        `);
    };

    global.submitGrievanceTicket = function () {
        const cat = document.getElementById('grv-cat')?.value || 'Academic';
        const subj = document.getElementById('grv-subj')?.value || '';
        const desc = document.getElementById('grv-desc')?.value || '';
        if (!subj.trim() || !desc.trim()) {
            openModal('Student ERP / Grievance / Validation', 'Incomplete Grievance Form', `
                <p style="color:#991B1B; font-size:14px;">Please provide both a subject and detailed description before submitting.</p>
                <button class="btn-inst-primary" onclick="UniChristJourneys.close()">Back to Form</button>
            `);
            return;
        }
        const ticket = UniChristDemoService.createGrievance({ category: cat, subject: subj.trim(), description: desc.trim() });
        openModal('Student ERP / Grievance / Confirmation', 'Grievance Ticket Created (Demo)', `
            <div style="padding:16px; background:#F0FDF4; border:1px solid #BBF7D0; border-radius:4px; color:#166534; margin-bottom:14px;">
                <strong>Ticket Reference:</strong> <code>${ticket.id}</code><br/>
                <strong>Category:</strong> ${ticket.category}<br/>
                <strong>Status:</strong> ${ticket.status}
            </div>
            <button class="btn-inst-primary" onclick="UniChristJourneys.close()">Done</button>
        `);
    };

    global.filterDirectory = function () {
        const input = document.getElementById('dir-filter-input');
        const q = (input ? input.value : '').trim().toLowerCase();
        const lists = document.querySelectorAll('.sidebar-card .directory-list');
        lists.forEach(list => {
            let anyMatch = false;
            list.querySelectorAll('.dir-item').forEach(item => {
                const match = !q || item.textContent.toLowerCase().includes(q);
                item.style.display = match ? '' : 'none';
                if (match) anyMatch = true;
            });
            if (q && anyMatch) list.classList.remove('collapsed');
        });
    };

    global.markAllNotificationsRead = function () {
        UniChristDemoService.markAllNotificationsRead();
        document.querySelectorAll('#page-notifications .status-chip').forEach(chip => {
            if (chip.textContent.toLowerCase().includes('unread') || chip.textContent.toLowerCase().includes('new')) {
                chip.textContent = 'Read';
                chip.className = 'status-chip chip-blue';
            }
        });
        if (typeof showToast === 'function') showToast('All notifications marked as read');
    };

    global.renderDemoAdminQueue = function () {
        const container = document.getElementById('demo-hod-approval-queue');
        if (!container || typeof UniChristDemoService === 'undefined') return;
        const subs = UniChristDemoService.getState().submissions;
        if (!subs.length) {
            container.innerHTML = '<div>No pending student requests in demonstration queue.</div>';
            return;
        }
        container.innerHTML = subs.map(s => `
            <div style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:10px; padding:10px 12px; border:1px solid #E2E8F0; border-radius:4px; margin-bottom:8px; background:#FFFFFF;">
                <div>
                    <strong>${s.id}</strong> • ${s.type}: ${s.title}<br/>
                    <span style="font-size:12px; color:#64748B;">${s.student || 'Aarav Menon (2540001 - Demo)'} • Status: <strong>${s.status}</strong></span>
                </div>
                <div style="display:flex; gap:8px;">
                    <button class="btn-christ" style="padding:5px 12px; font-size:12px;" onclick="UniChristDemoService.updateSubmissionStatus('${s.id}', 'APPROVED (DEMO)'); renderDemoAdminQueue();">Approve</button>
                    <button class="btn-inst-secondary" style="height:30px; padding:0 10px; font-size:12px;" onclick="UniChristDemoService.updateSubmissionStatus('${s.id}', 'REJECTED (DEMO)', 'Missing supporting document'); renderDemoAdminQueue();">Reject</button>
                </div>
            </div>
        `).join('');
    };

    document.addEventListener('DOMContentLoaded', function () {
        if (typeof global.renderDemoAdminQueue === 'function') {
            global.renderDemoAdminQueue();
        }
    });

    global.UniChristJourneys = UniChristJourneys;
})(window);
