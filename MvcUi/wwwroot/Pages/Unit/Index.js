// ============================================================
//  Units.js — الـ Add / Edit / Delete الخاص بصفحة Units بس
//  الجدول والبحث والـ pagination شغالين في GenericPagination
// ============================================================
$(document).ready(() => {

    // ── 1. تشغيل الجدول ──────────────────────────────────────
    window.unitsPagination = new GenericPagination({
        tableId: 'unitsTable',
        tbodyId: 'dataTableBody',
        apiBase: '/api/Units',
        reportTitle: 'Units Report',
        exportFilename: 'Units',
        printLabel: 'طباعة',
        noDataMessage: resources.noUnitsFound,
        noDataSubtext: resources.adjustSearchOrFilter,
        noDataIcon: 'fas fa-box',
        noDataAction: {
            label: resources.addTitle,
            icon: 'fas fa-plus-circle',
            onClick() {
                $('#addNewUnitModal').modal('show');
            }
        },

        renderRow(unit, index, rowNumber) {
            const id = unit.id || unit.Id || '';
            const name = unit.Name || unit.name || unit.nameAr || unit.NameAr || unit.nameEn || unit.NameEn || '—';
            return `
                <tr>
                    <td class="text-center">${rowNumber}</td>
                    <td class="text-center"><strong>${name}</strong></td>
                    <td>
                        <div class="d-flex justify-content-center">
                            <div class="btn-group">
                                <button type="button"
                                        class="btn btn-sm btn-outline-primary dropdown-toggle"
                                        data-bs-toggle="dropdown" data-bs-boundary="viewport">
                                    <i class="fa-solid fa-ellipsis-vertical"></i>
                                </button>
                                <ul class="dropdown-menu">
                                    <li>
                                        <button type="button" class="dropdown-item" data-action="edit" data-id="${id}">
                                            <i class="fa-solid fa-pen-to-square"></i> ${resources.editBtn}
                                        </button>
                                    </li>
                                    <li>
                                        <button type="button" class="dropdown-item text-danger" data-action="delete" data-id="${id}">
                                            <i class="fa-solid fa-trash"></i> ${resources.deleteBtn}
                                        </button>
                                    </li>
                                </ul>
                            </div>
                        </div>
                    </td>
                </tr>`;
        }
    });

    // ── 2. Add button → reset form ────────────────────────────
    $('[data-bs-target="#addNewUnitModal"].btn-success').on('click', resetForm);
    $('#addNewUnitModal').on('hidden.bs.modal', resetForm);

    // ── 3. Edit ───────────────────────────────────────────────
    $(document).on('click', '[data-action="edit"]', function () {
        const id = $(this).data('id');
        const $btn = $(this);
        $btn.prop('disabled', true);

        $.get(`/api/Units/${id}`)
            .done((res) => {
                if (res.success) {
                    populateForm(res.data);
                    $('#addNewUnitModal').modal('show');
                } else {
                    alert.Error2(res.message || 'Failed to load data');
                }
            })
            .fail((xhr) => {
                try {
                    const res = JSON.parse(xhr.responseText);
                    alert.Error2(res.message || 'Failed to load data');
                } catch {
                    alert.Error2('Failed to load data');
                }
            })
            .always(() => $btn.prop('disabled', false));
    });

    // ── 4. Delete ─────────────────────────────────────────────
    $(document).on('click', '[data-action="delete"]', function () {
        const id = $(this).data('id');
        const $btn = $(this);

        alert.DeleteConfirmation((confirmed) => {
            if (!confirmed) return;

            const orig = $btn.html();
            $btn.prop('disabled', true).html('<span class="spinner-border spinner-border-sm"></span>');

            $.ajax({
                url: '/api/Units/delete', type: 'POST',
                contentType: 'application/json', data: JSON.stringify(id),
                success: (res) => {
                    if (res.success) { alert.Success2(res.message); window.unitsPagination.reload(); }
                    else { alert.Error2(res.message || 'Failed to delete'); }
                },
                error: (xhr) => {
                    try {
                        const res = JSON.parse(xhr.responseText);
                        alert.Error2(res.message || 'Failed to delete');
                    } catch {
                        alert.Error2('Failed to delete');
                    }
                },
                complete: () => $btn.prop('disabled', false).html(orig)
            });
        });
    });

    // ── 5. Save (Add / Edit) ──────────────────────────────────
    $('#addNewUnitForm').on('submit', function (e) {
        e.preventDefault();
        if (!this.checkValidity()) { this.classList.add('was-validated'); return; }

        const $btn = $(this).find('button[type="submit"]');
        const orig = $btn.html();
        $btn.prop('disabled', true).addClass('disabled')
            .html('<span class="spinner-border spinner-border-sm"></span> Saving...');

        $.ajax({
            url: '/api/Units/save', type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                id: $('#unitId').val() || undefined,
                nameAr: $('#unitNameAr').val().trim() || null,
                nameEn: $('#unitNameEn').val().trim() || null
            }),
            success: (res) => {
                if (res.success) {
                    alert.Success2(res.message);
                    $('#addNewUnitModal').modal('hide');
                    window.unitsPagination.reload();
                } else {
                    alert.Error2(res.message || 'Failed to save');
                    $btn.prop('disabled', false).removeClass('disabled').html(orig);
                }
            },
            error: (xhr) => {
                try {
                    const res = JSON.parse(xhr.responseText);
                    if (res.errors) {
                        Object.entries(res.errors).forEach(([field, messages]) => {
                            const fieldId = 'unit' + field; // NameAr → unitNameAr
                            $(`#${fieldId}`)
                                .addClass('is-invalid')
                                .closest('.form-floating')
                                .siblings('.invalid-feedback')
                                .text(messages[0]);
                        });
                    } else {
                        alert.Error2(res.message || 'Failed to save');
                    }
                } catch {
                    alert.Error2('Failed to save');
                }
                $btn.prop('disabled', false).removeClass('disabled').html(orig);
            }
        });
    });

    $('#clearFiltersBtn').on('click', function () {
        $('#searchInput').val('');

        if (window.unitsPagination?.currentState) {
            window.unitsPagination.currentState.searchTerm = '';
            window.unitsPagination.currentState.pageNumber = 1;
        }

        window.unitsPagination?.reload?.();
    });

    // ── Helpers ───────────────────────────────────────────────
    function populateForm(unit) {
        $('.modal-content .text-center h4').text(resources.editTitle);
        $('#unitId').val(unit.id || unit.Id);
        $('#unitNameAr').val(unit.nameAr || unit.NameAr);
        $('#unitNameEn').val(unit.nameEn || unit.NameEn);
    }

    function resetForm() {
        $('.modal-content .text-center h4').text(resources.addTitle);
        $('#unitId').val('');
        $('#unitNameAr').val('');
        $('#unitNameEn').val('');
        $('#addNewUnitForm')[0].classList.remove('was-validated');
        $('#unitNameAr, #unitNameEn')
            .removeClass('is-invalid')
            .next('.invalid-feedback').text('');
        $('#addNewUnitForm button[type="submit"]')
            .prop('disabled', false).removeClass('disabled')
            .html(resources.SaveBtn);
    }

});