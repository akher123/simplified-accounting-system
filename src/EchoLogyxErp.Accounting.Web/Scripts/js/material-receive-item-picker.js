(function () {
    'use strict';

    var maxSuggestions = 12;

    function initMaterialReceiveItemPicker() {
        var items = window.materialReceiveItems;
        if (!Array.isArray(items)) {
            items = [];
        }

        var searchInput = document.getElementById('mrItemSearch');
        var hiddenId = document.getElementById('hfItemId');
        var suggestions = document.getElementById('mrItemSuggestions');
        var amountInput = document.getElementById('txtLineAmount');
        var qtyInput = document.getElementById('txtQuantity');
        var rateInput = document.getElementById('txtRate');
        if (!searchInput || !hiddenId || !suggestions) {
            return;
        }

        var activeIndex = -1;
        var filtered = [];

        function updateLineAmount() {
            if (!amountInput || !qtyInput || !rateInput) {
                return;
            }
            var qty = parseFloat(qtyInput.value);
            var rate = parseFloat(rateInput.value);
            if (isNaN(qty) || isNaN(rate)) {
                amountInput.value = '0';
                return;
            }
            amountInput.value = (qty * rate).toFixed(3);
        }

        if (qtyInput) {
            qtyInput.addEventListener('input', updateLineAmount);
        }
        if (rateInput) {
            rateInput.addEventListener('input', updateLineAmount);
        }

        function closeSuggestions() {
            suggestions.classList.remove('is-open');
            suggestions.innerHTML = '';
            activeIndex = -1;
            filtered = [];
        }

        function selectItem(item) {
            hiddenId.value = String(item.id);
            searchInput.value = item.label;
            closeSuggestions();
        }

        function renderSuggestions(list) {
            suggestions.innerHTML = '';
            if (!list.length) {
                closeSuggestions();
                return;
            }

            var group = document.createElement('div');
            group.className = 'list-group list-group-flush';
            list.forEach(function (item, index) {
                var button = document.createElement('button');
                button.type = 'button';
                button.className = 'list-group-item list-group-item-action py-2';
                button.setAttribute('data-index', String(index));
                button.innerHTML =
                    '<div class="fw-semibold">' + escapeHtml(item.name) + '</div>' +
                    '<div class="mr-suggest-code">' + escapeHtml(item.code) +
                    (item.uom ? ' · ' + escapeHtml(item.uom) : '') + '</div>';
                button.addEventListener('mousedown', function (e) {
                    e.preventDefault();
                    selectItem(item);
                });
                group.appendChild(button);
            });
            suggestions.appendChild(group);
            suggestions.classList.add('is-open');
        }

        function filterItems(term) {
            var q = (term || '').trim().toLowerCase();
            if (q.length < 1) {
                return [];
            }

            return items.filter(function (item) {
                return (item.code && item.code.toLowerCase().indexOf(q) >= 0) ||
                    (item.name && item.name.toLowerCase().indexOf(q) >= 0) ||
                    (item.label && item.label.toLowerCase().indexOf(q) >= 0);
            }).slice(0, maxSuggestions);
        }

        searchInput.addEventListener('input', function () {
            hiddenId.value = '';
            filtered = filterItems(searchInput.value);
            renderSuggestions(filtered);
        });

        searchInput.addEventListener('keydown', function (e) {
            if (!filtered.length) {
                return;
            }

            if (e.key === 'ArrowDown') {
                e.preventDefault();
                activeIndex = Math.min(activeIndex + 1, filtered.length - 1);
                highlightActive();
            } else if (e.key === 'ArrowUp') {
                e.preventDefault();
                activeIndex = Math.max(activeIndex - 1, 0);
                highlightActive();
            } else if (e.key === 'Enter' && activeIndex >= 0) {
                e.preventDefault();
                selectItem(filtered[activeIndex]);
            } else if (e.key === 'Escape') {
                closeSuggestions();
            }
        });

        function highlightActive() {
            var buttons = suggestions.querySelectorAll('.list-group-item');
            for (var i = 0; i < buttons.length; i++) {
                buttons[i].classList.toggle('active', i === activeIndex);
            }
        }

        document.addEventListener('click', function (e) {
            if (!suggestions.contains(e.target) && e.target !== searchInput) {
                closeSuggestions();
            }
        });

        if (hiddenId.value && searchInput.value) {
            var id = parseInt(hiddenId.value, 10);
            if (!isNaN(id)) {
                for (var j = 0; j < items.length; j++) {
                    if (items[j].id === id) {
                        searchInput.value = items[j].label;
                        break;
                    }
                }
            }
        }

        updateLineAmount();
    }

    function escapeHtml(text) {
        if (text == null) {
            return '';
        }
        return String(text)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }

    window.materialReceiveItemPickerInit = initMaterialReceiveItemPicker;

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initMaterialReceiveItemPicker);
    } else {
        initMaterialReceiveItemPicker();
    }
})();