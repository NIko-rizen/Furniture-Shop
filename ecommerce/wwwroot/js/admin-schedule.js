(function () {
    'use strict';

    var detailPanel = document.getElementById('scheduleDetailPanel');
    if (!detailPanel) return;

    var antiForgeryToken = document.querySelector('#antiForgeryForm input[name="__RequestVerificationToken"]');
    var token = antiForgeryToken ? antiForgeryToken.value : '';

    function getDate() {
        var detail = detailPanel.querySelector('.schedule-detail');
        return detail ? detail.getAttribute('data-date') : null;
    }

    function getHeaders() {
        var headers = new Headers({
            'RequestVerificationToken': token
        });
        return headers;
    }

    function showError(message) {
        var statusBadge = detailPanel.querySelector('.schedule-detail__status-badge');
        if (statusBadge) {
            var original = statusBadge.textContent;
            statusBadge.textContent = 'エラー: ' + message;
            statusBadge.style.background = 'var(--bg-danger)';
            statusBadge.style.color = 'var(--text-danger)';
            setTimeout(function () {
                statusBadge.textContent = original;
                statusBadge.style.background = '';
                statusBadge.style.color = '';
            }, 3000);
        }
    }

    function reloadDetail(date) {
        if (!date) return;
        var url = '/Admin/Schedule/GetDateDetail?date=' + encodeURIComponent(date);
        fetch(url)
            .then(function (r) { return r.text(); })
            .then(function (html) {
                detailPanel.innerHTML = html;
                initToggleHandlers();
                initActionHandlers();
            })
            .catch(function () {
                showError('日付詳細の読み込みに失敗しました。');
            });
    }

    /* --- Toggle Handlers --- */
    function initToggleHandlers() {
        var toggles = detailPanel.querySelectorAll('.schedule-toggle__input');
        toggles.forEach(function (input) {
            input.addEventListener('change', function () {
                var slotId = this.getAttribute('data-slot-id');
                var date = getDate();
                if (!date) return;

                var formData = new FormData();
                formData.append('date', date);
                formData.append('slotId', slotId);

                var originalChecked = !this.checked;

                fetch('/Admin/Schedule/ToggleBlock', {
                    method: 'POST',
                    headers: getHeaders(),
                    body: new URLSearchParams(formData)
                })
                .then(function (r) { return r.json(); })
                .then(function (data) {
                    if (!data.success) {
                        this.checked = originalChecked;
                        showError(data.message || 'スロットの切替に失敗しました。');
                    }
                }.bind(this))
                .catch(function () {
                    this.checked = originalChecked;
                    showError('ネットワークエラー。');
                }.bind(this));
            });
        });
    }

    /* --- Quick Action Handlers --- */
    function initActionHandlers() {
        var blockBtn = detailPanel.querySelector('[data-action="block-day"]');
        var openBtn = detailPanel.querySelector('[data-action="open-day"]');

        if (blockBtn) {
            blockBtn.addEventListener('click', function () {
                var date = getDate();
                if (!date) return;
                if (!confirm('この日のすべての時間枠をブロックしますか？')) return;

                var formData = new FormData();
                formData.append('date', date);

                fetch('/Admin/Schedule/BlockDay', {
                    method: 'POST',
                    headers: getHeaders(),
                    body: new URLSearchParams(formData)
                })
                .then(function (r) { return r.json(); })
                .then(function (data) {
                    if (data.success) {
                        reloadDetail(date);
                    } else {
                        showError(data.message || '日のブロックに失敗しました。');
                    }
                })
                .catch(function () {
                    showError('Network error.');
                });
            });
        }

        if (openBtn) {
            openBtn.addEventListener('click', function () {
                var date = getDate();
                if (!date) return;
                if (!confirm('この日のすべての時間枠を開放しますか？')) return;

                var formData = new FormData();
                formData.append('date', date);

                fetch('/Admin/Schedule/OpenDay', {
                    method: 'POST',
                    headers: getHeaders(),
                    body: new URLSearchParams(formData)
                })
                .then(function (r) { return r.json(); })
                .then(function (data) {
                    if (data.success) {
                        reloadDetail(date);
                    } else {
                        showError(data.message || '日の開放に失敗しました。');
                    }
                })
                .catch(function () {
                    showError('Network error.');
                });
            });
        }
    }

    /* --- Bulk Edit Modal --- */
    var bulkEditBtn = document.getElementById('bulkEditBtn');
    var bulkEditOverlay = document.getElementById('bulkEditOverlay');
    var bulkEditClose = document.getElementById('bulkEditClose');
    var bulkEditCancel = document.getElementById('bulkEditCancel');
    var bulkEditForm = document.getElementById('bulkEditForm');
    var bulkEditMessage = document.getElementById('bulkEditMessage');

    function openModal() {
        bulkEditOverlay.style.display = 'flex';
        bulkEditMessage.style.display = 'none';
        bulkEditMessage.className = 'schedule-modal__message';
    }

    function closeModal() {
        bulkEditOverlay.style.display = 'none';
    }

    if (bulkEditBtn) {
        bulkEditBtn.addEventListener('click', openModal);
    }

    if (bulkEditClose) {
        bulkEditClose.addEventListener('click', closeModal);
    }

    if (bulkEditCancel) {
        bulkEditCancel.addEventListener('click', closeModal);
    }

    bulkEditOverlay.addEventListener('click', function (e) {
        if (e.target === bulkEditOverlay) closeModal();
    });

    if (bulkEditForm) {
        bulkEditForm.addEventListener('submit', function (e) {
            e.preventDefault();

            var fromDate = this.querySelector('input[name="fromDate"]').value;
            var toDate = this.querySelector('input[name="toDate"]').value;
            var slotCheckboxes = this.querySelectorAll('input[name="slotIds"]:checked');
            var blockRadio = this.querySelector('input[name="block"]:checked');
            var block = blockRadio ? blockRadio.value === 'true' : true;

            if (!fromDate || !toDate) {
                bulkEditMessage.textContent = '日付範囲を選択してください。';
                bulkEditMessage.className = 'schedule-modal__message schedule-modal__message--error';
                return;
            }

            if (slotCheckboxes.length === 0) {
                bulkEditMessage.textContent = '少なくとも1つの時間枠を選択してください。';
                bulkEditMessage.className = 'schedule-modal__message schedule-modal__message--error';
                return;
            }

            var slotIds = [];
            slotCheckboxes.forEach(function (cb) {
                slotIds.push(parseInt(cb.value, 10));
            });

            var payload = JSON.stringify({
                fromDate: fromDate,
                toDate: toDate,
                selectedSlotIds: slotIds,
                block: block
            });

            var headers = getHeaders();
            headers.append('Content-Type', 'application/json');

            fetch('/Admin/Schedule/BulkEdit', {
                method: 'POST',
                headers: headers,
                body: payload
            })
            .then(function (r) { return r.json(); })
            .then(function (data) {
                if (data.success) {
                    bulkEditMessage.textContent = '一括更新が適用されました。';
                    bulkEditMessage.className = 'schedule-modal__message schedule-modal__message--success';
                    setTimeout(function () {
                        closeModal();
                        window.location.reload();
                    }, 1000);
                } else {
                    bulkEditMessage.textContent = data.message || '一括更新に失敗しました。';
                    bulkEditMessage.className = 'schedule-modal__message schedule-modal__message--error';
                }
            })
            .catch(function () {
                bulkEditMessage.textContent = 'ネットワークエラー。もう一度お試しください。';
                bulkEditMessage.className = 'schedule-modal__message schedule-modal__message--error';
            });
        });
    }

    /* --- Init on page load --- */
    initToggleHandlers();
    initActionHandlers();
})();
