(function () {
    'use strict';

    var STORAGE_BOOKMARKS = 'unichrist_library_bookmarks_v1';
    var STORAGE_ROOMS = 'unichrist_library_study_rooms_v1';
    var STORAGE_OFFLINE_LOANS = 'unichrist_library_offline_loans_v1';

    var OFFLINE_SAMPLE_BOOKS = [
        {
            bookId: 1,
            isbn: '978-0133970777',
            title: 'Fundamentals of Database Systems (7th Edition)',
            author: 'Ramez Elmasri, Shamkant B. Navathe',
            publisher: 'Pearson',
            edition: '7th',
            categoryName: 'Computer Science & Database Engineering',
            totalCopies: 10,
            availableCopies: 7,
            shelfLocation: 'Stack 3, Shelf B2'
        },
        {
            bookId: 2,
            isbn: '978-0078022159',
            title: 'Database System Concepts',
            author: 'Abraham Silberschatz, Henry F. Korth, S. Sudarshan',
            publisher: 'McGraw-Hill',
            edition: '6th',
            categoryName: 'Computer Science & Database Engineering',
            totalCopies: 12,
            availableCopies: 9,
            shelfLocation: 'Stack 3, Shelf B3'
        },
        {
            bookId: 3,
            isbn: '978-0262046305',
            title: 'Introduction to Algorithms (4th Edition)',
            author: 'Thomas H. Cormen, Charles E. Leiserson, Ronald L. Rivest',
            publisher: 'MIT Press',
            edition: '4th',
            categoryName: 'Algorithms & Theoretical Computing',
            totalCopies: 8,
            availableCopies: 3,
            shelfLocation: 'Stack 2, Shelf A1'
        },
        {
            bookId: 4,
            isbn: '978-1119800361',
            title: 'Operating System Concepts (10th Edition)',
            author: 'Abraham Silberschatz, Peter Baer Galvin, Greg Gagne',
            publisher: 'Wiley',
            edition: '10th',
            categoryName: 'Systems & Architecture',
            totalCopies: 6,
            availableCopies: 0,
            shelfLocation: 'Stack 4, Shelf C1'
        }
    ];

    function esc(value) {
        if (window.UniChristDemoStore && typeof window.UniChristDemoStore.escapeHtml === 'function') {
            return window.UniChristDemoStore.escapeHtml(value);
        }
        return String(value == null ? '' : value)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    function readJson(key, fallback) {
        try {
            var raw = localStorage.getItem(key);
            return raw ? JSON.parse(raw) : fallback;
        } catch (e) {
            return fallback;
        }
    }

    function writeJson(key, value) {
        try {
            localStorage.setItem(key, JSON.stringify(value));
        } catch (e) {
            // ignore quota errors
        }
    }

    function init() {
        var root = document.getElementById('libOpacRoot');
        if (!root) return;

        var isOfflinePreview = root.getAttribute('data-offline-preview') === 'true';

        // 1. Accessible Tabs
        var tabButtons = Array.prototype.slice.call(root.querySelectorAll('[role="tab"]'));
        var tabPanels = Array.prototype.slice.call(root.querySelectorAll('[role="tabpanel"]'));

        function activateTab(tabId) {
            tabButtons.forEach(function (btn) {
                var active = btn.id === tabId;
                btn.setAttribute('aria-selected', active ? 'true' : 'false');
            });
            tabPanels.forEach(function (panel) {
                var active = panel.getAttribute('aria-labelledby') === tabId;
                panel.classList.toggle('active', active);
            });
        }

        tabButtons.forEach(function (btn, idx) {
            btn.addEventListener('click', function () {
                activateTab(btn.id);
            });
            btn.addEventListener('keydown', function (e) {
                if (e.key === 'ArrowRight') {
                    e.preventDefault();
                    var next = tabButtons[(idx + 1) % tabButtons.length];
                    next.focus();
                    activateTab(next.id);
                } else if (e.key === 'ArrowLeft') {
                    e.preventDefault();
                    var prev = tabButtons[(idx - 1 + tabButtons.length) % tabButtons.length];
                    prev.focus();
                    activateTab(prev.id);
                }
            });
        });

        // 2. Bookmarks / Reading List
        function getBookmarks() {
            return readJson(STORAGE_BOOKMARKS, []);
        }

        function updateBookmarkCount() {
            var badge = document.getElementById('libKpiBookmarks');
            if (badge) badge.textContent = String(getBookmarks().length);
        }

        function renderBookmarks() {
            var container = document.getElementById('libReadingListContainer');
            if (!container) return;
            var items = getBookmarks();
            updateBookmarkCount();

            if (!items.length) {
                container.innerHTML = '<p style="color:#475569; margin:0;">Your reading list is empty. Use <strong>Save to Reading List</strong> on any catalogue record to bookmark titles and copy citations.</p>';
                return;
            }

            container.innerHTML = items.map(function (b) {
                return '<article class="lib-record" style="margin-bottom:10px;">' +
                    '<div>' +
                    '<div class="lib-record-meta">' +
                    '<span class="lib-badge lib-badge-cat">' + esc(b.categoryName || 'General') + '</span>' +
                    '<span class="lib-badge lib-badge-shelf">' + esc(b.shelfLocation || 'BYC Stack') + '</span>' +
                    '</div>' +
                    '<h3 class="lib-record-title">' + esc(b.title) + '</h3>' +
                    '<p class="lib-record-author">' + esc(b.author) + '</p>' +
                    '<p class="lib-record-details"><span>ISBN: ' + esc(b.isbn) + '</span><span>Publisher: ' + esc(b.publisher || 'Academic Press') + '</span></p>' +
                    '</div>' +
                    '<div class="lib-record-actions">' +
                    '<button type="button" class="uc-btn uc-btn-outline lib-copy-citation-btn" data-book-json="' + esc(JSON.stringify(b)) + '">Copy Citation</button>' +
                    '<button type="button" class="uc-btn uc-btn-outline lib-remove-bookmark-btn" data-book-id="' + esc(b.bookId) + '">Remove</button>' +
                    '</div>' +
                    '</article>';
            }).join('');

            Array.prototype.forEach.call(container.querySelectorAll('.lib-remove-bookmark-btn'), function (btn) {
                btn.addEventListener('click', function () {
                    var id = Number(btn.getAttribute('data-book-id'));
                    var next = getBookmarks().filter(function (x) { return Number(x.bookId) !== id; });
                    writeJson(STORAGE_BOOKMARKS, next);
                    syncBookmarkButtons();
                    renderBookmarks();
                });
            });

            Array.prototype.forEach.call(container.querySelectorAll('.lib-copy-citation-btn'), function (btn) {
                btn.addEventListener('click', function () {
                    var b = JSON.parse(btn.getAttribute('data-book-json'));
                    copyCitationText(b, btn);
                });
            });
        }

        function toggleBookmark(bookObj) {
            var list = getBookmarks();
            var exists = list.some(function (x) { return Number(x.bookId) === Number(bookObj.bookId); });
            if (exists) {
                list = list.filter(function (x) { return Number(x.bookId) !== Number(bookObj.bookId); });
            } else {
                list.push(bookObj);
            }
            writeJson(STORAGE_BOOKMARKS, list);
            syncBookmarkButtons();
            renderBookmarks();
        }

        function syncBookmarkButtons() {
            var list = getBookmarks();
            Array.prototype.forEach.call(document.querySelectorAll('.lib-bookmark-btn'), function (btn) {
                var id = Number(btn.getAttribute('data-book-id'));
                var saved = list.some(function (x) { return Number(x.bookId) === id; });
                btn.textContent = saved ? 'Saved in Reading List' : 'Save to Reading List';
                btn.setAttribute('aria-pressed', saved ? 'true' : 'false');
            });
        }

        // 3. Bibliographic Record Inspector Modal (Harvard HOLLIS / Stanford SearchWorks style)
        var modalBackdrop = document.getElementById('libRecordModal');
        var modalCloseBtn = document.getElementById('libModalCloseBtn');
        var lastFocusedEl = null;

        function formatApa(b) {
            return (b.author || 'Unknown Author') + '. ' + (b.title || 'Untitled') +
                (b.edition ? ' (' + b.edition + ' ed.). ' : '. ') +
                (b.publisher || 'University Press') + '. ISBN: ' + (b.isbn || 'N/A') + '.';
        }

        function copyCitationText(b, triggerBtn) {
            var text = formatApa(b);
            if (navigator.clipboard && navigator.clipboard.writeText) {
                navigator.clipboard.writeText(text).then(function () {
                    if (triggerBtn) {
                        var orig = triggerBtn.textContent;
                        triggerBtn.textContent = 'Citation Copied';
                        setTimeout(function () { triggerBtn.textContent = orig; }, 1600);
                    }
                }).catch(function () { });
            }
        }

        function openRecordModal(bookObj) {
            if (!modalBackdrop) return;
            lastFocusedEl = document.activeElement;
            document.getElementById('libModalTitle').textContent = bookObj.title || 'Bibliographic Record';
            document.getElementById('libModalAuthor').textContent = bookObj.author || '';
            document.getElementById('libModalIsbn').textContent = bookObj.isbn || 'N/A';
            document.getElementById('libModalPublisher').textContent = bookObj.publisher || 'Not specified';
            document.getElementById('libModalEdition').textContent = bookObj.edition || 'Standard';
            document.getElementById('libModalCategory').textContent = bookObj.categoryName || 'General Collection';
            document.getElementById('libModalShelf').textContent = bookObj.shelfLocation || 'BYC Knowledge Commons';
            document.getElementById('libModalCopies').textContent =
                String(bookObj.availableCopies) + ' of ' + String(bookObj.totalCopies) + ' copies available';
            document.getElementById('libModalCitation').textContent = formatApa(bookObj);

            var copyBtn = document.getElementById('libModalCopyCitationBtn');
            if (copyBtn) {
                copyBtn.onclick = function () { copyCitationText(bookObj, copyBtn); };
            }

            modalBackdrop.classList.add('open');
            modalBackdrop.setAttribute('aria-hidden', 'false');
            if (modalCloseBtn) modalCloseBtn.focus();
        }

        function closeRecordModal() {
            if (!modalBackdrop) return;
            modalBackdrop.classList.remove('open');
            modalBackdrop.setAttribute('aria-hidden', 'true');
            if (lastFocusedEl && typeof lastFocusedEl.focus === 'function') {
                lastFocusedEl.focus();
            }
        }

        if (modalCloseBtn) {
            modalCloseBtn.addEventListener('click', closeRecordModal);
        }
        if (modalBackdrop) {
            modalBackdrop.addEventListener('click', function (e) {
                if (e.target === modalBackdrop) closeRecordModal();
            });
        }
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && modalBackdrop && modalBackdrop.classList.contains('open')) {
                closeRecordModal();
            }
        });

        function bindRecordButtons(scope) {
            Array.prototype.forEach.call(scope.querySelectorAll('.lib-inspect-btn'), function (btn) {
                btn.addEventListener('click', function () {
                    var payload = JSON.parse(btn.getAttribute('data-book-json'));
                    openRecordModal(payload);
                });
            });
            Array.prototype.forEach.call(scope.querySelectorAll('.lib-bookmark-btn'), function (btn) {
                btn.addEventListener('click', function () {
                    var payload = JSON.parse(btn.getAttribute('data-book-json'));
                    toggleBookmark(payload);
                });
            });
        }

        // 4. Instant client-side quick filter on rendered rows
        var quickInput = document.getElementById('libQuickFilter');
        if (quickInput) {
            quickInput.addEventListener('input', function () {
                var term = quickInput.value.trim().toLowerCase();
                var rows = Array.prototype.slice.call(document.querySelectorAll('#libRecordList .lib-record'));
                var visible = 0;
                rows.forEach(function (row) {
                    var hay = (row.getAttribute('data-search') || '').toLowerCase();
                    var match = !term || hay.indexOf(term) !== -1;
                    row.style.display = match ? '' : 'none';
                    if (match) visible++;
                });
                var countEl = document.getElementById('libVisibleCount');
                if (countEl) countEl.textContent = String(visible);
            });
        }

        // 5. Study Space & Carrel Reservations (Reading Room / Discussion Rooms)
        var roomForm = document.getElementById('libStudyRoomForm');
        var roomList = document.getElementById('libStudyRoomList');
        var roomMsg = document.getElementById('libStudyRoomMsg');

        function renderStudyRooms() {
            if (!roomList) return;
            var bookings = readJson(STORAGE_ROOMS, []);
            if (!bookings.length) {
                roomList.innerHTML = '<p style="color:#475569; margin:0;">No active study space reservations.</p>';
                return;
            }
            roomList.innerHTML = bookings.map(function (r) {
                return '<div style="display:flex; justify-content:space-between; align-items:center; gap:10px; padding:10px 12px; border:1px solid #E2E8F0; border-radius:6px; margin-bottom:8px;">' +
                    '<div><strong>' + esc(r.space) + '</strong><br><small style="color:#475569;">' + esc(r.date) + ' · ' + esc(r.slot) + ' (' + esc(r.purpose) + ')</small></div>' +
                    '<button type="button" class="uc-btn uc-btn-outline uc-btn-sm lib-cancel-room-btn" data-room-id="' + esc(r.id) + '">Cancel</button>' +
                    '</div>';
            }).join('');

            Array.prototype.forEach.call(roomList.querySelectorAll('.lib-cancel-room-btn'), function (btn) {
                btn.addEventListener('click', function () {
                    var id = btn.getAttribute('data-room-id');
                    var next = readJson(STORAGE_ROOMS, []).filter(function (x) { return String(x.id) !== String(id); });
                    writeJson(STORAGE_ROOMS, next);
                    renderStudyRooms();
                });
            });
        }

        if (roomForm) {
            roomForm.addEventListener('submit', function (e) {
                e.preventDefault();
                var space = document.getElementById('libSpaceSelect').value;
                var date = document.getElementById('libSpaceDate').value;
                var slot = document.getElementById('libSpaceSlot').value;
                var purpose = document.getElementById('libSpacePurpose').value.trim() || 'Individual Study';
                if (!date) {
                    if (roomMsg) roomMsg.textContent = 'Please select a reservation date.';
                    return;
                }
                var bookings = readJson(STORAGE_ROOMS, []);
                var duplicate = bookings.some(function (b) {
                    return b.space === space && b.date === date && b.slot === slot;
                });
                if (duplicate) {
                    if (roomMsg) roomMsg.textContent = 'You already hold a reservation for this space and slot.';
                    return;
                }
                bookings.unshift({
                    id: 'ROOM-' + Date.now(),
                    space: space,
                    date: date,
                    slot: slot,
                    purpose: purpose
                });
                writeJson(STORAGE_ROOMS, bookings);
                if (roomMsg) roomMsg.textContent = 'Study space reserved for ' + date + ' (' + slot + ').';
                renderStudyRooms();
            });
        }

        // 6. Offline Preview Hydration (only when DbOfflinePreview is active in dev mode)
        if (isOfflinePreview) {
            var listEl = document.getElementById('libRecordList');
            var offlineLoans = readJson(STORAGE_OFFLINE_LOANS, [
                {
                    id: 9001,
                    bookId: 1,
                    title: 'Fundamentals of Database Systems (7th Edition)',
                    status: 'ISSUED',
                    dueDate: '2026-12-27'
                }
            ]);

            function renderOfflineCatalog() {
                if (!listEl) return;
                listEl.innerHTML = OFFLINE_SAMPLE_BOOKS.map(function (b) {
                    var held = offlineLoans.some(function (l) {
                        return l.bookId === b.bookId && (l.status === 'PENDING' || l.status === 'ISSUED');
                    });
                    var availCopies = b.availableCopies - offlineLoans.filter(function (l) {
                        return l.bookId === b.bookId && l.status === 'PENDING';
                    }).length;
                    var availBadge = availCopies > 0
                        ? '<span class="lib-badge lib-badge-avail">' + availCopies + ' of ' + b.totalCopies + ' Available</span>'
                        : '<span class="lib-badge lib-badge-out">Checked Out (0 of ' + b.totalCopies + ')</span>';
                    var actionHtml = held
                        ? '<span class="lib-badge lib-badge-hold">Active Hold / Loan</span>'
                        : (availCopies > 0
                            ? '<button type="button" class="uc-btn uc-btn-primary lib-offline-reserve-btn" data-book-id="' + b.bookId + '">Place Hold (Demo)</button>'
                            : '<span style="font-size:12px; color:#64748B;">No copies available</span>');

                    return '<article class="lib-record" data-search="' + esc(b.title + ' ' + b.author + ' ' + b.isbn + ' ' + b.shelfLocation) + '">' +
                        '<div>' +
                        '<div class="lib-record-meta">' + availBadge +
                        '<span class="lib-badge lib-badge-cat">' + esc(b.categoryName) + '</span>' +
                        '<span class="lib-badge lib-badge-shelf">' + esc(b.shelfLocation) + '</span>' +
                        '</div>' +
                        '<h3 class="lib-record-title">' + esc(b.title) + '</h3>' +
                        '<p class="lib-record-author">' + esc(b.author) + '</p>' +
                        '<p class="lib-record-details"><span>ISBN: ' + esc(b.isbn) + '</span><span>Publisher: ' + esc(b.publisher) + ' (' + esc(b.edition) + ')</span></p>' +
                        '</div>' +
                        '<div class="lib-record-actions">' +
                        actionHtml +
                        '<button type="button" class="uc-btn uc-btn-outline lib-inspect-btn" data-book-json="' + esc(JSON.stringify(b)) + '">Inspect Record</button>' +
                        '<button type="button" class="uc-btn uc-btn-outline lib-bookmark-btn" data-book-id="' + b.bookId + '" data-book-json="' + esc(JSON.stringify(b)) + '">Save to Reading List</button>' +
                        '</div>' +
                        '</article>';
                }).join('');

                var countEl = document.getElementById('libVisibleCount');
                if (countEl) countEl.textContent = String(OFFLINE_SAMPLE_BOOKS.length);

                bindRecordButtons(listEl);
                syncBookmarkButtons();

                Array.prototype.forEach.call(listEl.querySelectorAll('.lib-offline-reserve-btn'), function (btn) {
                    btn.addEventListener('click', function () {
                        var id = Number(btn.getAttribute('data-book-id'));
                        var book = OFFLINE_SAMPLE_BOOKS.find(function (x) { return x.bookId === id; });
                        if (!book) return;
                        offlineLoans.unshift({
                            id: Date.now(),
                            bookId: book.bookId,
                            title: book.title,
                            status: 'PENDING',
                            dueDate: null
                        });
                        writeJson(STORAGE_OFFLINE_LOANS, offlineLoans);
                        renderOfflineCatalog();
                        renderOfflineLoans();
                    });
                });
            }

            function renderOfflineLoans() {
                var loanBox = document.getElementById('libOfflineLoansList');
                if (!loanBox) return;
                if (!offlineLoans.length) {
                    loanBox.innerHTML = '<p style="color:#475569; margin:0;">No active holds or loans in offline preview.</p>';
                    return;
                }
                loanBox.innerHTML = offlineLoans.map(function (l) {
                    var btn = '';
                    if (l.status === 'PENDING') {
                        btn = '<button type="button" class="uc-btn uc-btn-outline uc-btn-sm lib-off-cancel" data-loan-id="' + l.id + '">Cancel Hold</button>';
                    } else if (l.status === 'ISSUED') {
                        btn = '<button type="button" class="uc-btn uc-btn-primary uc-btn-sm lib-off-renew" data-loan-id="' + l.id + '">Renew (+7 Days)</button>';
                    }
                    return '<div class="lib-record" style="margin-bottom:8px;">' +
                        '<div><strong>#' + esc(l.id) + ' · ' + esc(l.title) + '</strong><br><small style="color:#475569;">Status: ' + esc(l.status) + (l.dueDate ? ' · Due: ' + esc(l.dueDate) : '') + '</small></div>' +
                        '<div>' + btn + '</div>' +
                        '</div>';
                }).join('');

                Array.prototype.forEach.call(loanBox.querySelectorAll('.lib-off-cancel'), function (btn) {
                    btn.addEventListener('click', function () {
                        var id = Number(btn.getAttribute('data-loan-id'));
                        offlineLoans = offlineLoans.map(function (l) {
                            return l.id === id ? Object.assign({}, l, { status: 'CANCELLED' }) : l;
                        });
                        writeJson(STORAGE_OFFLINE_LOANS, offlineLoans);
                        renderOfflineCatalog();
                        renderOfflineLoans();
                    });
                });
                Array.prototype.forEach.call(loanBox.querySelectorAll('.lib-off-renew'), function (btn) {
                    btn.addEventListener('click', function () {
                        var id = Number(btn.getAttribute('data-loan-id'));
                        offlineLoans = offlineLoans.map(function (l) {
                            if (l.id !== id || !l.dueDate) return l;
                            var d = new Date(l.dueDate + 'T00:00:00');
                            d.setDate(d.getDate() + 7);
                            return Object.assign({}, l, { dueDate: d.toISOString().slice(0, 10) });
                        });
                        writeJson(STORAGE_OFFLINE_LOANS, offlineLoans);
                        renderOfflineLoans();
                    });
                });
            }

            renderOfflineCatalog();
            renderOfflineLoans();
        } else {
            bindRecordButtons(root);
            syncBookmarkButtons();
        }

        renderBookmarks();
        renderStudyRooms();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
