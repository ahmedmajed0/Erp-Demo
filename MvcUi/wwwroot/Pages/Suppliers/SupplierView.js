// Supplier Purchase Invoices Tab Class
class SupplierPurchaseInvoicesPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            supplierId: window.SUPPLIER_ID || null,
            status: null,
            paymentStatus: null,
            referenceCode: null,
            startDate: null,
            endDate: null
        };

        this.dataTable = null;
        this.init();
    }

    async init() {
        console.log('Initializing SupplierPurchaseInvoicesPagination...');
        this.initializeDatePickers();
        this.loadData(this.currentState);
        this.setupEventListeners();
        this.initializeTooltips();

        setTimeout(() => {
            this.initializeDataTable();
        }, 100);
    }

    initializeDatePickers() {
        if (typeof flatpickr !== 'undefined') {
            flatpickr('#purchaseInvoicesDateFromFilter', {
                dateFormat: 'Y-m-d',
                allowInput: true,
                onChange: (selectedDates, dateStr) => {
                    this.currentState.startDate = dateStr || null;
                }
            });

            flatpickr('#purchaseInvoicesDateToFilter', {
                dateFormat: 'Y-m-d',
                allowInput: true,
                onChange: (selectedDates, dateStr) => {
                    this.currentState.endDate = dateStr || null;
                }
            });
        }
    }

    initializeTooltips() {
        $('[data-bs-toggle="tooltip"]').tooltip();
    }

    initializeDataTable() {
        this.dataTable = $('#purchaseInvoicesTable').DataTable({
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
                    targets: [0, 1, 2, 3, 4, 5],
                    orderable: true,
                    className: 'text-center'
                },
                {
                    targets: 6,
                    orderable: false,
                    className: 'text-center no-sort'
                }
            ],
            order: [[0, 'desc']],
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel',
                    text: '<i class="fas fa-file-excel me-2"></i>Excel',
                    className: 'dropdown-item',
                    title: 'Supplier Purchase Invoices Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `SupplierPurchaseInvoices_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Supplier Purchase Invoices Report',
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
                    $('#purchaseInvoicesExportButtons').append($listItem);
                });

                $('.dt-buttons').hide();
            }
        });
    }

    setupEventListeners() {
        $('#purchaseInvoicesPageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = parseInt($(e.target).val());
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });

        $('#purchaseInvoicesStatusFilter, #purchaseInvoicesReferenceCodeFilter, #purchaseInvoicesDateFromFilter, #purchaseInvoicesDateToFilter').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });
    }

    handleSearch() {
        const status = $('#purchaseInvoicesStatusFilter').val();
        const referenceCode = $('#purchaseInvoicesReferenceCodeFilter').val();
        const dateFromValue = $('#purchaseInvoicesDateFromFilter').val();
        const dateToValue = $('#purchaseInvoicesDateToFilter').val();

        // Parse status filter values
        let statusFilter = null;
        let paymentStatusFilter = null;

        if (status) {
            if (status.startsWith('payment:')) {
                paymentStatusFilter = status.replace('payment:', '');
            } else if (status.startsWith('purchase:')) {
                statusFilter = status.replace('purchase:', '');
            }
        }

        this.currentState = {
            ...this.currentState,
            status: statusFilter || null,
            paymentStatus: paymentStatusFilter || null,
            referenceCode: referenceCode || null,
            startDate: dateFromValue || null,
            endDate: dateToValue || null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    clearFilters() {
        $('#purchaseInvoicesStatusFilter').val('');
        $('#purchaseInvoicesPaymentStatusFilter').val('');
        $('#purchaseInvoicesReferenceCodeFilter').val('');
        $('#purchaseInvoicesDateFromFilter').val('');
        $('#purchaseInvoicesDateToFilter').val('');

        this.currentState = {
            ...this.currentState,
            status: null,
            paymentStatus: null,
            referenceCode: null,
            startDate: null,
            endDate: null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    loadData(state) {
        if (!state.supplierId) {
            console.error('Supplier ID is required');
            return;
        }

        const criteria = {
            supplierId: state.supplierId,
            pageNumber: state.pageNumber,
            pageSize: state.pageSize,
            status: state.status,
            paymentStatus: state.paymentStatus,
            referenceCode: state.referenceCode,
            startDate: state.startDate,
            endDate: state.endDate
        };

        Object.keys(criteria).forEach(key => {
            if (criteria[key] === null || criteria[key] === '') {
                delete criteria[key];
            }
        });

        console.log('Supplier purchase invoices search criteria:', criteria);

        $('#purchaseInvoicesLoadingOverlay').show();

        $.ajax({
            url: '/api/PurchaseInvoices/search-by-supplierId',
            type: 'GET',
            data: criteria,
            success: (response) => {
                let actualData = response;
                let items = [];

                if (response.success && response.data) {
                    actualData = response.data;
                    items = response.data.items || response.data.Items || [];
                } else if (response.Items) {
                    items = response.Items;
                } else if (response.items) {
                    items = response.items;
                } else if (Array.isArray(response)) {
                    items = response;
                    actualData = {
                        Items: response,
                        TotalRecords: response.length,
                        PageNumber: state.pageNumber,
                        PageSize: state.pageSize,
                        TotalPages: Math.ceil(response.length / state.pageSize)
                    };
                }

                this.renderTable(items);
                this.renderPagination(actualData);
                this.updateCounters(actualData);

                if (this.dataTable) {
                    try {
                        this.dataTable.clear();
                        const rows = $('#purchaseInvoicesTableBody tr');
                        if (rows.length > 0) {
                            this.dataTable.rows.add(rows).draw(false);
                        } else {
                            this.dataTable.draw(false);
                        }
                    } catch (e) {
                        console.log('DataTable update skipped:', e);
                    }
                }
            },
            error: (xhr, status, error) => {
                console.error('Error loading supplier purchase invoices:', error);
                let errorMessage = 'Failed to load supplier purchase invoices';

                if (xhr.responseJSON) {
                    errorMessage = xhr.responseJSON.message || xhr.responseJSON.Message || errorMessage;
                } else if (xhr.responseText) {
                    try {
                        const errorResponse = JSON.parse(xhr.responseText);
                        errorMessage = errorResponse.message || errorResponse.Message || errorMessage;
                    } catch (e) {
                        errorMessage = xhr.responseText;
                    }
                }

                this.renderTable([]);
                this.renderPagination({ TotalPages: 0, PageNumber: 1 });
                this.updateCounters({
                    TotalRecords: 0,
                    PageNumber: 1,
                    PageSize: state.pageSize
                });

                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(errorMessage);
                } else {
                    console.error(errorMessage);
                }
            },
            complete: () => {
                $('#purchaseInvoicesLoadingOverlay').hide();
            }
        });
    }

    renderTable(items) {
        const $tableBody = $('#purchaseInvoicesTableBody');
        $tableBody.empty();

        if (!items || items.length === 0) {
            $tableBody.append(`
            <tr>
                <td colspan="7" class="text-center py-4">
                    <div class="d-flex flex-column align-items-center text-muted">
                        <i class="bx bx-search-alt fs-1 mb-2"></i>
                        <h5>No supplier purchase invoices found</h5>
                        <p class="mb-0">Try adjusting your search or filter</p>
                    </div>
                </td>
            </tr>
        `);
            return;
        }

        items.forEach((pi) => {
            const id = pi.Id || pi.id;
            const referenceCode = pi.ReferenceCode || pi.referenceCode || '-';

            const invoiceDate = pi.InvoiceDate || pi.invoiceDate;
            const formattedInvoiceDate = invoiceDate ? new Date(invoiceDate).toLocaleDateString() : '-';

            const dueDate = pi.DueDate || pi.dueDate;
            const formattedDueDate = dueDate ? new Date(dueDate).toLocaleDateString() : '-';

            const netTotal = (pi.NetTotal != null ? pi.NetTotal : pi.netTotal);
            const netTotalText = (netTotal != null) ? Number(netTotal).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';

            const remainingAmount = (pi.RemainingAmount != null ? pi.RemainingAmount : pi.remainingAmount);
            const remainingAmountText = (remainingAmount != null) ? Number(remainingAmount).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';

            const status = pi.Status !== undefined ? pi.Status : pi.status;
            const statusText = pi.StatusText || pi.statusText || this.getStatusText(status);

            let statusClass = '';
            switch (status) {
                case 1:
                    statusClass = 'badge bg-label-warning rounded-pill';
                    break;
                case 2:
                    statusClass = 'badge bg-label-success rounded-pill';
                    break;
                case 3:
                    statusClass = 'badge bg-label-danger rounded-pill';
                    break;
                default:
                    statusClass = 'badge bg-label-secondary rounded-pill';
                    break;
            }

            const viewButton = `
                        <a class="btn btn-sm btn-info view-product" href="/Dashboard/PurchaseInvoices/View?id=${id}"
                           data-bs-toggle="tooltip" title="View">
                            <i class="fas fa-eye"></i>
                        </a>
        `;

            const row = `
            <tr>
                <td class="text-center" dir="ltr">${referenceCode}</td>
                <td class="text-center">${formattedInvoiceDate}</td>
                <td class="text-center">${formattedDueDate}</td>
                <td class="text-center" dir="ltr">${netTotalText}</td>
                <td class="text-center" dir="ltr">${remainingAmountText}</td>
                <td class="text-center">
                    <span class="${statusClass}" data-bs-toggle="tooltip" title="${statusText}">${statusText}</span>
                </td>
                <td class="text-center">
                    <div class="d-flex gap-1 justify-content-center">
                        ${viewButton}
                    </div>
                </td>
            </tr>
        `;

            $tableBody.append(row);
        });

        this.initializeTooltips();
    }

    getStatusText(status) {
        switch (status) {
            case 1:
                return 'Draft';
            case 2:
                return 'Approved';
            case 3:
                return 'Cancelled';
            default:
                return status != null ? String(status) : '-';
        }
    }

    updateCounters(data) {
        const pageNumber = data.PageNumber || data.pageNumber || 1;
        const pageSize = data.PageSize || data.pageSize || 10;
        const totalRecords = data.TotalRecords || data.totalRecords || 0;

        const startItem = totalRecords === 0 ? 0 : ((pageNumber - 1) * pageSize) + 1;
        const endItem = Math.min(pageNumber * pageSize, totalRecords);

        $('#purchaseInvoicesStartItem').text(startItem);
        $('#purchaseInvoicesEndItem').text(endItem);
        $('#purchaseInvoicesTotalRecords').text(totalRecords.toLocaleString());
        $('#purchaseInvoicesPageSizeSelect').val(pageSize);
    }

    renderPagination(data) {
        const $paginationList = $('#purchaseInvoicesPaginationList');
        $paginationList.empty();

        if (!data) {
            return;
        }

        const pageNumber = data.PageNumber || data.pageNumber || 1;
        const totalPages = data.TotalPages || data.totalPages || 0;

        if (totalPages <= 1) {
            return;
        }

        const prevDisabled = pageNumber <= 1 ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item prev ${prevDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber - 1}"
                   ${prevDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

        const maxVisiblePages = 5;
        let startPage = Math.max(1, pageNumber - Math.floor(maxVisiblePages / 2));
        let endPage = Math.min(totalPages, startPage + maxVisiblePages - 1);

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
            const active = i === pageNumber ? 'active' : '';
            $paginationList.append(`
                <li class="page-item ${active}">
                    <a class="page-link" href="javascript:void(0);" data-page="${i}">${i}</a>
                </li>
            `);
        }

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

        const nextDisabled = pageNumber >= totalPages ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item next ${nextDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber + 1}"
                   ${nextDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);
    }
}

// Initialize supplier purchase invoices pagination
let supplierPurchaseInvoicesPagination;

$(document).ready(() => {
    supplierPurchaseInvoicesPagination = new SupplierPurchaseInvoicesPagination();

    // Pagination event listeners for purchase invoices
    $(document).on('click', '#purchaseInvoicesPaginationList .page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber) && supplierPurchaseInvoicesPagination) {
            supplierPurchaseInvoicesPagination.currentState.pageNumber = pageNumber;
            supplierPurchaseInvoicesPagination.loadData(supplierPurchaseInvoicesPagination.currentState);
        }
    });
});

// Global functions for purchase invoices tab
function handlePurchaseInvoicesSearch() {
    if (supplierPurchaseInvoicesPagination) {
        supplierPurchaseInvoicesPagination.handleSearch();
    }
}

function clearPurchaseInvoicesFilters() {
    if (supplierPurchaseInvoicesPagination) {
        supplierPurchaseInvoicesPagination.clearFilters();
    }
}

// Supplier Purchase Returns Tab Class
class SupplierPurchaseReturnsPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            supplierId: window.SUPPLIER_ID || null,
            status: null,
            referenceCode: null,
            startDate: null,
            endDate: null
        };

        this.dataTable = null;
        this.init();
    }

    async init() {
        console.log('Initializing SupplierPurchaseReturnsPagination...');
        this.initializeDatePickers();
        this.loadData(this.currentState);
        this.setupEventListeners();
        this.initializeTooltips();

        setTimeout(() => {
            this.initializeDataTable();
        }, 100);
    }

    initializeDatePickers() {
        if (typeof flatpickr !== 'undefined') {
            flatpickr('#purchaseReturnsDateFromFilter', {
                dateFormat: 'Y-m-d',
                allowInput: true,
                onChange: (selectedDates, dateStr) => {
                    this.currentState.startDate = dateStr || null;
                }
            });

            flatpickr('#purchaseReturnsDateToFilter', {
                dateFormat: 'Y-m-d',
                allowInput: true,
                onChange: (selectedDates, dateStr) => {
                    this.currentState.endDate = dateStr || null;
                }
            });
        }
    }

    initializeTooltips() {
        $('[data-bs-toggle="tooltip"]').tooltip();
    }

    initializeDataTable() {
        this.dataTable = $('#purchaseReturnsTable').DataTable({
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
                    targets: [0, 1, 2, 3],
                    orderable: true,
                    className: 'text-center'
                },
                {
                    targets: 4,
                    orderable: false,
                    className: 'text-center no-sort'
                }
            ],
            order: [[0, 'desc']],
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel',
                    text: '<i class="fas fa-file-excel me-2"></i>Excel',
                    className: 'dropdown-item',
                    title: 'Supplier Purchase Returns Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `SupplierPurchaseReturns_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Supplier Purchase Returns Report',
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
                    $('#purchaseReturnsExportButtons').append($listItem);
                });

                $('.dt-buttons').hide();
            }
        });
    }

    setupEventListeners() {
        $('#purchaseReturnsPageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = parseInt($(e.target).val());
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });

        $('#purchaseReturnsStatusFilter, #purchaseReturnsReferenceCodeFilter, #purchaseReturnsDateFromFilter, #purchaseReturnsDateToFilter').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });
    }

    handleSearch() {
        const status = $('#purchaseReturnsStatusFilter').val();
        const referenceCode = $('#purchaseReturnsReferenceCodeFilter').val();
        const dateFromValue = $('#purchaseReturnsDateFromFilter').val();
        const dateToValue = $('#purchaseReturnsDateToFilter').val();

        // Parse status filter values
        let statusFilter = null;

        if (status) {
            if (status.startsWith('purchase:')) {
                statusFilter = status.replace('purchase:', '');
            }
        }

        this.currentState = {
            ...this.currentState,
            status: statusFilter || null,
            referenceCode: referenceCode || null,
            startDate: dateFromValue || null,
            endDate: dateToValue || null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    clearFilters() {
        $('#purchaseReturnsStatusFilter').val('');
        $('#purchaseReturnsReferenceCodeFilter').val('');
        $('#purchaseReturnsDateFromFilter').val('');
        $('#purchaseReturnsDateToFilter').val('');

        this.currentState = {
            ...this.currentState,
            status: null,
            referenceCode: null,
            startDate: null,
            endDate: null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    loadData(state) {
        if (!state.supplierId) {
            console.error('Supplier ID is required');
            return;
        }

        const criteria = {
            supplierId: state.supplierId,
            pageNumber: state.pageNumber,
            pageSize: state.pageSize,
            status: state.status,
            referenceCode: state.referenceCode,
            startDate: state.startDate,
            endDate: state.endDate
        };

        Object.keys(criteria).forEach(key => {
            if (criteria[key] === null || criteria[key] === '') {
                delete criteria[key];
            }
        });

        console.log('Supplier purchase returns search criteria:', criteria);

        $('#purchaseReturnsLoadingOverlay').show();

        $.ajax({
            url: '/api/PurchaseReturns/search-by-supplierId',
            type: 'GET',
            data: criteria,
            success: (response) => {
                let actualData = response;
                let items = [];

                if (response.success && response.data) {
                    actualData = response.data;
                    items = response.data.items || response.data.Items || [];
                } else if (response.Items) {
                    items = response.Items;
                } else if (response.items) {
                    items = response.items;
                } else if (Array.isArray(response)) {
                    items = response;
                    actualData = {
                        Items: response,
                        TotalRecords: response.length,
                        PageNumber: state.pageNumber,
                        PageSize: state.pageSize,
                        TotalPages: Math.ceil(response.length / state.pageSize)
                    };
                }

                this.renderTable(items);
                this.renderPagination(actualData);
                this.updateCounters(actualData);

                if (this.dataTable) {
                    try {
                        this.dataTable.clear();
                        const rows = $('#purchaseReturnsTableBody tr');
                        if (rows.length > 0) {
                            this.dataTable.rows.add(rows).draw(false);
                        } else {
                            this.dataTable.draw(false);
                        }
                    } catch (e) {
                        console.log('DataTable update skipped:', e);
                    }
                }
            },
            error: (xhr, status, error) => {
                console.error('Error loading supplier purchase returns:', error);
                let errorMessage = 'Failed to load supplier purchase returns';

                if (xhr.responseJSON) {
                    errorMessage = xhr.responseJSON.message || xhr.responseJSON.Message || errorMessage;
                } else if (xhr.responseText) {
                    try {
                        const errorResponse = JSON.parse(xhr.responseText);
                        errorMessage = errorResponse.message || errorResponse.Message || errorMessage;
                    } catch (e) {
                        errorMessage = xhr.responseText;
                    }
                }

                this.renderTable([]);
                this.renderPagination({ TotalPages: 0, PageNumber: 1 });
                this.updateCounters({
                    TotalRecords: 0,
                    PageNumber: 1,
                    PageSize: state.pageSize
                });

                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(errorMessage);
                } else {
                    console.error(errorMessage);
                }
            },
            complete: () => {
                $('#purchaseReturnsLoadingOverlay').hide();
            }
        });
    }

    renderTable(items) {
        const $tableBody = $('#purchaseReturnsTableBody');
        $tableBody.empty();

        if (!items || items.length === 0) {
            $tableBody.append(`
            <tr>
                <td colspan="5" class="text-center py-4">
                    <div class="d-flex flex-column align-items-center text-muted">
                        <i class="bx bx-search-alt fs-1 mb-2"></i>
                        <h5>No supplier purchase returns found</h5>
                        <p class="mb-0">Try adjusting your search or filter</p>
                    </div>
                </td>
            </tr>
        `);
            return;
        }

        items.forEach((pr) => {
            const id = pr.Id || pr.id;
            const referenceCode = pr.ReferenceCode || pr.referenceCode || '-';

            const returnDate = pr.ReturnDate || pr.returnDate;
            const formattedReturnDate = returnDate ? new Date(returnDate).toLocaleDateString() : '-';

            const netTotal = (pr.NetTotal != null ? pr.NetTotal : pr.netTotal);
            const netTotalText = (netTotal != null) ? Number(netTotal).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';

            const status = pr.Status !== undefined ? pr.Status : pr.status;
            const statusText = pr.StatusText || pr.statusText || this.getStatusText(status);

            let statusClass = '';
            switch (status) {
                case 1:
                    statusClass = 'badge bg-label-warning rounded-pill';
                    break;
                case 2:
                    statusClass = 'badge bg-label-success rounded-pill';
                    break;
                case 3:
                    statusClass = 'badge bg-label-danger rounded-pill';
                    break;
                default:
                    statusClass = 'badge bg-label-secondary rounded-pill';
                    break;
            }

            const viewButton = `
                        <a class="btn btn-sm btn-info view-product" href="/Dashboard/PurchaseReturns/View?id=${id}"
                           data-bs-toggle="tooltip" title="View">
                            <i class="fas fa-eye"></i>
                        </a>
        `;

            const row = `
            <tr>
                <td class="text-center" dir="ltr">${referenceCode}</td>
                <td class="text-center">${formattedReturnDate}</td>
                <td class="text-center" dir="ltr">${netTotalText}</td>
                <td class="text-center">
                    <span class="${statusClass}" data-bs-toggle="tooltip" title="${statusText}">${statusText}</span>
                </td>
                <td class="text-center">
                    <div class="d-flex gap-1 justify-content-center">
                        ${viewButton}
                    </div>
                </td>
            </tr>
        `;

            $tableBody.append(row);
        });

        this.initializeTooltips();
    }

    getStatusText(status) {
        switch (status) {
            case 1:
                return 'Draft';
            case 2:
                return 'Approved';
            case 3:
                return 'Cancelled';
            default:
                return status != null ? String(status) : '-';
        }
    }

    updateCounters(data) {
        const pageNumber = data.PageNumber || data.pageNumber || 1;
        const pageSize = data.PageSize || data.pageSize || 10;
        const totalRecords = data.TotalRecords || data.totalRecords || 0;

        const startItem = totalRecords === 0 ? 0 : ((pageNumber - 1) * pageSize) + 1;
        const endItem = Math.min(pageNumber * pageSize, totalRecords);

        $('#purchaseReturnsStartItem').text(startItem);
        $('#purchaseReturnsEndItem').text(endItem);
        $('#purchaseReturnsTotalRecords').text(totalRecords.toLocaleString());
        $('#purchaseReturnsPageSizeSelect').val(pageSize);
    }

    renderPagination(data) {
        const $paginationList = $('#purchaseReturnsPaginationList');
        $paginationList.empty();

        if (!data) {
            return;
        }

        const pageNumber = data.PageNumber || data.pageNumber || 1;
        const totalPages = data.TotalPages || data.totalPages || 0;

        if (totalPages <= 1) {
            return;
        }

        const prevDisabled = pageNumber <= 1 ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item prev ${prevDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber - 1}"
                   ${prevDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

        const maxVisiblePages = 5;
        let startPage = Math.max(1, pageNumber - Math.floor(maxVisiblePages / 2));
        let endPage = Math.min(totalPages, startPage + maxVisiblePages - 1);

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
            const active = i === pageNumber ? 'active' : '';
            $paginationList.append(`
                <li class="page-item ${active}">
                    <a class="page-link" href="javascript:void(0);" data-page="${i}">${i}</a>
                </li>
            `);
        }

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

        const nextDisabled = pageNumber >= totalPages ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item next ${nextDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber + 1}"
                   ${nextDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);
    }
}

// Supplier Payment Vouchers Tab Class
class SupplierPaymentVouchersPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            supplierId: window.SUPPLIER_ID || null,
            referenceCode: null,
            minAmount: null,
            startDate: null,
            endDate: null
        };

        this.dataTable = null;
        this.init();
    }

    async init() {
        console.log('Initializing SupplierPaymentVouchersPagination...');
        this.initializeDatePickers();
        this.loadData(this.currentState);
        this.setupEventListeners();
        this.initializeTooltips();

        setTimeout(() => {
            this.initializeDataTable();
        }, 100);
    }

    initializeDatePickers() {
        if (typeof flatpickr !== 'undefined') {
            flatpickr('#supplierVouchersDateFromFilter', {
                dateFormat: 'Y-m-d',
                allowInput: true,
                onChange: (selectedDates, dateStr) => {
                    this.currentState.startDate = dateStr || null;
                }
            });

            flatpickr('#supplierVouchersDateToFilter', {
                dateFormat: 'Y-m-d',
                allowInput: true,
                onChange: (selectedDates, dateStr) => {
                    this.currentState.endDate = dateStr || null;
                }
            });
        }
    }

    initializeTooltips() {
        $('[data-bs-toggle="tooltip"]').tooltip();
    }

    initializeDataTable() {
        this.dataTable = $('#supplierVouchersTable').DataTable({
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
                    targets: [0, 1, 2, 3],
                    orderable: true,
                    className: 'text-center'
                },
                {
                    targets: 4,
                    orderable: false,
                    className: 'text-center no-sort'
                }
            ],
            order: [[0, 'desc']],
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel',
                    text: '<i class="fas fa-file-excel me-2"></i>Excel',
                    className: 'dropdown-item',
                    title: 'Supplier Payment Vouchers Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `SupplierPaymentVouchers_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Supplier Payment Vouchers Report',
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
                    $('#supplierVouchersExportButtons').append($listItem);
                });

                $('.dt-buttons').hide();
            }
        });
    }

    setupEventListeners() {
        $('#supplierVouchersPageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = parseInt($(e.target).val());
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });

        $('#supplierVouchersReferenceCodeFilter, #supplierVouchersMinAmountFilter, #supplierVouchersDateFromFilter, #supplierVouchersDateToFilter').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });
    }

    handleSearch() {
        const referenceCode = $('#supplierVouchersReferenceCodeFilter').val();
        const minAmount = $('#supplierVouchersMinAmountFilter').val();
        const dateFromValue = $('#supplierVouchersDateFromFilter').val();
        const dateToValue = $('#supplierVouchersDateToFilter').val();

        this.currentState = {
            ...this.currentState,
            referenceCode: referenceCode || null,
            minAmount: minAmount || null,
            startDate: dateFromValue || null,
            endDate: dateToValue || null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    clearFilters() {
        $('#supplierVouchersReferenceCodeFilter').val('');
        $('#supplierVouchersMinAmountFilter').val('');
        $('#supplierVouchersDateFromFilter').val('');
        $('#supplierVouchersDateToFilter').val('');

        this.currentState = {
            ...this.currentState,
            referenceCode: null,
            minAmount: null,
            startDate: null,
            endDate: null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    loadData(state) {
        if (!state.supplierId) {
            console.error('Supplier ID is required');
            return;
        }

        const criteria = {
            supplierId: state.supplierId,
            pageNumber: state.pageNumber,
            pageSize: state.pageSize,
            referenceCode: state.referenceCode,
            minAmount: state.minAmount,
            startDate: state.startDate,
            endDate: state.endDate
        };

        Object.keys(criteria).forEach(key => {
            if (criteria[key] === null || criteria[key] === '') {
                delete criteria[key];
            }
        });

        console.log('Supplier payment vouchers search criteria:', criteria);

        $('#supplierVouchersLoadingOverlay').show();

        $.ajax({
            url: '/api/SupplierPaymentVouchers/search-by-supplierId',
            type: 'GET',
            data: criteria,
            success: (response) => {
                let actualData = response;
                let items = [];

                if (response.success && response.data) {
                    actualData = response.data;
                    items = response.data.items || response.data.Items || [];
                } else if (response.Items) {
                    items = response.Items;
                } else if (response.items) {
                    items = response.items;
                } else if (Array.isArray(response)) {
                    items = response;
                    actualData = {
                        Items: response,
                        TotalRecords: response.length,
                        PageNumber: state.pageNumber,
                        PageSize: state.pageSize,
                        TotalPages: Math.ceil(response.length / state.pageSize)
                    };
                }

                this.renderTable(items);
                this.renderPagination(actualData);
                this.updateCounters(actualData);

                if (this.dataTable) {
                    try {
                        this.dataTable.clear();
                        const rows = $('#supplierVouchersTableBody tr');
                        if (rows.length > 0) {
                            this.dataTable.rows.add(rows).draw(false);
                        } else {
                            this.dataTable.draw(false);
                        }
                    } catch (e) {
                        console.log('DataTable update skipped:', e);
                    }
                }
            },
            error: (xhr, status, error) => {
                console.error('Error loading supplier payment vouchers:', error);
                let errorMessage = 'Failed to load supplier payment vouchers';

                if (xhr.responseJSON) {
                    errorMessage = xhr.responseJSON.message || xhr.responseJSON.Message || errorMessage;
                } else if (xhr.responseText) {
                    try {
                        const errorResponse = JSON.parse(xhr.responseText);
                        errorMessage = errorResponse.message || errorResponse.Message || errorMessage;
                    } catch (e) {
                        errorMessage = xhr.responseText;
                    }
                }

                this.renderTable([]);
                this.renderPagination({ TotalPages: 0, PageNumber: 1 });
                this.updateCounters({
                    TotalRecords: 0,
                    PageNumber: 1,
                    PageSize: state.pageSize
                });

                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(errorMessage);
                } else {
                    console.error(errorMessage);
                }
            },
            complete: () => {
                $('#supplierVouchersLoadingOverlay').hide();
            }
        });
    }

    renderTable(items) {
        const $tableBody = $('#supplierVouchersTableBody');
        $tableBody.empty();

        if (!items || items.length === 0) {
            $tableBody.append(`
            <tr>
                <td colspan="5" class="text-center py-4">
                    <div class="d-flex flex-column align-items-center text-muted">
                        <i class="bx bx-search-alt fs-1 mb-2"></i>
                        <h5>No supplier payment vouchers found</h5>
                        <p class="mb-0">Try adjusting your search or filter</p>
                    </div>
                </td>
            </tr>
        `);
            return;
        }

        items.forEach((sv) => {
            const id = sv.Id || sv.id;
            const referenceCode = sv.ReferenceCode || sv.referenceCode || '-';

            const paymentDate = sv.PaymentDate || sv.paymentDate;
            const formattedPaymentDate = paymentDate ? new Date(paymentDate).toLocaleDateString() : '-';

            const amount = (sv.TotalAmount != null ? sv.TotalAmount : sv.totalAmount);
            const amountText = (amount != null) ? Number(amount).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';

            const accountName = sv.AccountName || sv.accountName || '-';

            const viewButton = `
                        <a class="btn btn-sm btn-info view-product" href="/Dashboard/SupplierPaymentVouchers/View?id=${id}"
                           data-bs-toggle="tooltip" title="View">
                            <i class="fas fa-eye"></i>
                        </a>
            `;

            const deleteButton = `
                        <button class="btn btn-sm btn-danger delete-btn" data-id="${id}"
                           data-bs-toggle="tooltip" title="Delete">
                            <i class="fas fa-trash"></i>
                        </button>
            `;

            const row = `
            <tr>
                <td class="text-center" dir="ltr">${referenceCode}</td>
                <td class="text-center">${formattedPaymentDate}</td>
                <td class="text-center" dir="ltr">${amountText}</td>
                <td class="text-center">${accountName}</td>
                <td class="text-center">
                    <div class="d-flex gap-1 justify-content-center">
                        ${viewButton}
                        ${deleteButton}
                    </div>
                </td>
            </tr>
        `;

            $tableBody.append(row);
        });

        this.initializeTooltips();
    }

    updateCounters(data) {
        const pageNumber = data.PageNumber || data.pageNumber || 1;
        const pageSize = data.PageSize || data.pageSize || 10;
        const totalRecords = data.TotalRecords || data.totalRecords || 0;

        const startItem = totalRecords === 0 ? 0 : ((pageNumber - 1) * pageSize) + 1;
        const endItem = Math.min(pageNumber * pageSize, totalRecords);

        $('#supplierVouchersStartItem').text(startItem);
        $('#supplierVouchersEndItem').text(endItem);
        $('#supplierVouchersTotalRecords').text(totalRecords.toLocaleString());
        $('#supplierVouchersPageSizeSelect').val(pageSize);
    }

    renderPagination(data) {
        const $paginationList = $('#supplierVouchersPaginationList');
        $paginationList.empty();

        if (!data) {
            return;
        }

        const pageNumber = data.PageNumber || data.pageNumber || 1;
        const totalPages = data.TotalPages || data.totalPages || 0;

        if (totalPages <= 1) {
            return;
        }

        const prevDisabled = pageNumber <= 1 ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item prev ${prevDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber - 1}"
                   ${prevDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

        const maxVisiblePages = 5;
        let startPage = Math.max(1, pageNumber - Math.floor(maxVisiblePages / 2));
        let endPage = Math.min(totalPages, startPage + maxVisiblePages - 1);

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
            const active = i === pageNumber ? 'active' : '';
            $paginationList.append(`
                <li class="page-item ${active}">
                    <a class="page-link" href="javascript:void(0);" data-page="${i}">${i}</a>
                </li>
            `);
        }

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

        const nextDisabled = pageNumber >= totalPages ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item next ${nextDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber + 1}"
                   ${nextDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);
    }

    async deleteSupplierVoucher(id) {
        if (!id) {
            console.error('Invalid supplier voucher ID');
            return;
        }

        const self = this;

        if (typeof alert !== 'undefined' && alert.DeleteConfirmation) {
            alert.DeleteConfirmation(function (result) {
                if (result) {
                    self.executeDelete(id);
                }
            });
        } else {
            if (confirm('Are you sure you want to delete this voucher? This action cannot be undone.')) {
                self.executeDelete(id);
            }
        }
    }

    async executeDelete(id) {
        try {
            $('#supplierVouchersLoadingOverlay').show();

            const response = await $.ajax({
                url: '/api/SupplierPaymentVouchers/delete',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(id)
            });

            if (response.success) {
                if (typeof alert !== 'undefined' && alert.Success2) {
                    alert.Success2(response.message || 'Supplier voucher deleted successfully');
                } else {
                    alert(response.message || 'Supplier voucher deleted successfully');
                }

                this.loadData(this.currentState);
            } else {
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(response.message || 'Failed to delete supplier voucher');
                } else {
                    alert(response.message || 'Failed to delete supplier voucher');
                }
            }
        } catch (error) {
            console.error('Error deleting supplier voucher:', error);

            let errorMessage = 'Failed to delete supplier voucher';
            if (error.responseJSON) {
                errorMessage = error.responseJSON.message || error.responseJSON.Message || errorMessage;
            }

            if (typeof alert !== 'undefined' && alert.Error2) {
                alert.Error2(errorMessage);
            } else {
                alert(errorMessage);
            }
        } finally {
            $('#supplierVouchersLoadingOverlay').hide();
        }
    }
}

// Global functions for tab interactions
function handlePurchaseReturnsSearch() {
    if (supplierPurchaseReturnsPagination) {
        supplierPurchaseReturnsPagination.handleSearch();
    }
}

function clearPurchaseReturnsFilters() {
    if (supplierPurchaseReturnsPagination) {
        supplierPurchaseReturnsPagination.clearFilters();
    }
}

function handleSupplierVouchersSearch() {
    if (supplierPaymentVouchersPagination) {
        supplierPaymentVouchersPagination.handleSearch();
    }
}

function clearSupplierVouchersFilters() {
    if (supplierPaymentVouchersPagination) {
        supplierPaymentVouchersPagination.clearFilters();
    }
}

// Initialize tab instances
let supplierPurchaseReturnsPagination;
let supplierPaymentVouchersPagination;

$(document).ready(() => {
    // Initialize purchase returns tab when shown
    $('a[data-bs-toggle="pill"]').on('shown.bs.tab', function (e) {
        const target = $(e.target).attr('href');
        
        if (target === '#purchaseReturnsTab' && !supplierPurchaseReturnsPagination) {
            supplierPurchaseReturnsPagination = new SupplierPurchaseReturnsPagination();
        } else if (target === '#supplierVouchersTab' && !supplierPaymentVouchersPagination) {
            supplierPaymentVouchersPagination = new SupplierPaymentVouchersPagination();
        }
    });

    // Pagination event listeners for purchase returns
    $(document).on('click', '#purchaseReturnsPaginationList .page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber) && supplierPurchaseReturnsPagination) {
            supplierPurchaseReturnsPagination.currentState.pageNumber = pageNumber;
            supplierPurchaseReturnsPagination.loadData(supplierPurchaseReturnsPagination.currentState);
        }
    });

    // Pagination event listeners for supplier vouchers
    $(document).on('click', '#supplierVouchersPaginationList .page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber) && supplierPaymentVouchersPagination) {
            supplierPaymentVouchersPagination.currentState.pageNumber = pageNumber;
            supplierPaymentVouchersPagination.loadData(supplierPaymentVouchersPagination.currentState);
        }
    });

    // Delete button for supplier vouchers
    $(document).on('click', '.delete-btn', function (e) {
        e.preventDefault();
        e.stopPropagation();
        const id = $(this).data('id');
        console.log('Delete button clicked, ID:', id);
        if (id && supplierPaymentVouchersPagination) {
            supplierPaymentVouchersPagination.deleteSupplierVoucher(id);
        }
    });
});
