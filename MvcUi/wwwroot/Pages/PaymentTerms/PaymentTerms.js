class PaymentTermsPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            searchTerm: ''
        };

        this.dataTable = null;
        this.init();
    }

    openEditModal(paymentTermId) {
        const self = this;

        const saveBtn = $('button[type="submit"]', '#addNewPaymentTermForm');
        const originalBtnText = saveBtn.html();
        saveBtn.prop('disabled', true);
        saveBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Loading...');

        $.get(`/api/PaymentTerms/${paymentTermId}`)
            .done(function (response) {
                if (response.success) {
                    const paymentTerm = response.data;
                    $('.modal-content .text-center h4').text(resources.editTitle);
                    $('#paymentTermId').val(paymentTerm.id);
                    $('#paymentTermNameAr').val(paymentTerm.nameAr);
                    $('#paymentTermNameEn').val(paymentTerm.nameEn);
                    $('#dueAfterDays').val(paymentTerm.dueAfterDays);
                    $('#paymentTermDescription').val(paymentTerm.description || '');
                    $('#isDefault').prop('checked', !!paymentTerm.isDefault);
                    $('#addNewPaymentTermModal').modal('show');
                } else {
                    alert.Error2(response.message || 'Failed to load payment term data');
                }
            })
            .fail(function (xhr) {
                let errorMessage = 'Failed to load payment term data';
                if (xhr.responseText) {
                    try {
                        const response = JSON.parse(xhr.responseText);
                        errorMessage = response.message || errorMessage;
                    } catch (e) {
                        errorMessage = xhr.responseText;
                    }
                }
                alert.Error2(errorMessage);
            })
            .always(function () {
                saveBtn.prop('disabled', false);
                saveBtn.html(originalBtnText);
            });
    }

    resetAddModal() {
        $('.modal-content .text-center h4').text(resources.addTitle);

        $('#paymentTermId').val('');
        $('#paymentTermNameAr').val('');
        $('#paymentTermNameEn').val('');
        $('#dueAfterDays').val('');
        $('#paymentTermDescription').val('');
        $('#isDefault').prop('checked', false);
        $('#addNewPaymentTermForm')[0].classList.remove('was-validated');

        $('#paymentTermNameAr').removeClass('is-invalid');
        $('#paymentTermNameEn').removeClass('is-invalid');
        $('#dueAfterDays').removeClass('is-invalid');

        const submitBtn = $('#addNewPaymentTermForm').find('button[type="submit"]');
        submitBtn.prop('disabled', false);
        submitBtn.removeClass('disabled');
        submitBtn.html(resources.SaveBtn);
    }

    handleAddPaymentTermForm() {
        const self = this;

        $('#addNewPaymentTermForm').on('submit', function (e) {
            e.preventDefault();

            const form = this;
            if (!form.checkValidity()) {
                form.classList.add('was-validated');
                return;
            }

            const dueAfterDays = parseInt($('#dueAfterDays').val(), 10);
            if (isNaN(dueAfterDays) || dueAfterDays < 0) {
                $('#dueAfterDays').addClass('is-invalid');
                return;
            }

            const paymentTermId = $('#paymentTermId').val();
            const paymentTermData = {
                id: paymentTermId || undefined,
                nameAr: $('#paymentTermNameAr').val().trim(),
                nameEn: $('#paymentTermNameEn').val().trim(),
                dueAfterDays: dueAfterDays,
                description: ($('#paymentTermDescription').val() || '').trim() || null,
                isDefault: $('#isDefault').is(':checked')
            };

            const submitBtn = $(this).find('button[type="submit"]');
            const originalBtnText = submitBtn.html();
            submitBtn.prop('disabled', true).addClass('disabled');
            submitBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Saving...');

            $.ajax({
                url: '/api/PaymentTerms/save',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(paymentTermData),
                success: function (response) {
                    if (response.success) {
                        alert.Success2(response.message);
                        $('#addNewPaymentTermModal').modal('hide');
                        self.resetAddModal();
                        self.loadData(self.currentState);
                    } else {
                        alert.Error2(response.message || 'Failed to save payment term');
                        submitBtn.prop('disabled', false).removeClass('disabled').html(originalBtnText);
                    }
                },
                error: function (xhr) {
                    let errorMessage = 'Failed to save payment term';
                    if (xhr.responseText) {
                        try {
                            const response = JSON.parse(xhr.responseText);
                            errorMessage = response.message || errorMessage;
                        } catch (e) {
                            errorMessage = xhr.responseText;
                        }
                    }
                    alert.Error2(errorMessage);
                    submitBtn.prop('disabled', false).removeClass('disabled').html(originalBtnText);
                }
            });
        });

        $('.btn-success[data-bs-target="#addNewPaymentTermModal"]').on('click', function () {
            self.resetAddModal();
        });

        $('#addNewPaymentTermModal').on('hidden.bs.modal', function () {
            const submitBtn = $('#addNewPaymentTermForm').find('button[type="submit"]');
            submitBtn.prop('disabled', false).removeClass('disabled');
            submitBtn.html('@ActionsResources.Save');
            self.resetAddModal();
        });
    }

    handleDelete(paymentTermId) {
        const self = this;

        alert.DeleteConfirmation(function (result) {
            if (result) {
                const deleteBtn = $(`button.delete-payment-term[data-payment-term-id="${paymentTermId}"]`);
                const originalBtnText = deleteBtn.html();
                deleteBtn.prop('disabled', true);
                deleteBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>');

                $.ajax({
                    url: '/api/PaymentTerms/delete',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(paymentTermId),
                    success: function (response) {
                        if (response.success) {
                            alert.Success2(response.message);
                            self.loadData(self.currentState);
                        } else {
                            alert.Error2(response.message || 'Failed to delete payment term');
                        }
                    },
                    error: function (xhr) {
                        let errorMessage = 'Failed to delete payment term';
                        if (xhr.responseText) {
                            try {
                                const response = JSON.parse(xhr.responseText);
                                errorMessage = response.message || errorMessage;
                            } catch (e) {
                                errorMessage = xhr.responseText;
                            }
                        }
                        alert.Error2(errorMessage);
                    },
                    complete: function () {
                        deleteBtn.prop('disabled', false).html(originalBtnText);
                    }
                });
            }
        });
    }

    init() {
        this.loadData(this.currentState);
        this.handleAddPaymentTermForm();

        setTimeout(() => {
            this.initializeDataTable();
        }, 100);

        $('#searchForm').on('submit', (e) => {
            e.preventDefault();
            this.handleSearch();
        });

        $(document).on('click', '.delete-payment-term', (e) => {
            e.preventDefault();
            const paymentTermId = $(e.currentTarget).data('payment-term-id');
            this.handleDelete(paymentTermId);
        });

        $('#pageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = $(e.target).val();
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });

        $(document).on('click', '.edit-payment-term', (e) => {
            e.preventDefault();
            const paymentTermId = $(e.currentTarget).data('payment-term-id');
            this.openEditModal(paymentTermId);
        });
    }

    initializeDataTable() {
        this.dataTable = $('#paymentTermsTable').DataTable({
            paging: false,
            searching: false,
            info: false,
            ordering: true,
            processing: false,
            serverSide: false,
            retrieve: true,
            destroy: true,

            columnDefs: [
                {
                    targets: 0,
                    orderable: true,
                    className: 'text-start'
                },
                {
                    targets: 1,
                    orderable: true,
                    className: 'text-center'
                },
                {
                    targets: 2,
                    orderable: true,
                    className: 'text-center'
                },
                {
                    targets: 3,
                    orderable: false,
                    className: 'text-center no-sort'
                }
            ],

            order: [[0, 'asc']],

            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel',
                    text: '<i class="fas fa-file-excel me-2"></i>Excel',
                    className: 'dropdown-item',
                    title: 'Payment Terms Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `PaymentTerms_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Payment Terms Report',
                    exportOptions: {
                        columns: ':not(:last-child)'
                    },
                    customize: function (win) {
                        $(win.document.body).css('font-size', '12pt');
                        $(win.document.body).find('table').addClass('compact').css('font-size', 'inherit');
                        $(win.document.body).prepend(
                            '<div style="text-align: right; margin-bottom: 20px; font-size: 10pt; color: #666;">' +
                            'Printed on: ' + new Date().toLocaleDateString() +
                            '</div>'
                        );
                    }
                }
            ],

            initComplete: function () {
                $('.dt-buttons button').each(function () {
                    const $button = $(this);
                    const $listItem = $('<li></li>');
                    $button.removeClass('btn btn-outline-success btn-sm btn-outline-primary btn-sm')
                        .addClass('dropdown-item');
                    $listItem.append($button);
                    $('#exportButtons').append($listItem);
                });
                $('.dt-buttons').hide();
            }
        });
    }

    handleSearch() {
        this.currentState.searchTerm = $('#searchInput').val().trim();
        this.currentState.pageNumber = 1;
        this.loadData(this.currentState);
    }

    loadData(state) {
        const criteria = {
            pageNumber: state.pageNumber,
            pageSize: state.pageSize,
            searchTerm: state.searchTerm
        };

        $.ajax({
            url: '/api/PaymentTerms/search',
            type: 'GET',
            data: criteria,
            success: (response) => {
                if (response.success) {
                    this.renderTable(response.data.items);
                    this.renderPagination(response.data);
                    this.updateCounters(response.data);

                    if (this.dataTable) {
                        this.dataTable.clear();
                        this.dataTable.rows.add($('#dataTableBody tr')).draw(false);
                    }
                } else {
                    this.renderTable([]);
                    if (typeof alert !== 'undefined' && alert.Error2) {
                        alert.Error2(response.message);
                    }
                }
            },
            error: (xhr, status, error) => {
                console.error('Error loading data:', error);
                if (typeof toastr !== 'undefined') {
                    toastr.error('Failed to load payment terms. Please try again.');
                } else {
                    alert('Failed to load payment terms. Please try again.');
                }
            }
        });
    }

    renderTable(items) {
        const $tableBody = $('#dataTableBody');
        $tableBody.empty();

        if (items.length === 0) {
            $tableBody.append(`
                <tr>
                    <td colspan="4" class="text-center py-3">
                        <div class="d-flex flex-column align-items-center">
                            <i class="bx bx-search-alt fs-1 text-muted mb-2"></i>
                            <h5 class="text-muted">No payment terms found</h5>
                            <p class="text-muted mb-0">Try adjusting your search or filter</p>
                        </div>
                    </td>
                </tr>
            `);
            return;
        }

        items.forEach((paymentTerm) => {
            let actionColumn = `
                <div class="d-flex gap-2 justify-content-center">
                    <button class="btn-action btn-edit edit-payment-term" data-payment-term-id="${paymentTerm.id}">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="btn-action btn-delete delete-payment-term" data-payment-term-id="${paymentTerm.id}">
                        <i class="fas fa-trash"></i>
                    </button>
                </div>
            `;

            const defaultBadge = paymentTerm.isDefault
                ? '<span class="badge bg-success">Yes</span>'
                : '<span class="badge bg-secondary">No</span>';

            $tableBody.append(`
                <tr>
                    <td><strong>${paymentTerm.nameAr || paymentTerm.nameEn || ''}</strong></td>
                    <td class="text-center"><span class="badge bg-info">${paymentTerm.dueAfterDays}</span></td>
                    <td class="text-center">${defaultBadge}</td>
                    <td>${actionColumn}</td>
                </tr>
            `);
        });
    }

    updateCounters(data) {
        const startItem = ((data.pageNumber - 1) * data.pageSize) + 1;
        const endItem = Math.min(data.pageNumber * data.pageSize, data.totalRecords);

        $('#startItem').text(startItem);
        $('#endItem').text(endItem);
        $('#totalRecords').text(data.totalRecords);
        $('#pageSizeSelect').val(data.pageSize);
    }

    renderPagination(data) {
        const $paginationList = $('#paginationList');
        $paginationList.empty();

        if (data.totalPages <= 1) return;

        const prevDisabled = data.pageNumber <= 1 ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item prev ${prevDisabled}">
                <a class="page-link" href="javascript:void(0);" 
                   data-page="${data.pageNumber - 1}"
                   ${prevDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

        const maxVisiblePages = 5;
        let startPage = Math.max(1, data.pageNumber - Math.floor(maxVisiblePages / 2));
        let endPage = Math.min(data.totalPages, startPage + maxVisiblePages - 1);

        if (endPage - startPage + 1 < maxVisiblePages) {
            startPage = Math.max(1, endPage - maxVisiblePages + 1);
        }

        if (startPage > 1) {
            $paginationList.append(`
                <li class="page-item">
                    <a class="page-link" href="javascript:void(0);" data-page="1">1</a>
                </li>
            `);
            if (startPage > 2) {
                $paginationList.append(`
                    <li class="page-item disabled">
                        <a class="page-link" href="javascript:void(0);">...</a>
                    </li>
                `);
            }
        }

        for (let i = startPage; i <= endPage; i++) {
            const active = i === data.pageNumber ? 'active' : '';
            $paginationList.append(`
                <li class="page-item ${active}">
                    <a class="page-link" href="javascript:void(0);" data-page="${i}">${i}</a>
                </li>
            `);
        }

        if (endPage < data.totalPages) {
            if (endPage < data.totalPages - 1) {
                $paginationList.append(`
                    <li class="page-item disabled">
                        <a class="page-link" href="javascript:void(0);">...</a>
                    </li>
                `);
            }
            $paginationList.append(`
                <li class="page-item">
                    <a class="page-link" href="javascript:void(0);" data-page="${data.totalPages}">${data.totalPages}</a>
                </li>
            `);
        }

        const nextDisabled = data.pageNumber >= data.totalPages ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item next ${nextDisabled}">
                <a class="page-link" href="javascript:void(0);" 
                   data-page="${data.pageNumber + 1}"
                   ${nextDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);
    }
}

$(document).ready(() => {
    const pagination = new PaymentTermsPagination();

    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber)) {
            pagination.currentState.pageNumber = pageNumber;
            pagination.loadData(pagination.currentState);
        }
    });
});
