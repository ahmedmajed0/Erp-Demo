// Supplier Purchase Invoices Tab Class

function buildPaginationHtml(pageNumber, totalPages) {
    if (!totalPages || totalPages <= 1) return '';

    const maxVisiblePages = 5;
    let startPage = Math.max(1, pageNumber - Math.floor(maxVisiblePages / 2));
    let endPage = Math.min(totalPages, startPage + maxVisiblePages - 1);

    if (endPage - startPage + 1 < maxVisiblePages) {
        startPage = Math.max(1, endPage - maxVisiblePages + 1);
    }

    const prevDisabled = pageNumber <= 1 ? 'disabled' : '';
    const nextDisabled = pageNumber >= totalPages ? 'disabled' : '';

    let html = '';
    html += `
        <li class="page-item prev ${prevDisabled}">
            <a class="page-link" href="javascript:void(0);" data-page="${pageNumber - 1}"
               ${prevDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
            </a>
        </li>
    `;

    if (startPage > 1) {
        html += `
            <li class="page-item">
                <a class="page-link" href="javascript:void(0);" data-page="1">1</a>
            </li>
        `;
        if (startPage > 2) {
            html += `
                <li class="page-item disabled">
                    <a class="page-link" href="javascript:void(0);">...</a>
                </li>
            `;
        }
    }

    for (let i = startPage; i <= endPage; i++) {
        const active = i === pageNumber ? 'active' : '';
        html += `
            <li class="page-item ${active}">
                <a class="page-link" href="javascript:void(0);" data-page="${i}">${i}</a>
            </li>
        `;
    }

    if (endPage < totalPages) {
        if (endPage < totalPages - 1) {
            html += `
                <li class="page-item disabled">
                    <a class="page-link" href="javascript:void(0);">...</a>
                </li>
            `;
        }
        html += `
            <li class="page-item">
                <a class="page-link" href="javascript:void(0);" data-page="${totalPages}">${totalPages}</a>
            </li>
        `;
    }

    html += `
        <li class="page-item next ${nextDisabled}">
            <a class="page-link" href="javascript:void(0);" data-page="${pageNumber + 1}"
               ${nextDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
            </a>
        </li>
    `;

    return html;
}

function updatePaginationCounters(selectors, data, fallbackPageSize) {
    const pageNumber = data.PageNumber || data.pageNumber || 1;
    const pageSize = data.PageSize || data.pageSize || fallbackPageSize || 10;
    const totalRecords = data.TotalRecords || data.totalRecords || 0;

    const startItem = totalRecords === 0 ? 0 : ((pageNumber - 1) * pageSize) + 1;
    const endItem = Math.min(pageNumber * pageSize, totalRecords);

    $(selectors.startItem).text(startItem);
    $(selectors.endItem).text(endItem);
    $(selectors.totalRecords).text(Number(totalRecords).toLocaleString());
    if (selectors.pageSizeSelect) {
        $(selectors.pageSizeSelect).val(pageSize);
    }
}

function renderPaginationList(paginationListSelector, data) {
    const pageNumber = data.PageNumber || data.pageNumber || 1;
    const totalPages = data.TotalPages || data.totalPages || 0;
    $(paginationListSelector).empty().append(buildPaginationHtml(pageNumber, totalPages));
}

function wireExportMenu(dataTableApi, exportMenuSelector, printLabel) {
    const $menu = $(exportMenuSelector);
    $menu.empty()
        .append(`<li><button type="button" class="dropdown-item" data-export="print">
                    <i class="fa-solid fa-print me-2"></i>${printLabel || 'طباعة'}</button></li>`)
        .append('<li><hr class="dropdown-divider"></li>')
        .append(`<li><button type="button" class="dropdown-item" data-export="excel">
                    <i class="fa-solid fa-file-excel me-2"></i>Excel</button></li>`)
        .append(`<li><button type="button" class="dropdown-item" data-export="csv">
                    <i class="fa-solid fa-file-csv me-2"></i>CSV</button></li>`);

    $menu.off('click', 'button[data-export]').on('click', 'button[data-export]', function () {
        const type = $(this).data('export');
        if (type === 'print') dataTableApi.button(2).trigger();
        if (type === 'excel') dataTableApi.button(0).trigger();
        if (type === 'csv') dataTableApi.button(1).trigger();
    });
}

function createTableSorter(config) {
    const state = { column: null, direction: 'asc' };
    const tableId = config.tableId;
    const tbodySelector = config.tbodySelector;

    function applySortClasses() {
        $(`#${tableId} thead th`).each((i, th) => {
            const $th = $(th);
            if ($th.hasClass('no-sort')) return;
            $th.removeClass('sorting_asc sorting_desc').addClass('sorting');
            if (state.column !== null && i === state.column) {
                $th.removeClass('sorting').addClass(state.direction === 'asc' ? 'sorting_asc' : 'sorting_desc');
            }
        });
    }

    function sortTableBody() {
        if (state.column === null) return;
        const $tbody = $(tbodySelector);
        const $rows = $tbody.find('tr').not(':has(td[colspan])').toArray();
        if (!$rows.length) return;

        const col = state.column;
        const dir = state.direction;
        $rows.sort((a, b) => {
            const aT = $(a).find('td').eq(col).text().trim().toLowerCase();
            const bT = $(b).find('td').eq(col).text().trim().toLowerCase();
            if (aT < bT) return dir === 'asc' ? -1 : 1;
            if (aT > bT) return dir === 'asc' ? 1 : -1;
            return 0;
        });
        $tbody.append($rows);
    }

    function apply() {
        applySortClasses();
        sortTableBody();
    }

    // Namespaced handler so each table is isolated
    $(document).off(
        `click.supplierViewSort_${tableId}`,
        `#${tableId} thead th.sorting, #${tableId} thead th.sorting_asc, #${tableId} thead th.sorting_desc`
    );

    $(document).on(
        `click.supplierViewSort_${tableId}`,
        `#${tableId} thead th.sorting, #${tableId} thead th.sorting_asc, #${tableId} thead th.sorting_desc`,
        (e) => {
            const $th = $(e.currentTarget);
            if ($th.hasClass('no-sort')) return;
            const col = $th.index();
            if (state.column === col) {
                state.direction = state.direction === 'asc' ? 'desc' : 'asc';
            } else {
                state.column = col;
                state.direction = 'asc';
            }
            apply();
        }
    );

    // Ensure initial classes are correct
    applySortClasses();

    return {
        state,
        apply
    };
}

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
        this.tableSorter = null;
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
            ordering: false,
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
                    extend: 'csvHtml5',
                    text: '<i class="fas fa-file-csv me-2"></i>CSV',
                    className: 'dropdown-item',
                    title: 'Supplier Purchase Invoices Report',
                    bom: true,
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
                        const $b = $(win.document.body);
                        $b.css({
                            'font-size': '12pt',
                            background: '#fff',
                            '-webkit-print-color-adjust': 'exact',
                            'print-color-adjust': 'exact'
                        });

                        const $t = $b.find('table');
                        $t.css({
                            'font-size': 'inherit',
                            width: '100%',
                            'border-collapse': 'collapse'
                        });
                        $t.find('th,td').css({
                            border: '1px solid #dee2e6',
                            padding: '8px 10px',
                            'vertical-align': 'middle'
                        });
                        $t.find('thead th').css({
                            'background-color': '#4a148c',
                            color: '#fff',
                            'border-color': '#3a106d'
                        });
                        $t.find('tbody tr:nth-child(even) td').css('background-color', '#faf8ff');

                        $b.prepend(`<div style="text-align:right;margin-bottom:20px;font-size:10pt;color:#666;">Printed on: ${new Date().toLocaleDateString()}</div>`);
                    }
                }
            ],
            initComplete: function () {
                const api = this.api();
                wireExportMenu(api, '#purchaseInvoicesExportButtons', 'طباعة');
                $('.dt-buttons').hide();
            }
        });

        this.tableSorter = createTableSorter({
            tableId: 'purchaseInvoicesTable',
            tbodySelector: '#purchaseInvoicesTableBody'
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
                        <h5>${resources.noSupplierPurchaseInvoicesFound}</h5>
                    </div>
                </td>
            </tr>
        `);
            return;
        }

        items.forEach((pi) => {
            const id = pi.Id || pi.id;
            const referenceCode = pi.ReferenceCode || pi.referenceCode || '-';

            const formattedIssue = pi?.issueDateFormatted || pi?.IssueDateFormatted || '—';
            const formattedDue = pi?.dueDateFormatted || pi?.DueDateFormatted || '—';

            const netTotal = (pi.NetTotal != null ? pi.NetTotal : pi.netTotal);
            const netTotalText = (netTotal != null) ? Number(netTotal).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';

            const remainingAmount = (pi.RemainingAmountToPay != null ? pi.RemainingAmountToPay : pi.remainingAmountToPay);
            const remainingAmountText = (remainingAmount != null) ? Number(remainingAmount).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';

            const paymentStatus = pi?.paymentStatus ?? pi?.PaymentStatus;
            const paymentStatusText = pi?.paymentStatusText || pi?.PaymentStatusText || (paymentStatus != null ? String(paymentStatus) : '—');

            let statusClass = '';
            switch (paymentStatus) {
                case 0:
                    statusClass = 'status-badge status-badge--unpaid ';
                    break;
                case 1:
                    statusClass = 'status-badge status-badge--partially-paid ';
                    break;
                case 2:
                    statusClass = 'status-badge status-badge--fully-paid fw-bolder';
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
                <td class="text-center" dir="ltr"><a class="fw-bolder text-dark" href="/Dashboard/PurchaseInvoices/View?id=${id}"
                <strong>${referenceCode} </strong>
                </a>
                </td>
                <td class="text-center">${formattedIssue}</td>
                <td class="text-center">${formattedDue}</td>
                <td class="text-center" dir="ltr">${netTotalText}</td>
                <td class="text-center" dir="ltr">${remainingAmountText}</td>
                <td class="text-center">
                    <span class="${statusClass}" data-bs-toggle="tooltip" title="${paymentStatusText}">${paymentStatusText}</span>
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

        // Re-apply last selected sort (if any) after data redraw
        this.tableSorter?.apply?.();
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
        updatePaginationCounters(
            {
                startItem: '#purchaseInvoicesStartItem',
                endItem: '#purchaseInvoicesEndItem',
                totalRecords: '#purchaseInvoicesTotalRecords',
                pageSizeSelect: '#purchaseInvoicesPageSizeSelect'
            },
            data,
            this.currentState.pageSize
        );
    }

    renderPagination(data) {
        if (!data) return;
        renderPaginationList('#purchaseInvoicesPaginationList', data);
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
            ordering: false,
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
                    extend: 'csvHtml5',
                    text: '<i class="fas fa-file-csv me-2"></i>CSV',
                    className: 'dropdown-item',
                    title: 'Supplier Purchase Returns Report',
                    bom: true,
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
                        const $b = $(win.document.body);
                        $b.css({
                            'font-size': '12pt',
                            background: '#fff',
                            '-webkit-print-color-adjust': 'exact',
                            'print-color-adjust': 'exact'
                        });

                        const $t = $b.find('table');
                        $t.css({
                            'font-size': 'inherit',
                            width: '100%',
                            'border-collapse': 'collapse'
                        });
                        $t.find('th,td').css({
                            border: '1px solid #dee2e6',
                            padding: '8px 10px',
                            'vertical-align': 'middle'
                        });
                        $t.find('thead th').css({
                            'background-color': '#4a148c',
                            color: '#fff',
                            'border-color': '#3a106d'
                        });
                        $t.find('tbody tr:nth-child(even) td').css('background-color', '#faf8ff');

                        $b.prepend(`<div style="text-align:right;margin-bottom:20px;font-size:10pt;color:#666;">Printed on: ${new Date().toLocaleDateString()}</div>`);
                    }
                }
            ],
            initComplete: function () {
                const api = this.api();
                wireExportMenu(api, '#purchaseReturnsExportButtons', 'طباعة');
                $('.dt-buttons').hide();
            }
        });

        this.tableSorter = createTableSorter({
            tableId: 'purchaseReturnsTable',
            tbodySelector: '#purchaseReturnsTableBody'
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
                        <h5>${resources.noSupplierPurchaseReturnsFound}</h5>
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
        updatePaginationCounters(
            {
                startItem: '#purchaseReturnsStartItem',
                endItem: '#purchaseReturnsEndItem',
                totalRecords: '#purchaseReturnsTotalRecords',
                pageSizeSelect: '#purchaseReturnsPageSizeSelect'
            },
            data,
            this.currentState.pageSize
        );
    }

    renderPagination(data) {
        if (!data) return;
        renderPaginationList('#purchaseReturnsPaginationList', data);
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
            ordering: false,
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
                    extend: 'csvHtml5',
                    text: '<i class="fas fa-file-csv me-2"></i>CSV',
                    className: 'dropdown-item',
                    title: 'Supplier Payment Vouchers Report',
                    bom: true,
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
                        const $b = $(win.document.body);
                        $b.css({
                            'font-size': '12pt',
                            background: '#fff',
                            '-webkit-print-color-adjust': 'exact',
                            'print-color-adjust': 'exact'
                        });

                        const $t = $b.find('table');
                        $t.css({
                            'font-size': 'inherit',
                            width: '100%',
                            'border-collapse': 'collapse'
                        });
                        $t.find('th,td').css({
                            border: '1px solid #dee2e6',
                            padding: '8px 10px',
                            'vertical-align': 'middle'
                        });
                        $t.find('thead th').css({
                            'background-color': '#4a148c',
                            color: '#fff',
                            'border-color': '#3a106d'
                        });
                        $t.find('tbody tr:nth-child(even) td').css('background-color', '#faf8ff');

                        $b.prepend(`<div style="text-align:right;margin-bottom:20px;font-size:10pt;color:#666;">Printed on: ${new Date().toLocaleDateString()}</div>`);
                    }
                }
            ],
            initComplete: function () {
                const api = this.api();
                wireExportMenu(api, '#supplierVouchersExportButtons', 'طباعة');
                $('.dt-buttons').hide();
            }
        });

        this.tableSorter = createTableSorter({
            tableId: 'supplierVouchersTable',
            tbodySelector: '#supplierVouchersTableBody'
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
                        <h5>${resources.noSupplierPaymentVouchersFound}</h5>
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
        updatePaginationCounters(
            {
                startItem: '#supplierVouchersStartItem',
                endItem: '#supplierVouchersEndItem',
                totalRecords: '#supplierVouchersTotalRecords',
                pageSizeSelect: '#supplierVouchersPageSizeSelect'
            },
            data,
            this.currentState.pageSize
        );
    }

    renderPagination(data) {
        if (!data) return;
        renderPaginationList('#supplierVouchersPaginationList', data);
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

    // Adjust balance functionality
    const currentBalance = window.CURRENT_BALANCE || 0;

    const getSignedAdjustmentAmount = (rawValue) => {
        const raw = (rawValue ?? '').toString().trim();
        const amount = parseFloat(raw);
        if (isNaN(amount) || amount === 0) return 0;
        return amount;
    };

    $('#adjustmentAmount').on('input', function () {
        const rawValue = $(this).val();
        const signedAmount = getSignedAdjustmentAmount(rawValue);
        if (signedAmount === 0) {
            $('#expectedResult').hide();
            return;
        }

        const newBalance = currentBalance + signedAmount;
        $('#expectedBalance').text(newBalance.toFixed(2));
        $('#expectedResult').show();
    });

    $('#adjustBalanceModal').on('hidden.bs.modal', function () {
        $('#adjustmentAmount').val('');
        $('#expectedResult').hide();
        $('#adjustmentAmountError').hide();
    });

    $('#confirmAdjustBalance').on('click', function () {
        const rawValue = $('#adjustmentAmount').val();
        const signedAmount = getSignedAdjustmentAmount(rawValue);

        if (signedAmount === 0) {
            $('#adjustmentAmountError').text(resources.enterPositiveAmount).show();
            return;
        }

        $('#adjustmentAmountError').hide();
        $('#confirmAdjustBalance').prop('disabled', true)
            .html(`<i class="fas fa-spinner fa-spin me-1"></i>${resources.savingInProgress}`);

        $.ajax({
            url: '/api/SupplierBalances/adjust-balance',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                supplierId: window.SUPPLIER_ID,
                amount: signedAmount
            }),
            success: (response) => {
                if (response?.success) {
                    $('#adjustBalanceModal').modal('hide');
                    alert.Success2?.(response.message);
                    setTimeout(() => location.reload(), 1000);
                } else {
                    alert.Error2?.(response.message);
                }
            },
            error: (xhr) => {
                const msg = xhr?.responseJSON?.message || resources.unexpectedError;
                alert.Error2?.(msg);
            },
            complete: () => {
                $('#confirmAdjustBalance').prop('disabled', false)
                    .html(`<i class="fas fa-save me-1"></i>${resources.saveBtn}`);
            }
        });
    });
});
