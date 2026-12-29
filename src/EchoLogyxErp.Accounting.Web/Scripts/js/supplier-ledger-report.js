(function () {
    'use strict';

    var maxSuggestions = 12;

    function initSupplierLedgerAccountPicker() {
        var accounts = window.supplierLedgerAccounts;
        if (!Array.isArray(accounts)) {
            accounts = [];
        }

        var searchInput = document.getElementById('slAccountSearch');
        var hiddenId = document.getElementById('hfSupplierAccountId');
        var suggestions = document.getElementById('slAccountSuggestions');
        if (!searchInput || !hiddenId || !suggestions) {
            return;
        }

        var activeIndex = -1;
        var filtered = [];

        function closeSuggestions() {
            suggestions.classList.remove('is-open');
            suggestions.innerHTML = '';
            activeIndex = -1;
            filtered = [];
        }

        function selectAccount(account) {
            hiddenId.value = String(account.id);
            searchInput.value = account.label;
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
            list.forEach(function (account, index) {
                var item = document.createElement('button');
                item.type = 'button';
                item.className = 'list-group-item list-group-item-action py-2';
                item.setAttribute('data-index', String(index));
                item.innerHTML =
                    '<div class="fw-semibold">' + escapeHtml(account.name) + '</div>' +
                    '<div class="gl-suggest-code">' + escapeHtml(account.code) + '</div>';
                item.addEventListener('mousedown', function (e) {
                    e.preventDefault();
                    selectAccount(account);
                });
                group.appendChild(item);
            });
            suggestions.appendChild(group);
            suggestions.classList.add('is-open');
        }

        function filterAccounts(term) {
            var q = (term || '').trim().toLowerCase();
            if (q.length < 1) {
                return [];
            }

            return accounts.filter(function (a) {
                return (a.code && a.code.toLowerCase().indexOf(q) >= 0) ||
                    (a.name && a.name.toLowerCase().indexOf(q) >= 0) ||
                    (a.label && a.label.toLowerCase().indexOf(q) >= 0);
            }).slice(0, maxSuggestions);
        }

        searchInput.addEventListener('input', function () {
            hiddenId.value = '';
            filtered = filterAccounts(searchInput.value);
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
                selectAccount(filtered[activeIndex]);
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
                for (var j = 0; j < accounts.length; j++) {
                    if (accounts[j].id === id) {
                        searchInput.value = accounts[j].label;
                        break;
                    }
                }
            }
        }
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

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initSupplierLedgerAccountPicker);
    } else {
        initSupplierLedgerAccountPicker();
    }
})();