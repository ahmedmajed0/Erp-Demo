$(document).ready(() => {
    window.paymentTermsPagination = new GenericPagination({
        tableId: 'paymentTermsTable',
        tbodyId: 'dataTableBody',
        apiBase: '/api/PaymentTerms',
        reportTitle: resources.paymentTerms,
        exportFilename: 'PaymentTerms',
        printLabel: 'طباعة',
        noDataMessage: resources.paymentTermsEmptyTitle,
        noDataSubtext: resources.adjustSearchOrFilter,
        noDataIcon: 'fas fa-file-invoice-dollar',
        noDataAction: {
            label: resources.addTitle,
            icon: 'fas fa-plus-circle',
            onClick() {
                $('#addNewPaymentTermModal').modal('show');
            }
        },

        renderRow(paymentTerm, index, rowNumber) {
            const id = paymentTerm?.id || paymentTerm?.Id || '';
            const name = paymentTerm?.name || paymentTerm?.Name || paymentTerm?.nameAr || paymentTerm?.NameAr || paymentTerm?.nameEn || paymentTerm?.NameEn || '—';
            const dueAfterDays = paymentTerm?.dueAfterDays ?? paymentTerm?.DueAfterDays ?? '—';

            return `
                <tr>
                    <td class="text-center">${rowNumber}</td>
                    <td class="text-center"><strong>${name}</strong></td>
                    <td class="text-center"><span class="badge bg-info">${dueAfterDays}</span></td>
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

    $('[data-bs-target="#addNewPaymentTermModal"].btn-success').on('click', resetForm);
    $('#addNewPaymentTermModal').on('hidden.bs.modal', resetForm);
    $('#addNewPaymentTermModal').on('shown.bs.modal', function () {
        // ensure validation handlers are active and initial state is clean
        wireValidationAutoClear();
    });

    $(document).on('click', '[data-action="edit"]', function () {
        const id = $(this).data('id');
        const $btn = $(this);
        $btn.prop('disabled', true);

        $.get(`/api/PaymentTerms/${id}`)
            .done((res) => {
                if (res.success) {
                    populateForm(res.data);
                    $('#addNewPaymentTermModal').modal('show');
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

    $(document).on('click', '[data-action="delete"]', function () {
        const id = $(this).data('id');
        const $btn = $(this);

        alert.DeleteConfirmation((confirmed) => {
            if (!confirmed) return;

            const orig = $btn.html();
            $btn.prop('disabled', true).html('<span class="spinner-border spinner-border-sm"></span>');

            $.ajax({
                url: '/api/PaymentTerms/delete',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(id),
                success: (res) => {
                    if (res.success) {
                        alert.Success2(res.message);
                        window.paymentTermsPagination.reload();
                    } else {
                        alert.Error2(res.message || 'Failed to delete');
                    }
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

    $('#clearFiltersBtn').on('click', function () {
        $('#searchInput').val('');

        if (window.paymentTermsPagination?.currentState) {
            window.paymentTermsPagination.currentState.searchTerm = '';
            window.paymentTermsPagination.currentState.pageNumber = 1;
        }

        window.paymentTermsPagination?.reload?.();
    });

    $('#addNewPaymentTermForm').on('submit', function (e) {
        e.preventDefault();

        clearValidation();

        const dueAfterDays = parseInt($('#dueAfterDays').val(), 10);
        const isValid = validateForm({ dueAfterDays });
        if (!isValid) return;

        const $btn = $(this).find('button[type="submit"]');
        const orig = $btn.html();
        $btn.prop('disabled', true).addClass('disabled')
            .html('<span class="spinner-border spinner-border-sm"></span> Saving...');

        $.ajax({
            url: '/api/PaymentTerms/save',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                id: $('#paymentTermId').val() || undefined,
                nameAr: $('#paymentTermNameAr').val().trim() || null,
                nameEn: $('#paymentTermNameEn').val().trim() || null,
                dueAfterDays: dueAfterDays,
                description: ($('#paymentTermDescription').val() || '').trim() || null
            }),
            success: (res) => {
                if (res.success) {
                    alert.Success2(res.message);
                    $('#addNewPaymentTermModal').modal('hide');
                    window.paymentTermsPagination.reload();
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
                            let fieldId;

                            if (field === 'NameAr') fieldId = 'paymentTermNameAr';
                            else if (field === 'NameEn') fieldId = 'paymentTermNameEn';
                            else if (field === 'DueAfterDays') fieldId = 'dueAfterDays';
                            else fieldId = 'paymentTerm' + field;

                            const $input = $(`#${fieldId}`);
                            if ($input.length) {
                                $input.addClass('is-invalid');
                                $input
                                    .closest('.form-control-validation')
                                    .find('.invalid-feedback')
                                    .first()
                                    .text((messages && messages[0]) ? messages[0] : '');
                            }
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

    function populateForm(paymentTerm) {
        $('.modal-content .text-center h4').text(resources.editTitle);
        $('#paymentTermId').val(paymentTerm?.id || paymentTerm?.Id);
        $('#paymentTermNameAr').val(paymentTerm?.nameAr || paymentTerm?.NameAr);
        $('#paymentTermNameEn').val(paymentTerm?.nameEn || paymentTerm?.NameEn);
        $('#dueAfterDays').val(paymentTerm?.dueAfterDays ?? paymentTerm?.DueAfterDays ?? '');
        $('#paymentTermDescription').val(paymentTerm?.description || paymentTerm?.Description || '');
    }

    function resetForm() {
        $('.modal-content .text-center h4').text(resources.addTitle);
        $('#paymentTermId').val('');
        $('#paymentTermNameAr').val('');
        $('#paymentTermNameEn').val('');
        $('#dueAfterDays').val('');
        $('#paymentTermDescription').val('');
        $('#addNewPaymentTermForm')[0].classList.remove('was-validated');
        clearValidation();
        $('#addNewPaymentTermForm button[type="submit"]')
            .prop('disabled', false)
            .removeClass('disabled')
            .html(resources.SaveBtn);
    }

    function wireValidationAutoClear() {
        $('#paymentTermNameAr').off('input.paymentterm-validate').on('input.paymentterm-validate', function () {
            const val = ($(this).val() || '').trim();
            if (val) clearFieldInvalid($(this));
        });

        $('#paymentTermNameEn').off('input.paymentterm-validate').on('input.paymentterm-validate', function () {
            const val = ($(this).val() || '').trim();
            if (val) clearFieldInvalid($(this));
        });

        $('#dueAfterDays')
            .off('input.paymentterm-validate change.paymentterm-validate')
            .on('input.paymentterm-validate change.paymentterm-validate', function () {
                const n = parseInt($(this).val(), 10);
                if (!isNaN(n) && n >= 0) clearFieldInvalid($(this));
            });
    }

    function clearFieldInvalid($input) {
        $input.removeClass('is-invalid');
        const $feedback = $input.closest('.form-control-validation').find('.invalid-feedback').first();
        if ($feedback.length) {
            const original = $feedback.data('original-text');
            if (typeof original !== 'undefined') $feedback.text(original);
        }
    }

    function clearValidation() {
        $('#paymentTermNameAr, #paymentTermNameEn, #dueAfterDays').removeClass('is-invalid');
        // restore default messages (the Razor text) if they were overwritten
        $('#addNewPaymentTermForm .form-control-validation').each(function () {
            const $feedback = $(this).find('.invalid-feedback').first();
            const original = $feedback.data('original-text');
            if (typeof original !== 'undefined') $feedback.text(original);
            else $feedback.data('original-text', $feedback.text());
        });
    }

    function markInvalid($input, message) {
        $input.addClass('is-invalid');
        const $wrap = $input.closest('.form-control-validation');
        const $feedback = $wrap.find('.invalid-feedback').first();
        if ($feedback.length && message) $feedback.text(message);
    }

    function validateForm({ dueAfterDays }) {
        let ok = true;

        const nameAr = ($('#paymentTermNameAr').val() || '').trim();
        const nameEn = ($('#paymentTermNameEn').val() || '').trim();

        if (!nameAr) {
            markInvalid($('#paymentTermNameAr'));
            ok = false;
        }

        if (!nameEn) {
            markInvalid($('#paymentTermNameEn'));
            ok = false;
        }

        if (isNaN(dueAfterDays) || dueAfterDays < 0) {
            // keep the same invalid-feedback (FieldRequired) unless you want a custom resource
            markInvalid($('#dueAfterDays'));
            ok = false;
        }

        return ok;
    }
});
