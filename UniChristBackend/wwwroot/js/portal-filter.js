(function () {
    'use strict';

    function applyFilter(targetId) {
        var container = document.getElementById(targetId);
        if (!container) return;

        var textInput = document.querySelector('[data-pf-filter="' + targetId + '"]');
        var selectInput = document.querySelector('[data-pf-select="' + targetId + '"]');
        var countEl = document.querySelector('[data-pf-count="' + targetId + '"]');

        var term = textInput ? textInput.value.trim().toLowerCase() : '';
        var selected = selectInput ? selectInput.value.trim().toUpperCase() : '';
        var items = Array.prototype.slice.call(container.querySelectorAll('[data-pf-item]'));

        var visible = 0;
        items.forEach(function (item) {
            var hay = (item.getAttribute('data-pf-search') || item.textContent || '').toLowerCase();
            var kind = (item.getAttribute('data-pf-kind') || '').toUpperCase();
            var matchText = !term || hay.indexOf(term) !== -1;
            var matchSelect = !selected || selected === 'ALL' || kind === selected;
            var show = matchText && matchSelect;
            item.classList.toggle('pf-search-hidden', !show);
            if (show) visible++;
        });

        if (countEl) {
            countEl.textContent = visible + ' of ' + items.length + ' shown';
        }
    }

    function init() {
        var inputs = Array.prototype.slice.call(document.querySelectorAll('[data-pf-filter], [data-pf-select]'));
        var targets = {};
        inputs.forEach(function (el) {
            var targetId = el.getAttribute('data-pf-filter') || el.getAttribute('data-pf-select');
            if (!targetId) return;
            targets[targetId] = true;
            el.addEventListener('input', function () { applyFilter(targetId); });
            el.addEventListener('change', function () { applyFilter(targetId); });
        });
        Object.keys(targets).forEach(applyFilter);
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
