// ── SweetAlert2 — Gold Dark Theme ────────────────────────────
if (typeof Swal !== 'undefined') {
    const SwalDark = Swal.mixin({
        background: '#0d1120',
        color: '#eceef4',
        confirmButtonColor: '#d4af37',
        cancelButtonColor: '#19233a',
        customClass: {
            popup: 'swal-csms-popup',
            confirmButton: 'swal-csms-confirm',
            cancelButton: 'swal-csms-cancel',
            input: 'swal-csms-input',
        }
    });
    window.SwalDark = SwalDark;
}

(function injectSwalStyles() {
    var style = document.createElement('style');
    style.textContent = `
        .swal2-popup.swal-csms-popup {
            background: #0d1120 !important;
            border: 1px solid rgba(212,175,55,0.18) !important;
            border-radius: 18px !important;
            box-shadow: 0 0 0 1px rgba(212,175,55,0.06),
                        0 24px 64px rgba(0,0,0,0.82) !important;
            font-family: 'Outfit', system-ui, sans-serif !important;
            overflow: hidden !important;
        }
        /* Gold top accent line on every popup */
        .swal2-popup.swal-csms-popup::before {
            content: '';
            position: absolute; top: 0; left: 0; right: 0; height: 2px;
            background: linear-gradient(90deg, transparent, #d4af37, transparent);
        }
        .swal2-title {
            color: #eceef4 !important;
            font-family: 'Playfair Display', Georgia, serif !important;
            font-weight: 700 !important; font-size: 1.15rem !important;
            letter-spacing: -0.01em !important;
        }
        .swal2-html-container, .swal2-content {
            color: #8892a4 !important; font-size: 0.88rem !important;
            font-family: 'Outfit', system-ui, sans-serif !important;
        }
        .swal2-html-container strong { color: #eceef4 !important; }
        .swal2-html-container p { margin: 0.4rem 0 !important; }

        .swal2-confirm.swal-csms-confirm {
            background: #d4af37 !important;
            color: #070a13 !important;
            border-radius: 7px !important;
            font-weight: 700 !important;
            font-family: 'Outfit', system-ui, sans-serif !important;
            letter-spacing: 0.06em !important;
            text-transform: uppercase !important;
            font-size: 0.78rem !important;
            box-shadow: 0 2px 14px rgba(212,175,55,0.38) !important;
            padding: 0.55rem 1.3rem !important;
        }
        .swal2-confirm.swal-csms-confirm:hover {
            background: #f0d060 !important;
            box-shadow: 0 4px 22px rgba(212,175,55,0.5) !important;
        }

        .swal2-cancel.swal-csms-cancel {
            background: #111827 !important;
            border: 1px solid rgba(255,255,255,0.07) !important;
            color: #8892a4 !important;
            border-radius: 7px !important;
            font-weight: 600 !important;
            font-family: 'Outfit', system-ui, sans-serif !important;
            letter-spacing: 0.06em !important;
            text-transform: uppercase !important;
            font-size: 0.78rem !important;
            padding: 0.55rem 1.3rem !important;
        }
        .swal2-cancel.swal-csms-cancel:hover {
            background: #19233a !important;
            color: #eceef4 !important;
            border-color: rgba(255,255,255,0.13) !important;
        }

        .swal2-input.swal-csms-input,
        .swal2-select {
            background: #0a0e1a !important;
            border: 1px solid rgba(255,255,255,0.07) !important;
            color: #eceef4 !important;
            border-radius: 7px !important;
            font-family: 'Outfit', system-ui, sans-serif !important;
            font-size: 0.9rem !important;
        }
        .swal2-input.swal-csms-input:focus,
        .swal2-select:focus {
            border-color: #d4af37 !important;
            box-shadow: 0 0 0 3px rgba(212,175,55,0.12) !important;
        }
        .swal2-select option { background: #0d1120; color: #eceef4; }

        /* Icon colours */
        .swal2-icon.swal2-warning  { border-color: #f59e0b !important; color: #f59e0b !important; }
        .swal2-icon.swal2-error    { border-color: #ef4444 !important; color: #ef4444 !important; }
        .swal2-icon.swal2-success  { border-color: #22c55e !important; color: #22c55e !important; }
        .swal2-icon.swal2-info     { border-color: #38bdf8 !important; color: #38bdf8 !important; }
        .swal2-icon.swal2-question { border-color: #d4af37 !important; color: #d4af37 !important; }
        .swal2-icon.swal2-success .swal2-success-ring { border-color: rgba(34,197,94,0.3) !important; }
        .swal2-icon.swal2-success [class^=swal2-success-line] { background-color: #22c55e !important; }

        .swal2-loader { border-color: #d4af37 transparent #d4af37 transparent !important; }
        .swal2-actions { gap: 0.5rem !important; margin-top: 1.25rem !important; }
        .swal2-footer { border-top: 1px solid rgba(255,255,255,0.06) !important; color: #4a5568 !important; }
    `;
    document.head.appendChild(style);
})();


document.addEventListener('DOMContentLoaded', function () {

    // ── Navbar: highlight active nav-item ─────────────────────────
    var currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll('.nav-links a').forEach(function (link) {
        var href = link.getAttribute('href');
        if (href && href !== '/') {
            var segment = href.toLowerCase().split('/').pop();
            if (segment && currentPath.includes(segment)) {
                link.classList.add('active');
            }
        }
    });

    // ── File Upload: show selected filename ──────────────────────
    document.querySelectorAll('input[type="file"]').forEach(function (input) {
        var feedback = document.createElement('span');
        feedback.style.cssText = [
            'display:block',
            'margin-top:0.4rem',
            'font-size:0.78rem',
            'font-family:"JetBrains Mono",monospace',
            'color:#d4af37',
            'opacity:0',
            'transition:opacity 0.2s ease'
        ].join(';');
        input.parentNode.insertBefore(feedback, input.nextSibling);

        input.addEventListener('change', function () {
            if (this.files && this.files.length > 0) {
                var file = this.files[0];
                var sizeMB = (file.size / (1024 * 1024)).toFixed(2);
                feedback.textContent = '\u2713 ' + file.name + '  (' + sizeMB + ' MB)';
                feedback.style.color = '#d4af37';
                feedback.style.opacity = '1';
                if (file.size > 10 * 1024 * 1024) {
                    feedback.style.color = '#f59e0b';
                    feedback.textContent = '\u26a0 ' + file.name + ' \u2014 large file (' + sizeMB + ' MB)';
                }
            } else {
                feedback.textContent = '';
                feedback.style.opacity = '0';
            }
        });
    });

    // ── Live Claim Total Calculator ──────────────────────────────
    var hoursInput = document.getElementById('HoursWorked');
    var rateInput = document.getElementById('HourlyRate');

    if (hoursInput && rateInput) {
        var preview = document.getElementById('liveTotalPreview');
        if (!preview) {
            preview = document.createElement('div');
            preview.id = 'liveTotalPreview';
            preview.style.cssText = [
                'margin-top:0.55rem',
                'padding:0.65rem 1rem',
                'background:rgba(212,175,55,0.07)',
                'border:1px solid rgba(212,175,55,0.2)',
                'border-radius:8px',
                'font-size:0.875rem',
                'font-family:"JetBrains Mono",monospace',
                'color:#d4af37',
                'font-weight:600',
                'display:none',
                'letter-spacing:0.04em'
            ].join(';');
            rateInput.closest('label')
                ? rateInput.closest('label').after(preview)
                : rateInput.after(preview);
        }
        function updateLiveTotal() {
            var h = parseFloat(hoursInput.value);
            var r = parseFloat(rateInput.value);
            if (!isNaN(h) && !isNaN(r) && h > 0 && r > 0) {
                preview.textContent = '\u25c6 Estimated Total: R ' + (h * r).toFixed(2);
                preview.style.display = 'block';
            } else {
                preview.style.display = 'none';
            }
        }
        hoursInput.addEventListener('input', updateLiveTotal);
        rateInput.addEventListener('input', updateLiveTotal);
    }

    // ── Table Row Stagger Animation ──────────────────────────────
    document.querySelectorAll('table tbody tr').forEach(function (row, i) {
        row.style.opacity = '0';
        row.style.transform = 'translateY(6px)';
        row.style.transition = 'opacity 0.25s ease, transform 0.25s ease';
        setTimeout(function () {
            row.style.opacity = '1';
            row.style.transform = 'translateY(0)';
        }, 40 + i * 30);
    });

    // ── Auto-dismiss alerts after 5 seconds ──────────────────────
    document.querySelectorAll('.alert').forEach(function (alert) {
        setTimeout(function () {
            alert.style.transition = 'opacity 0.5s ease, transform 0.5s ease';
            alert.style.opacity = '0';
            alert.style.transform = 'translateY(-6px)';
            setTimeout(function () { alert.remove(); }, 500);
        }, 5000);
    });

    // =========================================================
    // Claims Dashboard
    // =========================================================

    // ── Edit: open modal ─────────────────────────────────────────
    var editModalEl = document.getElementById('editClaimModal');

    if (editModalEl) {
        // Always get-or-create — never stack instances
        function getEditModal() {
            return bootstrap.Modal.getInstance(editModalEl) || new bootstrap.Modal(editModalEl, { backdrop: true, keyboard: true });
        }

        document.querySelectorAll('.edit-claim-btn').forEach(function (btn) {
            btn.addEventListener('click', function () {
                var id = this.dataset.id;
                var hours = this.dataset.hours;
                var rate = this.dataset.rate;

                document.getElementById('editClaimId').value = id;
                document.getElementById('editClaimIdDisplay').value = id;
                document.getElementById('editHoursWorked').value = hours;
                document.getElementById('editHourlyRate').value = rate;

                getEditModal().show();
            });
        });

        // On close: destroy the instance + scrub ALL backdrops so page never freezes
        editModalEl.addEventListener('hidden.bs.modal', function () {
            var inst = bootstrap.Modal.getInstance(editModalEl);
            if (inst) { inst.dispose(); }
            document.querySelectorAll('.modal-backdrop').forEach(function (bd) { bd.remove(); });
            document.body.classList.remove('modal-open');
            document.body.style.removeProperty('overflow');
            document.body.style.removeProperty('padding-right');
        });
    }

    // ── Edit: save ───────────────────────────────────────────────
    var saveEditBtn = document.getElementById('saveEditBtn');
    if (saveEditBtn) {
        saveEditBtn.addEventListener('click', async function () {
            var claimId = document.getElementById('editClaimId').value;
            var hours = document.getElementById('editHoursWorked').value;
            var rate = document.getElementById('editHourlyRate').value;
            var fileInput = document.getElementById('editDocument');

            if (!hours || !rate) {
                Swal.fire({ title: 'Missing Fields', text: 'Please enter hours worked and hourly rate.', icon: 'warning', ...swalBase() });
                return;
            }

            var result = await Swal.fire({
                title: 'Save Changes?',
                html: '<p>Update claim <strong>#' + claimId + '</strong><br>' + hours + ' hrs @ R' + rate + '/hr</p>',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonText: 'Save',
                reverseButtons: true,
                ...swalBase()
            });

            if (!result.isConfirmed) return;

            var formData = new FormData();
            formData.append('id', claimId);
            formData.append('hoursWorked', hours);
            formData.append('hourlyRate', rate);
            if (fileInput && fileInput.files.length > 0) {
                formData.append('newDocument', fileInput.files[0]);
            }

            try {
                var res = await fetch('/Home/EditClaimAjax', { method: 'POST', body: formData });
                var data = await res.json();
                if (data.success) {
                    await Swal.fire({ title: 'Saved!', text: data.message, icon: 'success', ...swalBase() });
                    location.reload();
                } else {
                    Swal.fire({ title: 'Error', text: data.message, icon: 'error', ...swalBase() });
                }
            } catch (err) {
                Swal.fire({ title: 'Error', text: 'Something went wrong.', icon: 'error', ...swalBase() });
            }
        });
    }

    // ── Delete ───────────────────────────────────────────────────
    document.querySelectorAll('.delete-claim-btn').forEach(function (btn) {
        btn.addEventListener('click', async function () {
            var claimId = this.dataset.id;

            var result = await Swal.fire({
                title: 'Delete Claim?',
                text: 'Claim #' + claimId + ' will be permanently removed.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonText: 'Delete',
                confirmButtonColor: '#ef4444',
                reverseButtons: true,
                ...swalBase()
            });

            if (!result.isConfirmed) return;

            try {
                var res = await fetch('/Home/DeleteClaim', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ id: claimId })
                });
                var data = await res.json();
                if (data.success) {
                    await Swal.fire({ title: 'Deleted!', text: 'Claim #' + claimId + ' removed.', icon: 'success', ...swalBase() });
                    location.reload();
                } else {
                    Swal.fire({ title: 'Error', text: data.message, icon: 'error', ...swalBase() });
                }
            } catch (err) {
                Swal.fire({ title: 'Error', text: 'Something went wrong.', icon: 'error', ...swalBase() });
            }
        });
    });

    // ── Filter ───────────────────────────────────────────────────
    var filterBtn = document.getElementById('filterButton');
    if (filterBtn) {
        filterBtn.addEventListener('click', async function () {
            var result = await Swal.fire({
                title: 'Filter Claims',
                input: 'select',
                inputOptions: { All: 'All', Pending: 'Pending', Approved: 'Approved', Denied: 'Denied' },
                inputPlaceholder: 'Select status',
                showCancelButton: true,
                confirmButtonText: 'Apply',
                ...swalBase()
            });
            if (result.value) {
                window.location.href = '/Home/Claims_Dashboard?status=' + result.value;
            }
        });
    }

    // ── Helper: shared SweetAlert base options ────────────────────
    function swalBase() {
        return {
            background: '#0d1120',
            color: '#eceef4',
            confirmButtonColor: '#d4af37',
            cancelButtonColor: '#19233a',
            customClass: {
                popup: 'swal-csms-popup',
                confirmButton: 'swal-csms-confirm',
                cancelButton: 'swal-csms-cancel',
                input: 'swal-csms-input',
            }
        };
    }

});