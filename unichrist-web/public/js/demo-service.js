/**
 * UniChrist Frontend Demonstration State Service Adapter
 * Manages persistent browser-local demonstration state so every user journey
 * (carts, bookings, forms, claims, notifications, approvals) has a complete
 * end-to-end flow. Clearly separated for future C# / MySQL API replacement.
 */
(function (global) {
    'use strict';

    const STORAGE_KEY = 'unichrist_demo_state_v1';

    function getDefaultState() {
        return {
            cart: [],
            orders: [],
            bookings: [],
            submissions: [
                {
                    id: 'YF-91024',
                    type: 'Yellow Form',
                    title: 'National AI Hackathon • Duty Claim',
                    dates: '18 Nov – 20 Nov 2026',
                    hours: 12,
                    student: 'Aarav Menon (2540001 - Demo)',
                    status: 'PENDING_HOD',
                    createdAt: '2026-11-21'
                }
            ],
            grievances: [],
            clubApplications: [],
            eventRegistrations: [],
            lostFoundClaims: [],
            marketplaceListings: [
                { id: 'MKT-101', title: 'Engineering Drawing Kit & Drafter', price: '₹450', seller: 'Riya S. (4BCA)', category: 'Academic Tools', condition: 'Gently Used', description: 'Complete mini-drafter, scale set, and carrying tube.' },
                { id: 'MKT-102', title: 'Database Systems Textbook (7th Ed.)', price: '₹380', seller: 'Kabir N. (6BCA)', category: 'Textbooks', condition: 'Like New', description: 'Silberschatz, Korth & Sudarshan — clean pages, no highlights.' }
            ],
            notifications: [
                { id: 'N-1', title: 'End Semester Examination Timetable Published', office: 'Controller of Examinations', date: '01 Dec 2026', unread: true, body: 'Odd Semester 2026–27 theory and practical schedules are available under Examinations.' },
                { id: 'N-2', title: 'Library Extended Hours Until 9:00 PM', office: 'Knowledge Commons', date: '28 Nov 2026', unread: true, body: 'Central Library reading halls remain open until 9:00 PM during the pre-examination period.' },
                { id: 'N-3', title: 'Yellow Form YF-91024 Submitted for HOD Review', office: 'Department of Computer Science', date: '21 Nov 2026', unread: false, body: 'Your co-curricular duty leave request has been queued for departmental verification.' }
            ],
            savedAccommodations: [],
            security: {
                twoFactorEnabled: true,
                activeSessions: 2
            }
        };
    }

    function load() {
        try {
            const raw = localStorage.getItem(STORAGE_KEY);
            if (!raw) return getDefaultState();
            return Object.assign(getDefaultState(), JSON.parse(raw));
        } catch (e) {
            return getDefaultState();
        }
    }

    function save(state) {
        try {
            localStorage.setItem(STORAGE_KEY, JSON.stringify(state));
        } catch (e) {
            // Ignore storage quota errors in restricted modes
        }
        return state;
    }

    function makeRef(prefix) {
        return `${prefix}-${Math.floor(10000 + Math.random() * 90000)}`;
    }

    const UniChristDemoService = {
        getState: load,

        resetDemoData() {
            const fresh = getDefaultState();
            save(fresh);
            return fresh;
        },

        addToCart(item) {
            const state = load();
            const existing = state.cart.find(c => c.id === item.id && c.option === item.option);
            if (existing) {
                existing.qty += (item.qty || 1);
            } else {
                state.cart.push({
                    id: item.id,
                    name: item.name,
                    price: item.price,
                    option: item.option || 'Standard',
                    source: item.source || 'Campus Store',
                    qty: item.qty || 1
                });
            }
            save(state);
            return state.cart;
        },

        removeFromCart(index) {
            const state = load();
            state.cart.splice(index, 1);
            save(state);
            return state.cart;
        },

        checkoutCart(notes) {
            const state = load();
            if (state.cart.length === 0) return null;
            const total = state.cart.reduce((sum, i) => sum + (i.price * i.qty), 0);
            const order = {
                id: makeRef('ORD'),
                items: state.cart.slice(),
                total,
                notes: notes || '',
                status: 'CONFIRMED (DEMO)',
                createdAt: new Date().toLocaleString()
            };
            state.orders.unshift(order);
            state.cart = [];
            save(state);
            return order;
        },

        createBooking(booking) {
            const state = load();
            const record = Object.assign({
                id: makeRef('BK'),
                status: 'CONFIRMED (DEMO)',
                createdAt: new Date().toLocaleString()
            }, booking);
            state.bookings.unshift(record);
            save(state);
            return record;
        },

        createSubmission(sub) {
            const state = load();
            const record = Object.assign({
                id: makeRef(sub.prefix || 'SUB'),
                status: sub.status || 'SUBMITTED (DEMO)',
                createdAt: new Date().toLocaleDateString()
            }, sub);
            state.submissions.unshift(record);
            save(state);
            return record;
        },

        updateSubmissionStatus(id, newStatus, remarks) {
            const state = load();
            const item = state.submissions.find(s => s.id === id);
            if (item) {
                item.status = newStatus;
                if (remarks) item.remarks = remarks;
                save(state);
            }
            return item;
        },

        createGrievance(ticket) {
            const state = load();
            const record = Object.assign({
                id: makeRef('GRV'),
                status: 'OPEN (DEMO)',
                createdAt: new Date().toLocaleString()
            }, ticket);
            state.grievances.unshift(record);
            save(state);
            return record;
        },

        addMarketplaceListing(listing) {
            const state = load();
            const record = Object.assign({
                id: makeRef('MKT'),
                createdAt: new Date().toLocaleDateString()
            }, listing);
            state.marketplaceListings.unshift(record);
            save(state);
            return record;
        },

        markAllNotificationsRead() {
            const state = load();
            state.notifications.forEach(n => { n.unread = false; });
            save(state);
            return state.notifications;
        },

        toggleNotificationRead(id) {
            const state = load();
            const n = state.notifications.find(x => x.id === id);
            if (n) n.unread = !n.unread;
            save(state);
            return state.notifications;
        },

        toggleSavedAccommodation(name) {
            const state = load();
            const idx = state.savedAccommodations.indexOf(name);
            if (idx >= 0) state.savedAccommodations.splice(idx, 1);
            else state.savedAccommodations.push(name);
            save(state);
            return state.savedAccommodations;
        },

        revokeOtherSessions() {
            const state = load();
            state.security.activeSessions = 1;
            save(state);
            return state.security;
        },

        toggleTwoFactor() {
            const state = load();
            state.security.twoFactorEnabled = !state.security.twoFactorEnabled;
            save(state);
            return state.security;
        }
    };

    global.UniChristDemoService = UniChristDemoService;
})(window);
