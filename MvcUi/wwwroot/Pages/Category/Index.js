$(document).ready(() => {
    window.categoriesPagination = new GenericPagination({
        tableId: 'categoriesTable',
        tbodyId: 'dataTableBody',
        apiBase: '/api/Categories',
        reportTitle: resources.categories,
        exportFilename: 'Categories',
        printLabel: 'طباعة',
        noDataMessage: resources.categoriesEmptyTitle,
        noDataSubtext: resources.adjustSearchOrFilter,
        noDataIcon: 'fas fa-layer-group',
        noDataAction: {
            label: resources.addTitle,
            icon: 'fas fa-layer-group',
            onClick() {
                $('#addNewCCModal').modal('show');
            }
        },

        renderRow(category, index, rowNumber) {
            const id = category?.id || category?.Id || '';
            const name =
                category?.name || category?.Name ||
                category?.nameAr || category?.NameAr ||
                category?.nameEn || category?.NameEn ||
                '—';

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

    $('[data-bs-target="#addNewCCModal"].btn-success').on('click', resetForm);
    $('#addNewCCModal').on('hidden.bs.modal', resetForm);

    $(document).on('click', '[data-action="edit"]', function () {
        const id = $(this).data('id');
        const $btn = $(this);
        $btn.prop('disabled', true);

        $.get(`/api/Categories/${id}`)
            .done((res) => {
                if (res.success) {
                    populateForm(res.data);
                    $('#addNewCCModal').modal('show');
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
                url: '/api/Categories/delete',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(id),
                success: (res) => {
                    if (res.success) {
                        alert.Success2(res.message);
                        window.categoriesPagination.reload();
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

        if (window.categoriesPagination?.currentState) {
            window.categoriesPagination.currentState.searchTerm = '';
            window.categoriesPagination.currentState.pageNumber = 1;
        }

        window.categoriesPagination?.reload?.();
    });

    $('#addNewCCForm').on('submit', function (e) {
        e.preventDefault();

        // clear previous server-side validation state
        $('#categoryNameAr, #categoryNameEn')
            .removeClass('is-invalid');
        $('#addNewCCForm .invalid-feedback').text('');

        if (!this.checkValidity()) {
            this.classList.add('was-validated');
            return;
        }

        const $btn = $(this).find('button[type="submit"]');
        const orig = $btn.html();

        $btn.prop('disabled', true)
            .addClass('disabled')
            .html('<span class="spinner-border spinner-border-sm"></span> Saving...');

        $.ajax({
            url: '/api/Categories/save',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                id: $('#categoryId').val() || undefined,
                nameAr: $('#categoryNameAr').val().trim() || null,
                nameEn: $('#categoryNameEn').val().trim() || null
            }),
            success: (res) => {
                if (res.success) {
                    alert.Success2(res.message);

                    $('#addNewCCModal').modal('hide');
                    window.categoriesPagination.reload();
                } else {
                    alert.Error2(res.message || 'Failed to save');
                    $btn.prop('disabled', false).removeClass('disabled').html(orig);
                }
            },
            error: (xhr) => {
                try {
                    const res = JSON.parse(xhr.responseText);

                    // show ModelState errors like Units page
                    if (res.errors) {
                        Object.entries(res.errors).forEach(([field, messages]) => {
                            const fieldId = 'category' + field; // NameAr -> categoryNameAr
                            const $input = $(`#${fieldId}`);
                            $input.addClass('is-invalid');
                            $input
                                .closest('.form-control-validation')
                                .find('.invalid-feedback')
                                .first()
                                .text((messages && messages[0]) ? messages[0] : '');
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

    function populateForm(category) {
        $('.modal-content .text-center h4').text(resources.editTitle);
        $('#categoryId').val(category?.id || category?.Id);
        $('#categoryNameAr').val(category?.nameAr || category?.NameAr);
        $('#categoryNameEn').val(category?.nameEn || category?.NameEn);
    }

    function resetForm() {
        $('.modal-content .text-center h4').text(resources.addTitle);
        $('#categoryId').val('');
        $('#categoryNameAr').val('');
        $('#categoryNameEn').val('');
        $('#addNewCCForm')[0].classList.remove('was-validated');
        $('#categoryNameAr, #categoryNameEn').removeClass('is-invalid');
        $('#addNewCCForm .invalid-feedback').text('');
        $('#addNewCCForm button[type="submit"]')
            .prop('disabled', false)
            .removeClass('disabled')
            .html(resources.SaveBtn);
    }
});