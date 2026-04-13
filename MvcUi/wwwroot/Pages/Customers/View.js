class CustomerInvoicesPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            customerId: window.CUSTOMER_ID || null,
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
        console.log('Initializing CustomerInvoicesPagination...');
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
            flatpickr('#dateFromFilter', {
                dateFormat: 'Y-m-d',
                allowInput: true,
                onChange: (selectedDates, dateStr) => {
                    this.currentState.startDate = dateStr || null;
                }
            });

            flatpickr('#dateToFilter', {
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
        this.dataTable = $('#customerInvoicesTable').DataTable({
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
                    title: 'Customer Invoices Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `CustomerInvoices_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Customer Invoices Report',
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

    setupEventListeners() {
        $('#pageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = parseInt($(e.target).val());
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });

        $('#statusFilter, #referenceCodeFilter, #dateFromFilter, #dateToFilter').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });
    }

    handleSearch() {
        const statusValue = $('#statusFilter').val();
        const referenceCode = $('#referenceCodeFilter').val();
        const dateFromValue = $('#dateFromFilter').val();
        const dateToValue = $('#dateToFilter').val();

        let docStatus = null;
        let paymentStatus = null;
        if (statusValue) {
            const raw = String(statusValue);

            const prefixes = (window.STATUS_FILTER_PREFIX || {});
            const purchasePrefix = (prefixes.purchase || 'p');
            const paymentPrefix = (prefixes.payment || 'pay');
            const purchaseToken = `${purchasePrefix}:`;
            const paymentToken = `${paymentPrefix}:`;

            if (raw.startsWith(purchaseToken)) {
                const parsed = parseInt(raw.substring(purchaseToken.length), 10);
                docStatus = Number.isNaN(parsed) ? null : parsed;
            } else if (raw.startsWith(paymentToken)) {
                const parsed = parseInt(raw.substring(paymentToken.length), 10);
                paymentStatus = Number.isNaN(parsed) ? null : parsed;
            } else {
                const parsed = parseInt(raw, 10);
                docStatus = Number.isNaN(parsed) ? null : parsed;
            }
        }

        this.currentState = {
            ...this.currentState,
            status: docStatus,
            paymentStatus: paymentStatus,
            referenceCode: referenceCode || null,
            startDate: dateFromValue || null,
            endDate: dateToValue || null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    clearFilters() {
        $('#statusFilter').val('');
        $('#referenceCodeFilter').val('');
        $('#dateFromFilter').val('');
        $('#dateToFilter').val('');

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
        if (!state.customerId) {
            console.error('Customer ID is required');
            return;
        }

        const criteria = {
            customerId: state.customerId,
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

        console.log('Customer invoices search criteria:', criteria);

        $('#loadingOverlay').show();

        $.ajax({
            url: '/api/SalesInvoices/search-by-customerId',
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

                if (!actualData || (!actualData.Items && !actualData.items)) {
                    actualData = {
                        Items: items,
                        items: items,
                        TotalRecords: 0,
                        totalRecords: 0,
                        PageNumber: state.pageNumber,
                        pageNumber: state.pageNumber,
                        PageSize: state.pageSize,
                        pageSize: state.pageSize,
                        TotalPages: 0,
                        totalPages: 0
                    };
                }

                this.renderTable(items);
                this.renderPagination(actualData);
                this.updateCounters(actualData);
                this.updateResultsSummary(actualData);

                if (this.dataTable) {
                    try {
                        this.dataTable.clear();
                        const rows = $('#dataTableBody tr');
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
                console.error('Error loading customer invoices:', error);
                let errorMessage = 'Failed to load customer invoices';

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
                this.updateResultsSummary({ TotalRecords: 0 });

                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(errorMessage);
                } else {
                    console.error(errorMessage);
                }
            },
            complete: () => {
                $('#loadingOverlay').hide();
            }
        });
    }

    renderTable(items) {
        const $tableBody = $('#dataTableBody');
        $tableBody.empty();

        if (!items || items.length === 0) {
            $tableBody.append(`
            <tr>
                <td colspan="8" class="text-center py-4">
                    <div class="d-flex flex-column align-items-center text-muted">
                        <i class="bx bx-search-alt fs-1 mb-2"></i>
                        <h5>No customer invoices found</h5>
                        <p class="mb-0">Try adjusting your search or filter</p>
                    </div>
                </td>
            </tr>
        `);
            return;
        }

        items.forEach((si) => {
            const id = si.Id || si.id;
            const referenceCode = si.ReferenceCode || si.referenceCode || '-';

            const issueDate = si.IssueDate || si.issueDate;
            const dueDate = si.DueDate || si.dueDate;
            const formattedIssue = issueDate ? new Date(issueDate).toLocaleDateString() : '-';
            const formattedDue = dueDate ? new Date(dueDate).toLocaleDateString() : '-';

            const netTotal = (si.NetTotal != null ? si.NetTotal : si.netTotal);
            const remainingAmountToPay = (si.RemainingAmountToPay != null ? si.RemainingAmountToPay : si.remainingAmountToPay);
            const netTotalText = (netTotal != null) ? Number(netTotal).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';
            const remainingAmountToPayText = (remainingAmountToPay != null) ? Number(remainingAmountToPay).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';

            const status = si.Status !== undefined ? si.Status : si.status;
            const paymentStatus = si.PaymentStatus !== undefined ? si.PaymentStatus : si.paymentStatus;
            const paymentStatusText = si.PaymentStatusText !== undefined ? si.PaymentStatusText : si.paymentStatusText;
            const statusText = si.StatusText || si.statusText || this.getStatusText(status);

            let paymentStatusClass = '';
            switch (paymentStatus) {
                case 0:
                    paymentStatusClass = 'badge bg-label-warning rounded-pill';
                    break;
                case 1:
                case 2:
                    paymentStatusClass = 'badge bg-label-success rounded-pill';
                    break;
                case 3:
                    paymentStatusClass = 'badge bg-label-danger rounded-pill';
                    break;
                default:
                    paymentStatusClass = 'badge bg-label-secondary rounded-pill';
                    break;
            }

            let statusClass = '';
            switch (status) {
                case 1:
                    statusClass = 'badge bg-label-warning rounded-pill';
                    paymentStatusClass = 'd-none';
                    break;
                case 2:
                case 3:
                    statusClass = 'badge bg-label-success d-none rounded-pill';
                    break;
                case 4:
                    statusClass = 'badge bg-label-success rounded-pill';
                    break;
                default:
                    statusClass = 'badge bg-label-secondary rounded-pill';
                    break;
            }

            const printButton = `
                        <button class="btn btn-sm btn-secondary print-btn" data-id="${id}"
                           data-bs-toggle="tooltip" title="Print">
                            <i class="fas fa-print"></i>
                        </button>
        `;

            const row = `
            <tr>
                <td class="text-center" dir="ltr">${referenceCode}</td>
                <td class="text-center">${formattedIssue}</td>
                <td class="text-center">${formattedDue}</td>
                <td class="text-center" dir="ltr">${netTotalText}</td>
                <td class="text-center" dir="ltr">${remainingAmountToPayText}</td>
                <td class="text-center ">
                    <div class="d-inline-flex align-items-center justify-content-center gap-2">
                        <span class="${paymentStatusClass}" data-bs-toggle="tooltip" title="${paymentStatusText}">${paymentStatusText}</span>
                        <span class="${statusClass}" data-bs-toggle="tooltip" title="${statusText}">${statusText}</span>
                    </div>
                </td>
                <td class="text-center">
                    <div class="d-flex gap-1 justify-content-center">
                       <a class="btn btn-sm btn-info view-product" href="/Dashboard/SalesInvoices/View?id=${id}"
                           data-bs-toggle="tooltip" title="View">
                            <i class="fas fa-eye"></i>
                        </a>
                        ${printButton}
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
                return 'Invoiced';
            case 4:
                return 'Partially Paid';
            case 5:
                return 'Paid';
            case 6:
                return 'Cancelled';
            default:
                return status != null ? String(status) : '-';
        }
    }

    updateResultsSummary(data) {
        const totalRecords = data.TotalRecords || data.totalRecords || 0;
        const summaryText = ` ${totalRecords} `;
        $('#resultsSummary').text(summaryText);
    }

    updateCounters(data) {
        const pageNumber = data.PageNumber || data.pageNumber || 1;
        const pageSize = data.PageSize || data.pageSize || 10;
        const totalRecords = data.TotalRecords || data.totalRecords || 0;

        const startItem = totalRecords === 0 ? 0 : ((pageNumber - 1) * pageSize) + 1;
        const endItem = Math.min(pageNumber * pageSize, totalRecords);

        $('#startItem').text(startItem);
        $('#endItem').text(endItem);
        $('#totalRecords').text(totalRecords.toLocaleString());
        $('#pageSizeSelect').val(pageSize);
    }

    renderPagination(data) {
        const $paginationList = $('#paginationList');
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

function handleSearch() {
    if (customerInvoicesPagination) {
        customerInvoicesPagination.handleSearch();
    }
}

function clearFilters() {
    if (customerInvoicesPagination) {
        customerInvoicesPagination.clearFilters();
    }
}

let customerInvoicesPagination;

$(document).ready(() => {
    console.log('DOM ready, initializing CustomerInvoicesPagination...');
    customerInvoicesPagination = new CustomerInvoicesPagination();

    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber)) {
            customerInvoicesPagination.currentState.pageNumber = pageNumber;
            customerInvoicesPagination.loadData(customerInvoicesPagination.currentState);
        }
    });

    // Print button (open preview then print)
    $(document).on('click', '.print-btn', function (e) {
        e.preventDefault();
        e.stopPropagation();

        const id = $(this).data('id');
        if (!id) return;

        const printUrl = `/Dashboard/SalesInvoices/View?id=${id}`;

        const printWindow = window.open(printUrl, '_blank', 'width=1000,height=800');
        if (!printWindow) {
            alert('Failed to open print window. Please allow popups for this site.');
            return;
        }

        let attempts = 0;
        const maxAttempts = 3;

        const tryPrint = () => {
            attempts++;
            try {
                if (printWindow.document.readyState === 'complete') {
                    printWindow.print();
                    printWindow.close();
                } else if (attempts < maxAttempts) {
                    setTimeout(tryPrint, 1000);
                } else {
                    printWindow.print();
                    printWindow.close();
                }
            } catch (error) {
                if (attempts < maxAttempts) {
                    setTimeout(tryPrint, 1000);
                } else {
                    printWindow.close();
                }
            }
        };

        setTimeout(tryPrint, 500);
    });
});

// Customer Sales Returns Tab Class
class CustomerSalesReturnsPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            customerId: window.CUSTOMER_ID || null,
            status: null,
            referenceCode: null,
            startDate: null,
            endDate: null
        };

        this.dataTable = null;
        this.init();
    }

    async init() {
        console.log('Initializing CustomerSalesReturnsPagination...');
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
            flatpickr('#salesReturnsDateFromFilter', {
                dateFormat: 'Y-m-d',
                allowInput: true,
                onChange: (selectedDates, dateStr) => {
                    this.currentState.startDate = dateStr || null;
                }
            });

            flatpickr('#salesReturnsDateToFilter', {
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
        this.dataTable = $('#salesReturnsTable').DataTable({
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
                    title: 'Customer Sales Returns Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `CustomerSalesReturns_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Customer Sales Returns Report',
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
                    $('#salesReturnsExportButtons').append($listItem);
                });

                $('.dt-buttons').hide();
            }
        });
    }

    setupEventListeners() {
        $('#salesReturnsPageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = parseInt($(e.target).val());
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });

        $('#salesReturnsStatusFilter, #salesReturnsReferenceCodeFilter, #salesReturnsDateFromFilter, #salesReturnsDateToFilter').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });
    }

    handleSearch() {
        const status = $('#salesReturnsStatusFilter').val();
        const referenceCode = $('#salesReturnsReferenceCodeFilter').val();
        const dateFromValue = $('#salesReturnsDateFromFilter').val();
        const dateToValue = $('#salesReturnsDateToFilter').val();

        this.currentState = {
            ...this.currentState,
            status: status || null,
            referenceCode: referenceCode || null,
            startDate: dateFromValue || null,
            endDate: dateToValue || null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    clearFilters() {
        $('#salesReturnsStatusFilter').val('');
        $('#salesReturnsReferenceCodeFilter').val('');
        $('#salesReturnsDateFromFilter').val('');
        $('#salesReturnsDateToFilter').val('');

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
        if (!state.customerId) {
            console.error('Customer ID is required');
            return;
        }

        const criteria = {
            customerId: state.customerId,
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

        console.log('Customer sales returns search criteria:', criteria);

        $('#salesReturnsLoadingOverlay').show();

        $.ajax({
            url: '/api/SalesReturns/search-by-customerId',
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
                        const rows = $('#salesReturnsTableBody tr');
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
                console.error('Error loading customer sales returns:', error);
                let errorMessage = 'Failed to load customer sales returns';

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
                $('#salesReturnsLoadingOverlay').hide();
            }
        });
    }

    renderTable(items) {
        const $tableBody = $('#salesReturnsTableBody');
        $tableBody.empty();

        if (!items || items.length === 0) {
            $tableBody.append(`
            <tr>
                <td colspan="5" class="text-center py-4">
                    <div class="d-flex flex-column align-items-center text-muted">
                        <i class="bx bx-search-alt fs-1 mb-2"></i>
                        <h5>No customer sales returns found</h5>
                        <p class="mb-0">Try adjusting your search or filter</p>
                    </div>
                </td>
            </tr>
        `);
            return;
        }

        items.forEach((sr) => {
            const id = sr.Id || sr.id;
            const referenceCode = sr.ReferenceCode || sr.referenceCode || '-';

            const returnDate = sr.ReturnDate || sr.returnDate;
            const formattedreturnDate = returnDate ? new Date(returnDate).toLocaleDateString() : '-';

            const netTotal = (sr.NetTotal != null ? sr.NetTotal : sr.netTotal);
            const netTotalText = (netTotal != null) ? Number(netTotal).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';

            const status = sr.Status !== undefined ? sr.Status : sr.status;
            const statusText = sr.StatusText || sr.statusText || this.getStatusText(status);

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
                        <a class="btn btn-sm btn-info view-product" href="/Dashboard/SalesReturns/View?id=${id}"
                           data-bs-toggle="tooltip" title="View">
                            <i class="fas fa-eye"></i>
                        </a>
        `;

            const row = `
            <tr>
                <td class="text-center" dir="ltr">${referenceCode}</td>
                <td class="text-center">${formattedreturnDate}</td>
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

        $('#salesReturnsStartItem').text(startItem);
        $('#salesReturnsEndItem').text(endItem);
        $('#salesReturnsTotalRecords').text(totalRecords.toLocaleString());
        $('#salesReturnsPageSizeSelect').val(pageSize);
    }

    renderPagination(data) {
        const $paginationList = $('#salesReturnsPaginationList');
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

// Customer Vouchers Tab Class
class CustomerVouchersPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            customerId: window.CUSTOMER_ID || null,
            referenceCode: null,
            minAmount: null,
            startDate: null,
            endDate: null
        };

        this.dataTable = null;
        this.init();
    }

    async init() {
        console.log('Initializing CustomerVouchersPagination...');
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
            flatpickr('#customerVouchersDateFromFilter', {
                dateFormat: 'Y-m-d',
                allowInput: true,
                onChange: (selectedDates, dateStr) => {
                    this.currentState.startDate = dateStr || null;
                }
            });

            flatpickr('#customerVouchersDateToFilter', {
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
        this.dataTable = $('#customerVouchersTable').DataTable({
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
                    title: 'Customer Vouchers Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `CustomerVouchers_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Customer Vouchers Report',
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
                    $('#customerVouchersExportButtons').append($listItem);
                });

                $('.dt-buttons').hide();
            }
        });
    }

    setupEventListeners() {
        $('#customerVouchersPageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = parseInt($(e.target).val());
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });

        $('#customerVouchersReferenceCodeFilter, #customerVouchersMinAmountFilter, #customerVouchersDateFromFilter, #customerVouchersDateToFilter').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });
    }

    handleSearch() {
        const referenceCode = $('#customerVouchersReferenceCodeFilter').val();
        const minAmount = $('#customerVouchersMinAmountFilter').val();
        const dateFromValue = $('#customerVouchersDateFromFilter').val();
        const dateToValue = $('#customerVouchersDateToFilter').val();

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
        $('#customerVouchersReferenceCodeFilter').val('');
        $('#customerVouchersMinAmountFilter').val('');
        $('#customerVouchersDateFromFilter').val('');
        $('#customerVouchersDateToFilter').val('');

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
        if (!state.customerId) {
            console.error('Customer ID is required');
            return;
        }

        const criteria = {
            customerId: state.customerId,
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

        console.log('Customer vouchers search criteria:', criteria);

        $('#customerVouchersLoadingOverlay').show();

        $.ajax({
            url: '/api/CustomerPaymentVouchers/search-by-customerId',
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
                        const rows = $('#customerVouchersTableBody tr');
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
                console.error('Error loading customer vouchers:', error);
                let errorMessage = 'Failed to load customer vouchers';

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
                $('#customerVouchersLoadingOverlay').hide();
            }
        });
    }

    renderTable(items) {
        const $tableBody = $('#customerVouchersTableBody');
        $tableBody.empty();

        if (!items || items.length === 0) {
            $tableBody.append(`
            <tr>
                <td colspan="5" class="text-center py-4">
                    <div class="d-flex flex-column align-items-center text-muted">
                        <i class="bx bx-search-alt fs-1 mb-2"></i>
                        <h5>No customer vouchers found</h5>
                        <p class="mb-0">Try adjusting your search or filter</p>
                    </div>
                </td>
            </tr>
        `);
            return;
        }

        items.forEach((cv) => {
            const id = cv.Id || cv.id;
            const referenceCode = cv.ReferenceCode || cv.referenceCode || '-';

            const paymentDate = cv.PaymentDate || cv.paymentDate;
            const formattedPaymentDate = paymentDate ? new Date(paymentDate).toLocaleDateString() : '-';

            const amount = (cv.TotalAmount != null ? cv.TotalAmount : cv.totalAmount);
            const amountText = (amount != null) ? Number(amount).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';

            const accountName = cv.AccountName || cv.accountName || '-';

            const viewButton = `
                        <a class="btn btn-sm btn-info view-product" href="/Dashboard/CustomerPaymentVouchers/View?id=${id}"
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

        $('#customerVouchersStartItem').text(startItem);
        $('#customerVouchersEndItem').text(endItem);
        $('#customerVouchersTotalRecords').text(totalRecords.toLocaleString());
        $('#customerVouchersPageSizeSelect').val(pageSize);
    }

    renderPagination(data) {
        const $paginationList = $('#customerVouchersPaginationList');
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

    async deleteCustomerVoucher(id) {
        if (!id) {
            console.error('Invalid customer voucher ID');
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
            $('#customerVouchersLoadingOverlay').show();

            const response = await $.ajax({
                url: '/api/CustomerPaymentVouchers/delete',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(id)
            });

            if (response.success) {
                if (typeof alert !== 'undefined' && alert.Success2) {
                    alert.Success2(response.message || 'Customer voucher deleted successfully');
                } else {
                    alert(response.message || 'Customer voucher deleted successfully');
                }

                this.loadData(this.currentState);
            } else {
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(response.message || 'Failed to delete customer voucher');
                } else {
                    alert(response.message || 'Failed to delete customer voucher');
                }
            }
        } catch (error) {
            console.error('Error deleting customer voucher:', error);

            let errorMessage = 'Failed to delete customer voucher';
            if (error.responseJSON) {
                errorMessage = error.responseJSON.message || error.responseJSON.Message || errorMessage;
            }

            if (typeof alert !== 'undefined' && alert.Error2) {
                alert.Error2(errorMessage);
            } else {
                alert(errorMessage);
            }
        } finally {
            $('#customerVouchersLoadingOverlay').hide();
        }
    }
}

// Global functions for tab interactions
function handleSalesReturnsSearch() {
    if (customerSalesReturnsPagination) {
        customerSalesReturnsPagination.handleSearch();
    }
}

function clearSalesReturnsFilters() {
    if (customerSalesReturnsPagination) {
        customerSalesReturnsPagination.clearFilters();
    }
}

function handleCustomerVouchersSearch() {
    if (customerVouchersPagination) {
        customerVouchersPagination.handleSearch();
    }
}

function clearCustomerVouchersFilters() {
    if (customerVouchersPagination) {
        customerVouchersPagination.clearFilters();
    }
}

// Initialize tab instances
let customerSalesReturnsPagination;
let customerVouchersPagination;

$(document).ready(() => {
    // Initialize sales returns tab when shown
    $('a[data-bs-toggle="pill"]').on('shown.bs.tab', function (e) {
        const target = $(e.target).attr('href');
        
        if (target === '#salesReturnsTab' && !customerSalesReturnsPagination) {
            customerSalesReturnsPagination = new CustomerSalesReturnsPagination();
        } else if (target === '#customerVouchersTab' && !customerVouchersPagination) {
            customerVouchersPagination = new CustomerVouchersPagination();
        }
    });

    // Pagination event listeners for sales returns
    $(document).on('click', '#salesReturnsPaginationList .page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber) && customerSalesReturnsPagination) {
            customerSalesReturnsPagination.currentState.pageNumber = pageNumber;
            customerSalesReturnsPagination.loadData(customerSalesReturnsPagination.currentState);
        }
    });

    // Pagination event listeners for customer vouchers
    $(document).on('click', '#customerVouchersPaginationList .page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber) && customerVouchersPagination) {
            customerVouchersPagination.currentState.pageNumber = pageNumber;
            customerVouchersPagination.loadData(customerVouchersPagination.currentState);
        }
    });

    // Delete button for customer vouchers
    $(document).on('click', '.delete-btn', function (e) {
        e.preventDefault();
        e.stopPropagation();
        const id = $(this).data('id');
        console.log('Delete button clicked, ID:', id);
        if (id && customerVouchersPagination) {
            customerVouchersPagination.deleteCustomerVoucher(id);
        }
    });
});
