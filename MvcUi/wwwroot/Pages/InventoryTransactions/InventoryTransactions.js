class InventoryTransactionsPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            barcode: '',
            productId: null,  // ← Store productId
            warehouseId: null,
            createdByEmail: '',
            dateFrom: null,
            dateTo: null
        };

        this.dataTable = null;
        this.warehouses = [];
        this.dateFromPicker = null;
        this.dateToPicker = null;
        this.init();
    }

    async init() {
        console.log('Initializing InventoryTransactionsPagination...');

        // Get productId from the hidden input on the page
        const productId = $('#productIdSearch').val();
        if (productId) {
            this.currentState.productId = productId;
        }


        await this.loadAllFilters();
        this.initializeDatePickers();
        //this.loadData(this.currentState);
        this.renderTable([]); // Show empty state with message
        this.setupEventListeners();
        this.initializeTooltips();

        // Initialize DataTable AFTER first data load
        setTimeout(() => {
            this.initializeDataTable();
        }, 100);
    }

    async loadAllFilters() {
        try {
            // Load all filter data in parallel
            await Promise.all([
                this.loadWarehouses()
            ]);
        } catch (error) {
            console.error('Error loading filter data:', error);
        }
    }

    async loadWarehouses() {
        try {
            const response = await $.get('/api/Warehouses');
            console.log('Warehouses response:', response);
            if (response.success && response.data) {
                this.warehouses = response.data;
                this.populateWarehouseFilter();
            }
        } catch (error) {
            console.log('Warehouses loading failed - continuing without warehouses:', error);
            this.warehouses = [];
        }
    }



    populateWarehouseFilter() {
        const $warehouseFilter = $('#warehouseFilter');
        $warehouseFilter.empty();
        $warehouseFilter.append($('<option>', {
            value: '',
            text: '@ErpResources.AllWarehouses'
        }));

        this.warehouses.forEach(warehouse => {
            $warehouseFilter.append($('<option>', {
                value: warehouse.id,
                text: warehouse.Name || warehouse.name || 'Unknown'
            }));
        });
    }


    initializeDatePickers() {
        // Initialize Flatpickr date pickers
        this.dateFromPicker = flatpickr("#dateFromFilter", {
            dateFormat: "Y-m-d",
            maxDate: "today",
            onChange: (selectedDates, dateStr) => {
                this.currentState.dateFrom = dateStr || null;
                if (this.dateToPicker && dateStr) {
                    this.dateToPicker.set('minDate', dateStr);
                }
            }
        });

        this.dateToPicker = flatpickr("#dateToFilter", {
            dateFormat: "Y-m-d",
            maxDate: "today",
            onChange: (selectedDates, dateStr) => {
                this.currentState.dateTo = dateStr || null;
            }
        });
    }

    initializeDataTable() {
        // Initialize DataTable with export buttons
        this.dataTable = $('#inventoryTransactionsTable').DataTable({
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
                    targets: [0, 1, 2, 6, 7], // Product, Warehouse, Type, CreatedBy, Date columns
                    orderable: true
                },
                {
                    targets: [3, 4, 5], // Quantity, Cost, Total columns
                    orderable: true,
                    className: 'text-end'
                }
            ],

            // Set default sorting
            order: [[7, 'desc']], // Sort by date column descending by default

            // Configure export buttons
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel',
                    text: '<i class="fas fa-file-excel me-2"></i>Excel',
                    className: 'dropdown-item',
                    title: 'Inventory Transactions Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `InventoryTransactions_${date}`;
                    },
                    exportOptions: {
                        columns: ':visible',
                        format: {
                            body: function (data, row, column, node) {
                                // Clean up HTML for export
                                if (column === 0) {
                                    // Extract product name from complex HTML structure
                                    const $temp = $('<div>').html(data);
                                    const name = $temp.find('h6').text().trim();
                                    const barcode = $temp.find('small').text().trim();
                                    return barcode ? `${name} (${barcode})` : name || data;
                                }
                                if (column === 1) {
                                    // Extract warehouse name from badge
                                    const $temp = $('<div>').html(data);
                                    return $temp.find('.badge').text().trim() || data;
                                }
                                if (column === 2) {
                                    // Extract transaction type from badge
                                    const $temp = $('<div>').html(data);
                                    return $temp.find('.badge').text().trim() || data;
                                }
                                if (column === 3 || column === 4 || column === 5) {
                                    // Extract numeric values, remove formatting
                                    const $temp = $('<div>').html(data);
                                    const text = $temp.text().trim();
                                    return text.replace(/[^\d.-]/g, '') || data;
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
                    title: 'Inventory Transactions Report',
                    exportOptions: {
                        columns: ':visible',
                        format: {
                            body: function (data, row, column, node) {
                                // Same cleanup as Excel
                                if (column === 0) {
                                    const $temp = $('<div>').html(data);
                                    const name = $temp.find('h6').text().trim();
                                    const barcode = $temp.find('small').text().trim();
                                    return barcode ? `${name}\n${barcode}` : name || data;
                                }
                                if (column === 1) {
                                    const $temp = $('<div>').html(data);
                                    return $temp.find('.badge').text().trim() || data;
                                }
                                if (column === 2) {
                                    const $temp = $('<div>').html(data);
                                    return $temp.find('.badge').text().trim() || data;
                                }
                                if (column === 3 || column === 4 || column === 5) {
                                    const $temp = $('<div>').html(data);
                                    return $temp.text().trim() || data;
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

            // Move buttons to custom location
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

        // Enter key in search fields - trigger search
        $('#barcodeSearch, #createdBySearch').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });

        // REMOVED: Auto-search on filter changes
        // Now filters only update when search button is clicked

        // Add search button click handler
        $('#searchButton, .search-btn, [data-action="search"]').on('click', () => {
            this.handleSearch();
        });

        // Add clear filters button handler
        $('#clearFiltersButton, .clear-filters-btn, [data-action="clear"]').on('click', () => {
            this.clearFilters();
        });
    }

    handleSearch() {
        console.log('Handling search...');

        // Map the state correctly to match your DTO
        this.currentState = {
            ...this.currentState,
            barcode: $('#barcodeSearch').val().trim(),
            warehouseId: $('#warehouseFilter').val() || null,
            createdByEmail: $('#createdBySearch').val().trim(),
            dateFrom: this.dateFromPicker.selectedDates.length > 0 ? this.dateFromPicker.formatDate(this.dateFromPicker.selectedDates[0], 'Y-m-d') : null,
            dateTo: this.dateToPicker.selectedDates.length > 0 ? this.dateToPicker.formatDate(this.dateToPicker.selectedDates[0], 'Y-m-d') : null,
            pageNumber: 1
        };

        console.log('Search criteria:', this.currentState);
        this.loadData(this.currentState);
    }

    clearFilters() {
        console.log('Clearing filters...');
        $('#barcodeSearch').val('');
        $('#createdBySearch').val('');
        $('#warehouseFilter').val('');

        // Clear date pickers
        this.dateFromPicker.clear();
        this.dateToPicker.clear();

        this.currentState = {
            ...this.currentState,
            barcode: '',
            warehouseId: null,
            createdByEmail: '',
            dateFrom: null,
            dateTo: null,
            pageNumber: 1
        };
        //this.loadData(this.currentState);
    }

    loadData(state) {
        // Prepare criteria object to match your InventorySearchDto


        const criteria = {
            pageNumber: state.pageNumber,
            pageSize: state.pageSize,
            productId: state.productId,  // ← Add this line
            barcode: state.barcode || '',
            createdByEmail: state.createdByEmail || '',
            warehouseId: state.warehouseId,
            dateFrom: state.dateFrom,
            dateTo: state.dateTo
        };

        // Remove null values to avoid sending them to the API
        Object.keys(criteria).forEach(key => {
            if (criteria[key] === null || criteria[key] === '') {
                delete criteria[key];
            }
        });

        console.log('API request criteria:', criteria);

        // Show loading overlay
        $('#loadingOverlay').show();

        $.ajax({
            url: '/api/InventoryTransactions/search',
            type: 'GET',
            data: criteria,
            success: (response) => {
                console.log('API Response:', response);

                let actualData = response;
                let items = [];

                // Handle your specific API response structure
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
                console.error('XHR:', xhr);

                let errorMessage = 'Failed to load inventory transactions';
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
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(errorMessage);
                } else {
                    alert(errorMessage);
                }
            },
            complete: () => {
                // Hide loading overlay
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
                            <h5>No transactions found</h5>
                            <p class="mb-0">Try adjusting your search or filter criteria</p>
                        </div>
                    </td>
                </tr>
            `);
            return;
        }

        items.forEach((transaction) => {
            // Extract transaction data with fallbacks
            const transactionId = transaction.InventoryTransactionId || transaction.inventoryTransactionId;
            const productId = transaction.ProductId || transaction.productId;
            const productTitle = transaction.Title || transaction.title;
            const warehouseId = transaction.WarehouseId || transaction.warehouseId;
            const barCode = transaction.BarCode || transaction.barCode || 'N/A';
            const warehouseName = transaction.WarehousesName || transaction.warehousesName || transaction.WarehouseNameEn || transaction.warehouseNameEn || 'Unknown';
            const transactionType = transaction.Type !== undefined ? transaction.Type : transaction.type;
            const quantity = transaction.Quantity || transaction.quantity || 0;
            const costPerUnit = transaction.PurchasePrice || transaction.purchasePrice || 0;
            const totalCost = quantity * costPerUnit;
            const createdBy = transaction.CreatedByEmail || transaction.createdByEmail || 'System';
            const createdDate = transaction.CreatedDateUtc || transaction.createdDateUtc;

            // Format date
            const formattedDate = createdDate ? new Date(createdDate).toLocaleDateString() + ' ' + new Date(createdDate).toLocaleTimeString() : '-';

            // Get transaction type info
            const typeInfo = transactionTypes[transactionType] || { name: 'Unknown', class: 'badge-secondary', icon: 'fa-question' };

            // Determine quantity styling
            const quantityClass = quantity >= 0 ? 'quantity-positive' : 'quantity-negative';
            const quantityIcon = quantity >= 0 ? 'fa-plus' : 'fa-minus';

            const row = `
                <tr>
                    <td>
                        <div class="d-flex align-items-center">
                            <div class="avatar avatar-sm me-3">
                                <span class="avatar-initial rounded bg-label-primary"><i class="fas fa-box"></i></span>
                            </div>
                            <div>
                                <h6 class="mb-0">${productTitle}</h6>
                                <small class="text-muted">${barCode}</small>
                            </div>
                        </div>
                    </td>
                    <td>
                        <span class="text-bold">${warehouseName}</span>
                    </td>
                    <td>
                        <div class="d-flex align-items-center">
                            <i class="fas ${typeInfo.icon} me-2"></i>
                            <span class="badge ${typeInfo.class}">${typeInfo.name}</span>
                        </div>
                    </td>
                    <td class="text-end">
                        <div class="d-flex align-items-center justify-content-end">
                            <i class="fas ${quantityIcon} ${quantityClass} me-1" style="font-size: 10px;"></i>
                            <span class="${quantityClass}">${Math.abs(parseFloat(quantity)).toFixed(1)}</span>
                        </div>
                    </td>
                    <td class="text-end cost">${parseFloat(costPerUnit).toFixed(2)}</td>
                    <td class="text-end cost">${parseFloat(totalCost).toFixed(2)}</td>
                    <td>
                        <div class="d-flex align-items-center">
                            <div class="avatar avatar-xs me-2">
                                <span class="avatar-initial rounded-circle bg-label-info">${createdBy.charAt(0).toUpperCase()}</span>
                            </div>
                            <span class="text-truncate" style="max-width: 120px;" title="${createdBy}">${createdBy}</span>
                        </div>
                    </td>
                    <td>
                        <div class="text-muted">
                            <div>${formattedDate.split(' ')[0]}</div>
                            <small>${formattedDate.split(' ')[1]}</small>
                        </div>
                    </td>
                </tr>
            `;

            $tableBody.append(row);
        });

        // Re-initialize tooltips
        this.initializeTooltips();
    }


    updateResultsSummary(data) {
        const totalRecords = data.TotalRecords || data.totalRecords || 0;
        const summaryText = totalRecords === 0 ? 'No results found' : `${resources.show} ${totalRecords} ${resources.transactions}`;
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
    if (inventoryTransactionsPagination) {
        inventoryTransactionsPagination.handleSearch();
    }
}

function clearFilters() {
    if (inventoryTransactionsPagination) {
        inventoryTransactionsPagination.clearFilters();
    }
}

// Initialize when DOM is ready
let inventoryTransactionsPagination;

$(document).ready(() => {
    console.log('DOM ready, initializing InventoryTransactionsPagination...');
    inventoryTransactionsPagination = new InventoryTransactionsPagination();

    // Delegate pagination clicks
    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber)) {
            inventoryTransactionsPagination.currentState.pageNumber = pageNumber;
            inventoryTransactionsPagination.loadData(inventoryTransactionsPagination.currentState);
        }
    });
});