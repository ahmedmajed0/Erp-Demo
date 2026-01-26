class TaxesPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            searchTerm: ''
        };


        this.dataTable = null;
        this.init();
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


        $('#loadingOverlay').show();

        $.ajax({
            url: '/api/Taxes/search',
            type: 'GET',
            data: criteria,
            success: (response) => {
                let actualData = response;
                let items = [];

                if (response && response.success && response.data) {
                    actualData = response.data;
                    items = response.data.items || response.data.Items || [];
                } else if (response && (response.items || response.Items)) {
                    items = response.items || response.Items || [];
                } else if (Array.isArray(response)) {
                    items = response;
                    actualData = {
                        items: response,
                        Items: response,
                        totalRecords: response.length,
                        TotalRecords: response.length,
                        pageNumber: state.pageNumber,
                        PageNumber: state.pageNumber,
                        pageSize: state.pageSize,
                        PageSize: state.pageSize,
                        totalPages: Math.ceil(response.length / state.pageSize),
                        TotalPages: Math.ceil(response.length / state.pageSize)
                    };
                }

                if (response && response.success) {
                    if (!actualData || (!actualData.items && !actualData.Items)) {
                        actualData = {
                            items: items,
                            Items: items,
                            totalRecords: 0,
                            TotalRecords: 0,
                            pageNumber: state.pageNumber,
                            PageNumber: state.pageNumber,
                            pageSize: state.pageSize,
                            PageSize: state.pageSize,
                            totalPages: 0,
                            TotalPages: 0
                        };
                    }

                    this.renderTable(items);
                    this.renderPagination(actualData);
                    this.updateCounters(actualData);
                    this.updateResultsSummary(actualData);

                    if (this.dataTable) {
                        this.dataTable.clear();
                        this.dataTable.rows.add($('#dataTableBody tr')).draw(false);
                    }
                } else {
                    this.renderTable([]);
                    this.renderPagination({ totalPages: 0, pageNumber: 1, TotalPages: 0, PageNumber: 1 });
                    this.updateCounters({ pageNumber: 1, pageSize: state.pageSize, totalRecords: 0, PageNumber: 1, PageSize: state.pageSize, TotalRecords: 0 });
                    this.updateResultsSummary({ totalRecords: 0, TotalRecords: 0 });
                    if (typeof alert !== 'undefined' && alert.Error2) {
                        alert.Error2(response.message);
                    }
                }
            },
            error: (xhr, status, error) => {
                console.error('Error loading data:', error);
                this.renderTable([]);
                this.renderPagination({ totalPages: 0, pageNumber: 1, TotalPages: 0, PageNumber: 1 });
                this.updateCounters({ pageNumber: 1, pageSize: state.pageSize, totalRecords: 0, PageNumber: 1, PageSize: state.pageSize, TotalRecords: 0 });
                this.updateResultsSummary({ totalRecords: 0, TotalRecords: 0 });
                if (typeof toastr !== 'undefined') {
                    toastr.error('Failed to load taxes. Please try again.');
                } else {
                    alert('Failed to load taxes. Please try again.');
                }
            },
            complete: () => {
                $('#loadingOverlay').hide();
            }
        });
    }


    updateResultsSummary(data) {
        const totalRecords = data.totalRecords || data.TotalRecords || 0;
        $('#resultsSummary').text(` ${totalRecords} `);
    }


    renderTable(items) {
        const $tableBody = $('#dataTableBody');
        $tableBody.empty();

        if (!items || items.length === 0) {
            $tableBody.append(`
                <tr>
                    <td colspan="3" class="text-center py-3">
                        <div class="d-flex flex-column align-items-center">
                            <i class="bx bx-search-alt fs-1 text-muted mb-2"></i>

                            <h5 class="text-muted">No taxes found</h5>
                            <p class="text-muted mb-0">Try adjusting your search or filter</p>
                        </div>
                    </td>
                </tr>
            `);
            return;
        }

        items.forEach((tax) => {
            const actionColumn = `
                <div class="d-flex gap-1 justify-content-center">
                    <button class="btn btn-sm btn-primary edit-tax" data-tax-id="${tax.id}"
                            data-bs-toggle="tooltip" title="Edit">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="btn btn-sm btn-danger delete-tax" data-tax-id="${tax.id}"
                            data-bs-toggle="tooltip" title="Delete">
                        <i class="fas fa-trash"></i>
                    </button>
                </div>
            `;


            $tableBody.append(`
                <tr>
                    <td><strong>${tax.title}</strong></td>
                    <td class="text-center"><span class="badge bg-info">${tax.rate}%</span></td>
                    <td>${actionColumn}</td>
                </tr>
            `);
        });

        $('[data-bs-toggle="tooltip"]').tooltip();
    }


    updateCounters(data) {
        const pageNumber = data.pageNumber || data.PageNumber || 1;
        const pageSize = data.pageSize || data.PageSize || 10;
        const totalRecords = data.totalRecords || data.TotalRecords || 0;

        const startItem = totalRecords === 0 ? 0 : ((pageNumber - 1) * pageSize) + 1;
        const endItem = Math.min(pageNumber * pageSize, totalRecords);

        $('#startItem').text(startItem);
        $('#endItem').text(endItem);
        $('#totalRecords').text(totalRecords);
        $('#pageSizeSelect').val(pageSize);
    }


    renderPagination(data) {
        const $paginationList = $('#paginationList');
        $paginationList.empty();

        const pageNumber = data.pageNumber || data.PageNumber || 1;
        const totalPages = data.totalPages || data.TotalPages || 0;

        if (totalPages <= 1) return;

        // Previous button
        const prevDisabled = pageNumber <= 1 ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item prev ${prevDisabled}">
                <a class="page-link" href="javascript:void(0);" 
                   data-page="${pageNumber - 1}"
                   ${prevDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

        // Page numbers logic
        const maxVisiblePages = 5;
        let startPage = Math.max(1, pageNumber - Math.floor(maxVisiblePages / 2));
        let endPage = Math.min(totalPages, startPage + maxVisiblePages - 1);

        if (endPage - startPage + 1 < maxVisiblePages) {
            startPage = Math.max(1, endPage - maxVisiblePages + 1);
        }

        // First page and ellipsis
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

        // Page numbers
        for (let i = startPage; i <= endPage; i++) {
            const active = i === pageNumber ? 'active' : '';
            $paginationList.append(`
                <li class="page-item ${active}">
                    <a class="page-link" href="javascript:void(0);" data-page="${i}">${i}</a>
                </li>
            `);
        }

        // Last page and ellipsis
        if (endPage < totalPages) {
            if (endPage < totalPages - 1) {
                $paginationList.append(`
                    <li class="page-item disabled">
                        <a class="page-link" href="javascript:void(0);">...</a>
                    </li>
                `);
            }
            $paginationList.append(`
                <li class="page-item">
                    <a class="page-link" href="javascript:void(0);" data-page="${totalPages}">${totalPages}</a>
                </li>
            `);
        }

        // Next button
        const nextDisabled = pageNumber >= totalPages ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item next ${nextDisabled}">
                <a class="page-link" href="javascript:void(0);" 
                   data-page="${pageNumber + 1}"
                   ${nextDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);
    }

    openEditModal(taxId) {
        const self = this;

        // Show loading state
        const saveBtn = $('button[type="submit"]', '#addNewTaxForm');
        const originalBtnText = saveBtn.html();
        saveBtn.prop('disabled', true);
        saveBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Loading...');

        // Fetch tax data
        $.get(`/api/Taxes/${taxId}`)
            .done(function (response) {
                if (response.success) {
                    const tax = response.data;
                    $('.modal-content .text-center h4').text(resources.editTitle);
                    $('#taxId').val(tax.id);
                    $('#taxNameAr').val(tax.nameAr);
                    $('#taxNameEn').val(tax.nameEn);
                    $('#taxRate').val(tax.rate);
                    $('#addNewTaxModal').modal('show');
                } else {
                    alert.Error2(response.message || 'Failed to load tax data');
                }
            })
            .fail(function (xhr) {
                let errorMessage = 'Failed to load tax data';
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
        // Set modal title
        $('.modal-content .text-center h4').text(resources.addTitle);

        // Clear form
        $('#taxId').val('');
        $('#taxNameAr').val('');
        $('#taxNameEn').val('');
        $('#taxRate').val('');
        $('#addNewTaxForm')[0].classList.remove('was-validated');

        // Reset validation state
        $('#taxNameAr').removeClass('is-invalid');
        $('#taxNameEn').removeClass('is-invalid');
        $('#taxRate').removeClass('is-invalid');

        // Reset submit button
        const submitBtn = $('#addNewTaxForm').find('button[type="submit"]');
        submitBtn.prop('disabled', false);
        submitBtn.removeClass('disabled');
        submitBtn.html(resources.SaveBtn);
    }

    handleAddTaxForm() {
        const self = this;

        $('#addNewTaxForm').on('submit', function (e) {
            e.preventDefault();

            // Validate form
            const form = this;
            if (!form.checkValidity()) {
                form.classList.add('was-validated');
                return;
            }

            // Additional validation for tax rate
            const rate = parseFloat($('#taxRate').val());
            if (isNaN(rate) || rate < 0 || rate > 100) {
                $('#taxRate').addClass('is-invalid');
                $('#taxRate').next('.invalid-feedback').text('Tax rate must be between 0 and 100');
                return;
            }

            // Prepare tax data
            const taxId = $('#taxId').val();
            const taxData = {
                id: taxId || undefined,
                nameAr: $('#taxNameAr').val().trim(),
                nameEn: $('#taxNameEn').val().trim(),
                rate: rate
            };

            // Show loading state
            const submitBtn = $(this).find('button[type="submit"]');
            const originalBtnText = submitBtn.html();
            submitBtn.prop('disabled', true).addClass('disabled');
            submitBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Saving...');

            // Call API
            $.ajax({
                url: '/api/Taxes/save',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(taxData),
                success: function (response) {
                    if (response.success) {
                        alert.Success2(response.message);
                        $('#addNewTaxModal').modal('hide');
                        self.resetAddModal();
                        self.loadData(self.currentState);
                    } else {
                        alert.Error2(response.message || 'Failed to save tax');
                        submitBtn.prop('disabled', false).removeClass('disabled').html(originalBtnText);
                    }
                },
                error: function (xhr) {
                    let errorMessage = 'Failed to save tax';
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

        // Reset form when add button is clicked
        $('.btn-success[data-bs-target="#addNewTaxModal"]').on('click', function () {
            self.resetAddModal();
        });

        // Reset form when modal is closed
        $('#addNewTaxModal').on('hidden.bs.modal', function () {
            const submitBtn = $('#addNewTaxForm').find('button[type="submit"]');
            submitBtn.prop('disabled', false).removeClass('disabled');
            submitBtn.html('@ActionsResources.Save');
            self.resetAddModal();
        });
    }

    handleDelete(taxId) {
        const self = this;

        alert.DeleteConfirmation(function (result) {
            if (result) {
                // Show loading state
                const deleteBtn = $(`button.delete-tax[data-tax-id="${taxId}"]`);
                const originalBtnText = deleteBtn.html();
                deleteBtn.prop('disabled', true);
                deleteBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>');

                // Call delete API
                $.ajax({
                    url: '/api/Taxes/delete',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(taxId),
                    success: function (response) {
                        if (response.success) {
                            alert.Success2(response.message);
                            self.loadData(self.currentState);
                        } else {
                            alert.Error2(response.message || 'Failed to delete tax');
                        }
                    },
                    error: function (xhr) {
                        let errorMessage = 'Failed to delete tax';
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
        this.handleAddTaxForm();

        // Initialize DataTable AFTER first data load
        setTimeout(() => {
            this.initializeDataTable();
        }, 100);

        // Search form submission
        $('#searchForm').on('submit', (e) => {
            e.preventDefault();
            this.handleSearch();
        });

        // Delete button handler
        $(document).on('click', '.delete-tax', (e) => {
            e.preventDefault();
            const taxId = $(e.currentTarget).data('tax-id');
            this.handleDelete(taxId);
        });

        // Page size change
        $('#pageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = $(e.target).val();
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });

        // Edit button handler
        $(document).on('click', '.edit-tax', (e) => {
            e.preventDefault();
            const taxId = $(e.currentTarget).data('tax-id');
            this.openEditModal(taxId);
        });
    }

    initializeDataTable() {
        this.dataTable = $('#taxesTable').DataTable({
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
                    title: 'Taxes Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `Taxes_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Taxes Report',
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
}

// Initialize when DOM is ready
$(document).ready(() => {
    const pagination = new TaxesPagination();

    // Delegate pagination clicks
    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber)) {
            pagination.currentState.pageNumber = pageNumber;
            pagination.loadData(pagination.currentState);
        }
    });
});