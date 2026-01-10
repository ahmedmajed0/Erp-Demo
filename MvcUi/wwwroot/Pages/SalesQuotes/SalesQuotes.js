class SalesQuotesPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            searchTerm: null,
            warehouseId: null,
            status: null,
            referenceCode: null,
            startDate: null,
            endDate: null
        };

        this.dataTable = null;
        this.warehouses = [];
        this.init();
    }

    async init() {
        console.log('Initializing SalesQuotesPagination...');
        await this.loadWarehouses();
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

    async loadWarehouses() {
        try {
            const response = await $.get('/api/Warehouses');
            if (response.success && response.data) {
                this.warehouses = response.data;
                this.populateWarehouseFilter();
            }
        } catch (error) {
            console.log('Warehouses loading optional - continuing without warehouses:', error);
            this.warehouses = [];
        }
    }

    populateWarehouseFilter() {
        const $warehouseFilter = $('#warehouseFilter');

        this.warehouses.forEach(warehouse => {
            const name = warehouse.Name || warehouse.name || 'Unknown';
            const id = warehouse.Id || warehouse.id;
            $warehouseFilter.append($('<option>', {
                value: id,
                text: name
            }));
        });
    }

    initializeTooltips() {
        $('[data-bs-toggle="tooltip"]').tooltip();
    }

    initializeDataTable() {
        this.dataTable = $('#salesQuotesTable').DataTable({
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
                    targets: [0, 1, 2, 3, 4, 5, 6],
                    orderable: true,
                    className: 'text-center'
                },
                {
                    targets: 7,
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
                    title: 'Sales Quotes Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `SalesQuotes_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Sales Quotes Report',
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

        $('#searchTermFilter, #warehouseFilter, #statusFilter, #referenceCodeFilter, #dateFromFilter, #dateToFilter').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });
    }

    handleSearch() {
        const searchTerm = $('#searchTermFilter').val();
        const warehouseId = $('#warehouseFilter').val();
        const statusValue = $('#statusFilter').val();
        const referenceCode = $('#referenceCodeFilter').val();
        const dateFromValue = $('#dateFromFilter').val();
        const dateToValue = $('#dateToFilter').val();

        this.currentState = {
            ...this.currentState,
            searchTerm: searchTerm || null,
            warehouseId: warehouseId || null,
            status: statusValue !== '' ? parseInt(statusValue) : null,
            referenceCode: referenceCode || null,
            startDate: dateFromValue || null,
            endDate: dateToValue || null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    clearFilters() {
        $('#searchTermFilter').val('');
        $('#warehouseFilter').val('');
        $('#statusFilter').val('');
        $('#referenceCodeFilter').val('');
        $('#dateFromFilter').val('');
        $('#dateToFilter').val('');

        this.currentState = {
            ...this.currentState,
            searchTerm: null,
            warehouseId: null,
            status: null,
            referenceCode: null,
            startDate: null,
            endDate: null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    loadData(state) {
        const criteria = {
            pageNumber: state.pageNumber,
            pageSize: state.pageSize,
            searchTerm: state.searchTerm,
            warehouseId: state.warehouseId,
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

        console.log('SalesQuotes search criteria:', criteria);

        $('#loadingOverlay').show();

        $.ajax({
            url: '/api/SalesQuotes/search',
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
                console.error('Error loading sales quotes:', error);
                let errorMessage = 'Failed to load sales quotes';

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

    async approveSalesQuote(id) {
        if (!id) {
            console.error('Invalid sales quote ID');
            return;
        }

        const self = this;

        if (typeof alert !== 'undefined' && alert.ApproveSQConfirmation) {
            alert.ApproveSQConfirmation(function (result) {
                if (result) {
                    self.executeApprove(id);
                }
            });
        } else {
            if (confirm('Are you sure you want to approve this sales quote?')) {
                self.executeApprove(id);
            }
        }
    }

    async executeApprove(id) {
        try {
            $('#loadingOverlay').show();

            const response = await $.ajax({
                url: '/api/SalesQuotes/approve',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(id)
            });

            if (response.success) {
                if (typeof alert !== 'undefined' && alert.Success2) {
                    alert.Success2(response.message || 'Sales quote approved successfully');
                } else {
                    alert(response.message || 'Sales quote approved successfully');
                }

                this.loadData(this.currentState);
            } else {
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(response.message || 'Failed to approve sales quote');
                } else {
                    alert(response.message || 'Failed to approve sales quote');
                }
            }
        } catch (error) {
            console.error('Error approving sales quote:', error);

            let errorMessage = 'Failed to approve sales quote';
            if (error.responseJSON) {
                errorMessage = error.responseJSON.message || error.responseJSON.Message || errorMessage;
            }

            if (typeof alert !== 'undefined' && alert.Error2) {
                alert.Error2(errorMessage);
            } else {
                alert(errorMessage);
            }
        } finally {
            $('#loadingOverlay').hide();
        }
    }

    async convertToSalesInvoice(id) {
        if (!id) {
            console.error('Invalid sales quote ID');
            return;
        }

        const self = this;

        if (typeof alert !== 'undefined' && alert.ConvertToSalesInvoiceConfirmation) {
            alert.ConvertToSalesInvoiceConfirmation(function (result) {
                if (result) {
                    self.executeConvertToSalesInvoice(id);
                }
            });
        } else {
            if (confirm('Are you sure you want to convert this sales quote to sales invoice?')) {
                self.executeConvertToSalesInvoice(id);
            }
        }
    }

    async executeConvertToSalesInvoice(id) {
        try {
            $('#loadingOverlay').show();

            const response = await $.ajax({
                url: '/api/SalesQuotes/ConvertToSalesInvoice',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(id)
            });

            if (response.success) {
                if (typeof alert !== 'undefined' && alert.Success2) {
                    alert.Success2(response.message || 'Converted successfully');
                } else {
                    alert(response.message || 'Converted successfully');
                }

                this.loadData(this.currentState);
            } else {
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(response.message || 'Failed to convert');
                } else {
                    alert(response.message || 'Failed to convert');
                }
            }
        } catch (error) {
            console.error('Error converting sales quote to sales invoice:', error);

            let errorMessage = 'Failed to convert';
            if (error.responseJSON) {
                errorMessage = error.responseJSON.message || error.responseJSON.Message || errorMessage;
            } else if (error.responseText) {
                try {
                    const errorResponse = JSON.parse(error.responseText);
                    errorMessage = errorResponse.message || errorResponse.Message || errorMessage;
                } catch (e) {
                    errorMessage = error.responseText;
                }
            }

            if (typeof alert !== 'undefined' && alert.Error2) {
                alert.Error2(errorMessage);
            } else {
                alert(errorMessage);
            }
        } finally {
            $('#loadingOverlay').hide();
        }
    }

    async deleteSalesQuote(id) {
        if (!id) {
            console.error('Invalid sales quote ID');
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
            if (confirm('Are you sure you want to delete this sales quote? This action cannot be undone.')) {
                self.executeDelete(id);
            }
        }
    }

    async executeDelete(id) {
        try {
            $('#loadingOverlay').show();

            const response = await $.ajax({
                url: '/api/SalesQuotes/delete',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(id)
            });

            if (response.success) {
                if (typeof alert !== 'undefined' && alert.Success2) {
                    alert.Success2(response.message || 'Sales quote deleted successfully');
                } else {
                    alert(response.message || 'Sales quote deleted successfully');
                }

                this.loadData(this.currentState);
            } else {
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(response.message || 'Failed to delete sales quote');
                } else {
                    alert(response.message || 'Failed to delete sales quote');
                }
            }
        } catch (error) {
            console.error('Error deleting sales quote:', error);

            let errorMessage = 'Failed to delete sales quote';
            if (error.responseJSON) {
                errorMessage = error.responseJSON.message || error.responseJSON.Message || errorMessage;
            }

            if (typeof alert !== 'undefined' && alert.Error2) {
                alert.Error2(errorMessage);
            } else {
                alert(errorMessage);
            }
        } finally {
            $('#loadingOverlay').hide();
        }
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
                        <h5>No sales quotes found</h5>
                        <p class="mb-0">Try adjusting your search or filter</p>
                    </div>
                </td>
            </tr>
        `);
            return;
        }

        items.forEach((sq) => {
            const id = sq.Id || sq.id;
            const referenceCode = sq.ReferenceCode || sq.referenceCode || '-';
            const customerName = sq.CustomerName || sq.customerName || '-';
            const notes = sq.Notes || sq.notes || '-';

            const issueDate = sq.IssueDate || sq.issueDate;
            const dueDate = sq.DueDate || sq.dueDate;
            const formattedIssue = issueDate ? new Date(issueDate).toLocaleDateString() : '-';
            const formattedDue = dueDate ? new Date(dueDate).toLocaleDateString() : '-';

            const netTotal = (sq.NetTotal != null ? sq.NetTotal : sq.netTotal);
            const netTotalText = (netTotal != null) ? Number(netTotal).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';

            const status = sq.Status !== undefined ? sq.Status : sq.status;
            const statusText = sq.StatusText || sq.statusText ;

            let statusClass = '';
            switch (status) {
                case 1:
                    statusClass = 'badge bg-label-warning rounded-pill';
                    break;
                case 2:
                    statusClass = 'badge bg-label-success rounded-pill';
                    break;
                case 3:
                    statusClass = 'badge bg-label-primary rounded-pill';
                    break;
                case 4:
                    statusClass = 'badge bg-label-danger rounded-pill';
                    break;
                default:
                    statusClass = 'badge bg-label-secondary rounded-pill';
                    break;
            }

            const showApprove = (status === 1);
            const showDelete = (status === 1);
            const showEdit = (status === 1);
            const showConvertToInvoice = (status === 2);

            const approveButton = showApprove
                ? `
            <button class="btn btn-sm btn-success approve-btn" data-id="${id}"
               data-bs-toggle="tooltip" title="Approve">
                <i class="fas fa-check"></i>
            </button>
        `
                : '';

            const convertToInvoiceButton = showConvertToInvoice
                ? `
            <button class="btn btn-sm btn-warning convert-to-invoice-btn" data-id="${id}"
               data-bs-toggle="tooltip" title="Convert To Sales Invoice">
                <i class="fas fa-file-invoice"></i>
            </button>
        `
                : '';

            const deleteButton = showDelete
                ? `
            <button class="btn btn-sm btn-danger delete-btn" data-id="${id}"
               data-bs-toggle="tooltip" title="Delete">
                <i class="fas fa-trash"></i>
            </button>
        `
                : '';

            const editButton = showEdit
                ? `
                        <a class="btn btn-sm btn-primary" href="/Dashboard/SalesQuotes/Edit?id=${id}"
                           data-bs-toggle="tooltip" title="Edit">
                            <i class="fas fa-edit"></i>
                        </a>
        `
                : '';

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
                <td class="text-center">${customerName}</td>
                <td class="text-center"><span class="${statusClass}">${statusText}</span></td>
                <td class="text-center">${netTotalText}</td>
                <td class="text-center">${notes}</td>
                <td class="text-center">
                    <div class="d-flex gap-1 justify-content-center">
                        ${approveButton}
                        ${convertToInvoiceButton}
                        ${editButton}
                        <a class="btn btn-sm btn-info view-product" href="/Dashboard/SalesQuotes/View?id=${id}"
                           data-bs-toggle="tooltip" title="View">
                            <i class="fas fa-eye"></i>
                        </a>
                        ${printButton}
                        ${deleteButton}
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
    if (salesQuotesPagination) {
        salesQuotesPagination.handleSearch();
    }
}

function clearFilters() {
    if (salesQuotesPagination) {
        salesQuotesPagination.clearFilters();
    }
}

let salesQuotesPagination;

$(document).ready(() => {
    console.log('DOM ready, initializing SalesQuotesPagination...');
    salesQuotesPagination = new SalesQuotesPagination();

    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber)) {
            salesQuotesPagination.currentState.pageNumber = pageNumber;
            salesQuotesPagination.loadData(salesQuotesPagination.currentState);
        }
    });

    $(document).on('click', '.approve-btn', function (e) {
        e.preventDefault();
        e.stopPropagation();
        const id = $(this).data('id');
        console.log('Approve button clicked, ID:', id);
        if (id) {
            salesQuotesPagination.approveSalesQuote(id);
        }
    });

    $(document).on('click', '.convert-to-invoice-btn', function (e) {
        e.preventDefault();
        e.stopPropagation();
        const id = $(this).data('id');
        console.log('Convert to invoice button clicked, ID:', id);
        if (id) {
            salesQuotesPagination.convertToSalesInvoice(id);
        }
    });

    $(document).on('click', '.delete-btn', function (e) {
        e.preventDefault();
        e.stopPropagation();
        const id = $(this).data('id');
        console.log('Delete button clicked, ID:', id);
        if (id) {
            salesQuotesPagination.deleteSalesQuote(id);
        }
    });

    // Print button (open preview then print)
    $(document).on('click', '.print-btn', function (e) {
        e.preventDefault();
        e.stopPropagation();

        const id = $(this).data('id');
        if (!id) return;

        const printUrl = `/Dashboard/SalesQuotes/View?id=${id}`;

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
