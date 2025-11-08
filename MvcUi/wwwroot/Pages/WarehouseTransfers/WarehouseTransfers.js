class WarehouseTransfersPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            transferCode: '',
            sourceId: null,
            destinationId: null,
            startDate: null,
            endDate: null,
            status: null
        };

        this.dataTable = null;
        this.warehouses = [];
        this.init();
    }

    async init() {
        console.log('Initializing WarehouseTransfersPagination...');
        await this.loadWarehouses();
        this.initializeDatePickers();
        this.loadData(this.currentState);
        this.setupEventListeners();
        this.initializeTooltips();

        // Initialize DataTable AFTER first data load
        setTimeout(() => {
            this.initializeDataTable();
        }, 100);
    }

    initializeDatePickers() {
        // Initialize Flatpickr for date filters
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

    initializeDataTable() {
        // Initialize DataTable with export buttons - same pattern as products
        this.dataTable = $('#productsTable').DataTable({
            // Disable DataTables' built-in features since you're handling them manually
            paging: false,
            searching: false,
            info: false,
            ordering: true,
            processing: false,
            serverSide: false,
            retrieve: true,
            destroy: true,

            // Configure column definitions for proper sorting
            columnDefs: [
                {
                    targets: [0], // # column
                    orderable: true,
                    className: 'text-center'
                },
                {
                    targets: [1, 2], // Warehouse columns
                    orderable: true,
                    className: 'text-center'
                },
                {
                    targets: [3, 4, 5], // Date, Status, CreatedBy columns
                    orderable: true,
                    className: 'text-center'
                },
                {
                    targets: 6, // Actions column  
                    orderable: false,
                    className: 'text-center no-sort'
                }
            ],

            // Set default sorting
            order: [[0, 'desc']], // Sort by date descending by default

            // Configure buttons - same as products
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel',
                    text: '<i class="fas fa-file-excel me-2"></i>Excel',
                    className: 'dropdown-item',
                    title: 'Warehouse Transfers Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `WarehouseTransfers_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)', // Exclude actions column
                        format: {
                            body: function (data, row, column, node) {
                                // Clean up HTML for export
                                if (column === 1 || column === 2) {
                                    // Extract warehouse name from badge/span
                                    const $temp = $('<div>').html(data);
                                    return $temp.text().trim() || data;
                                }
                                if (column === 4) {
                                    // Extract status from badge
                                    const $temp = $('<div>').html(data);
                                    return $temp.find('.badge').text().trim() || data;
                                }
                                return data;
                            }
                        }
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Warehouse Transfers Report',
                    exportOptions: {
                        columns: ':not(:last-child)', // Exclude actions column
                        format: {
                            body: function (data, row, column, node) {
                                // Same cleanup as Excel
                                if (column === 1 || column === 2) {
                                    const $temp = $('<div>').html(data);
                                    return $temp.text().trim() || data;
                                }
                                if (column === 4) {
                                    const $temp = $('<div>').html(data);
                                    return $temp.find('.badge').text().trim() || data;
                                }
                                return data;
                            }
                        }
                    },
                    customize: function (win) {
                        $(win.document.body).css('font-size', '12pt');
                        $(win.document.body).find('table').addClass('compact').css('font-size', 'inherit');

                        // Add header
                        $(win.document.body).prepend(
                            '<div style="text-align: right; margin-bottom: 20px; font-size: 10pt; color: #666;">' +
                            'Printed on: ' + new Date().toLocaleDateString() +
                            '</div>'
                        );
                    }
                }
            ],

            // Move buttons to your custom location
            initComplete: function () {
                // Move buttons to the dropdown menu
                $('.dt-buttons button').each(function () {
                    const $button = $(this);
                    const $listItem = $('<li></li>');

                    // Convert button to dropdown item
                    $button.removeClass('btn btn-outline-success btn-sm btn-outline-primary btn-sm')
                        .addClass('dropdown-item');

                    $listItem.append($button);
                    $('#exportButtons').append($listItem);
                });

                // Hide the original buttons container
                $('.dt-buttons').hide();
            }
        });
    }

    async loadWarehouses() {
        try {
            const response = await $.get('/api/Warehouses');
            console.log('Warehouses response:', response);
            if (response.success && response.data) {
                this.warehouses = response.data;
                this.populateWarehouseFilters();
            }
        } catch (error) {
            console.log('Warehouses loading optional - continuing without warehouses:', error);
            this.warehouses = [];
        }
    }

    populateWarehouseFilters() {
        const $sourceFilter = $('#sourceFilter');
        const $destinationFilter = $('#destinationeFilter');
        
        // Populate source filter
        this.warehouses.forEach(warehouse => {
            const warehouseName = warehouse.Name || warehouse.name ||  'Unknown';
            $sourceFilter.append($('<option>', {
                value: warehouse.Id || warehouse.id,
                text: warehouseName
            }));
        });

        // Populate destination filter
        this.warehouses.forEach(warehouse => {
            const warehouseName = warehouse.Name || warehouse.name || 'Unknown';
            $destinationFilter.append($('<option>', {
                value: warehouse.Id || warehouse.id,
                text: warehouseName
            }));
        });
    }

    initializeTooltips() {
        $('[data-bs-toggle="tooltip"]').tooltip();
    }

    setupEventListeners() {
        // Page size change
        $('#pageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = parseInt($(e.target).val());
            this.currentState.pageNumber = 1;
            console.log('Page size changed to:', this.currentState.pageSize);
            this.loadData(this.currentState);
        });

        // Enter key in search fields
        $('#transferCodeSearch').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });

        // Add event delegation for edit and delete buttons
        $(document).on('click', '.recieve-transfer', (e) => {
            e.preventDefault();
            const transferId = $(e.currentTarget).data('transfer-id');
            this.handleRecieve(transferId);
        });

        $(document).on('click', '.delete-transfer', (e) => {
            e.preventDefault();
            const transferId = $(e.currentTarget).data('transfer-id');
            this.handleDelete(transferId);
        });

        $(document).on('click', '.view-transfer', (e) => {
            e.preventDefault();
            const transferId = $(e.currentTarget).data('transfer-id');
            this.handleView(transferId);
        });
    }

    handleRecieve(transferId) {
        const self = this;

        // ? Use confirmation pattern like delete
        if (typeof alert !== 'undefined' && alert.ReceiveConfirmation) {
            alert.ReceiveConfirmation(function (result) {
                if (result) {
                    self.executeReceive(transferId);
                }
            });
        } else {
            // Fallback confirmation
            if (confirm('Are you sure you want to receive this transfer?')) {
                self.executeReceive(transferId);
            }
        }
    }

    // ? Add new executeReceive method (same pattern as executeDelete)
    executeReceive(transferId) {
        const self = this;

        // Show loading state
        const receiveBtn = $(`button.recieve-transfer[data-transfer-id="${transferId}"]`);
        const originalBtnText = receiveBtn.html();
        receiveBtn.prop('disabled', true);
        receiveBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>');

        // Call receive API
        $.ajax({
            url: '/api/WarehouseTransfers/receive',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(transferId),
            success: function (response) {
                if (response.success) {
                    if (typeof alert !== 'undefined' && alert.Success2) {
                        alert.Success2(response.message);
                    } else {
                        alert('Transfer received successfully');
                    }
                    self.loadData(self.currentState);
                } else {
                    if (typeof alert !== 'undefined' && alert.Error2) {
                        alert.Error2(response.message || 'Failed to receive transfer');
                    } else {
                        alert(response.message || 'Failed to receive transfer');
                    }
                }
            },
            error: function (xhr) {
                let errorMessage = 'Failed to receive transfer';
                if (xhr.responseText) {
                    try {
                        const response = JSON.parse(xhr.responseText);
                        errorMessage = response.message || errorMessage;
                    } catch (e) {
                        errorMessage = xhr.responseText;
                    }
                }
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(errorMessage);
                } else {
                    alert(errorMessage);
                }
            },
            complete: function () {
                receiveBtn.prop('disabled', false).html(originalBtnText);
            }
        });
    }

    handleView(transferId) {
        window.location.href = `/Dashboard/WarehouseTransfers/Details?id=${transferId}`;
    }

    handleDelete(transferId) {
        const self = this;

        // Use same confirmation pattern as products
        if (typeof alert !== 'undefined' && alert.DeleteConfirmation) {
            alert.DeleteConfirmation(function (result) {
                if (result) {
                    self.executeDelete(transferId);
                }
            });
        } else {
            // Fallback confirmation
            if (confirm('Are you sure you want to delete this transfer?')) {
                self.executeDelete(transferId);
            }
        }
    }

    executeDelete(transferId) {
        const self = this;

        // Show loading state
        const deleteBtn = $(`button.delete-transfer[data-transfer-id="${transferId}"]`);
        const originalBtnText = deleteBtn.html();
        deleteBtn.prop('disabled', true);
        deleteBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>');

        // Call delete API - similar pattern as products
        $.ajax({
            url: '/api/WarehouseTransfers/delete',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(transferId),
            success: function (response) {
                if (response.success) {
                    if (typeof alert !== 'undefined' && alert.Success2) {
                        alert.Success2(response.message);
                    } else {
                        alert('Transfer deleted successfully');
                    }
                    self.loadData(self.currentState);
                } else {
                    if (typeof alert !== 'undefined' && alert.Error2) {
                        alert.Error2(response.message || 'Failed to delete transfer');
                    } else {
                        alert(response.message || 'Failed to delete transfer');
                    }
                }
            },
            error: function (xhr) {
                let errorMessage = 'Failed to delete transfer';
                if (xhr.responseText) {
                    try {
                        const response = JSON.parse(xhr.responseText);
                        errorMessage = response.message || errorMessage;
                    } catch (e) {
                        errorMessage = xhr.responseText;
                    }
                }
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(errorMessage);
                } else {
                    alert(errorMessage);
                }
            },
            complete: function () {
                deleteBtn.prop('disabled', false).html(originalBtnText);
            }
        });
    }

    handleSearch() {
        console.log('Handling search...');

        const sourceValue = $('#sourceFilter').val();
        const destinationValue = $('#destinationeFilter').val();
        const dateFromValue = $('#dateFromFilter').val();
        const dateToValue = $('#dateToFilter').val();

        console.log('Search values:', {
            transferCode: $('#transferCodeSearch').val(),
            sourceId: sourceValue,
            destinationId: destinationValue,
            startDate: dateFromValue,
            endDate: dateToValue
        });

        this.currentState = {
            ...this.currentState,
            transferCode: $('#transferCodeSearch').val().trim(),
            sourceId: sourceValue || null,
            destinationId: destinationValue || null,
            startDate: dateFromValue || null,
            endDate: dateToValue || null,
            pageNumber: 1
        };
        console.log('Search criteria:', this.currentState);
        this.loadData(this.currentState);
    }

    clearFilters() {
        console.log('Clearing filters...');
        $('#transferCodeSearch').val('');
        $('#sourceFilter').val('');
        $('#destinationeFilter').val('');
        $('#dateFromFilter').val('');
        $('#dateToFilter').val('');

        // Reset date pickers
        if (typeof flatpickr !== 'undefined') {
            const dateFrom = flatpickr('#dateFromFilter');
            const dateTo = flatpickr('#dateToFilter');
            if (dateFrom) dateFrom.clear();
            if (dateTo) dateTo.clear();
        }

        this.currentState = {
            ...this.currentState,
            transferCode: '',
            sourceId: null,
            destinationId: null,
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
            searchTerm: state.transferCode || '',
            sourceId: state.sourceId,
            destinationId: state.destinationId,
            startDate: state.startDate,
            endDate: state.endDate
        };

        // Use AJAX pattern exactly like products
        $.ajax({
            url: '/api/WarehouseTransfers/search',
            type: 'GET',
            data: criteria,
            success: (response) => {
                let actualData = response;
                let items = [];

                // Handle response based on your API structure
                if (response.success && response.data) {
                    if (response.data.Items) {
                        items = response.data.Items;
                        actualData = response.data;
                    } else if (response.data.items) {
                        items = response.data.items;
                        actualData = response.data;
                    }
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
                } else {
                    items = [];
                }

                this.renderTable(items);
                if (actualData) {
                    this.renderPagination(actualData);
                    this.updateCounters(actualData);
                    this.updateResultsSummary(actualData);
                }

                // Update DataTable data if it exists
                if (this.dataTable) {
                    this.dataTable.clear();
                    this.dataTable.rows.add($('#dataTableBody tr')).draw(false);
                }
            },
            error: (xhr, status, error) => {
                console.error('Error loading data:', error);
                let errorMessage = 'Failed to load transfers';
                if (xhr.responseText) {
                    try {
                        const errorResponse = JSON.parse(xhr.responseText);
                        errorMessage = errorResponse.message || errorMessage;
                    } catch (e) {
                        errorMessage = xhr.responseText;
                    }
                }

                this.renderTable([]);
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(errorMessage);
                } else {
                    alert(errorMessage);
                }
            }
        });
    }



    formatDate(dateString) {
        if (!dateString) return '-';
        try {
            const date = new Date(dateString);
            return date.toLocaleDateString();
        } catch (e) {
            return dateString;
        }
    }

    renderTable(items) {
        const $tableBody = $('#dataTableBody');
        $tableBody.empty();

        if (!items || items.length === 0) {
            $tableBody.append(`
                <tr>
                    <td colspan="7" class="text-center py-4">
                        <div class="d-flex flex-column align-items-center text-muted">
                            <i class="bx bx-search-alt fs-1 mb-2"></i>
                            <h5>No transfers found</h5>
                            <p class="mb-0">Try adjusting your search or filter</p>
                        </div>
                    </td>
                </tr>
            `);
            return;
        }

        items.forEach((transfer, index) => {
            // Try different property name combinations
            const transferId = transfer.TransferId || transfer.transferId;
            const transferNumber = transfer.TransferNumber || transfer.transferNumber || '';
            const sourceName = transfer.SourceNameEn || transfer.sourceNameEn || transfer.SourceNameAr || transfer.sourceNameAr || '-';
            const destinationName = transfer.DestinationNameEn || transfer.destinationNameEn || transfer.DestinationNameAr || transfer.destinationNameAr || '-';
            const transferDate = transfer.TransferDateLocal || transfer.transferDateLocal ;
            const statusText = transfer.statusText || transfer.StatusText;
            const status = transfer.status || transfer.Status;
            const createdBy = transfer.CreatedByEmail || transfer.createdByEmail || '-';

            //  Determine class based on status
            let statusClass = '';
            switch (status) {
                case 'InProgress':
                case 1:
                    statusClass = 'badge bg-label-warning rounded-pill';
                    break;
                case 'Received':
                case 2:
                    statusClass = 'badge bg-label-success rounded-pill';
                    break;
                case 'Cancelled':
                case 3:
                    statusClass = 'badge bg-label-warning rounded-pill';
                    break;
                default:
                    statusClass = '';
                    break;
            }

            //  Conditionally show receive button only for InProgress status
            const receiveButton = (status === 'InProgress' || status === 1) ? `
        <button class="btn btn-sm btn-success recieve-transfer" data-transfer-id="${transferId}"
                data-bs-toggle="tooltip" title="Receive">
            <i class="fas fa-check"></i>
        </button>
    ` : '';

            const actionColumn = `
                <div class="d-flex gap-1 ">
            ${receiveButton}
                    <button class="btn btn-sm btn-info view-transfer" data-transfer-id="${transferId}"
                            data-bs-toggle="tooltip" title="View">
                        <i class="fas fa-eye"></i>
                    </button>
                    <button class="btn btn-sm btn-danger delete-transfer" data-transfer-id="${transferId}"
                            data-bs-toggle="tooltip" title="Delete">
                        <i class="fas fa-trash"></i>
                    </button>
                </div>
            `;

            const row = `
                <tr>
                    <td class="text-nowrap">${transferNumber}</td>
                    <td>${sourceName}</td>
                    <td>${destinationName}</td>
                    <td class="text-end">${this.formatDate(transferDate)}</td>
                    <td class="text-end"> <span class="${statusClass}">${statusText}</span></td>
                    <td class="text-end">${createdBy}</td>
                    <td class="text-center">${actionColumn}</td>
                </tr>
            `;

            $tableBody.append(row);
        });

        // Re-initialize tooltips
        this.initializeTooltips();
    }

    updateResultsSummary(data) {
        const totalRecords = data.TotalRecords || data.totalRecords || 0;
        const summaryText = totalRecords === 0 ? ` ${totalRecords} ` : ` ${totalRecords} `;
        $('#resultsSummary').text(summaryText);
    }

    updateCounters(data) {
        const pageNumber = data.PageNumber || data.pageNumber || 1;
        const pageSize = data.PageSize || data.pageSize || 10;
        const totalRecords = data.TotalRecords || data.totalRecords || 0;

        const startItem = ((pageNumber - 1) * pageSize) + 1;
        const endItem = Math.min(pageNumber * pageSize, totalRecords);

        $('#startItem').text(startItem);
        $('#endItem').text(endItem);
        $('#totalRecords').text(totalRecords.toLocaleString());
        $('#pageSizeSelect').val(pageSize);
    }

    renderPagination(data) {
        const $paginationList = $('#paginationList');
        $paginationList.empty();

        const pageNumber = data.PageNumber || data.pageNumber || 1;
        const totalPages = data.TotalPages || data.totalPages || 1;

        if (!data || totalPages <= 1) return;

        // Previous button
        const prevDisabled = pageNumber <= 1 ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item prev ${prevDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber - 1}"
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
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber + 1}"
                   ${nextDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);
    }
}

// Global functions for compatibility
function handleSearch() {
    if (warehouseTransfersPagination) {
        warehouseTransfersPagination.handleSearch();
    }
}

function clearFilters() {
    if (warehouseTransfersPagination) {
        warehouseTransfersPagination.clearFilters();
    }
}

// Initialize when DOM is ready
let warehouseTransfersPagination;

$(document).ready(() => {
    console.log('DOM ready, initializing WarehouseTransfersPagination...');
    warehouseTransfersPagination = new WarehouseTransfersPagination();

    // Delegate pagination clicks
    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber)) {
            warehouseTransfersPagination.currentState.pageNumber = pageNumber;
            warehouseTransfersPagination.loadData(warehouseTransfersPagination.currentState);
        }
    });
});

