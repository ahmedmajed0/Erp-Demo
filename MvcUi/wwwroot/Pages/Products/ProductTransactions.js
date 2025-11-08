class InventoryTransactionsPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            productId: null,
            barcode: '',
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

        // Get product ID from hidden input
        const productIdInput = document.getElementById('productIdSearch');
        if (productIdInput && productIdInput.value) {
            this.currentState.productId = productIdInput.value;
            console.log('Product ID from hidden input:', this.currentState.productId);
        }

        await this.loadAllFilters();
        this.initializeDatePickers();
        this.setupEventListeners();
        this.initializeTooltips();

        // Initialize DataTable with empty state
        setTimeout(() => {
            this.initializeDataTable();
            // Show empty state message
            this.renderTable([]);
        }, 500);
    }

    async loadAllFilters() {
        try {
            // Load all filter data in parallel if needed
            await Promise.all([
                // Add any filter loading functions here
            ]);
        } catch (error) {
            console.error('Error loading filter data:', error);
        }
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
        // Initialize DataTable with export buttons - EXACT same pattern as Products
        this.dataTable = $('#inventoryTransactionsTable').DataTable({
            paging: false,
            searching: false,
            info: false,
            ordering: true,
            processing: false,
            serverSide: false,
            retrieve: true, // Allow re-initialization
            destroy: true,  // Destroy existing instance if any

            columnDefs: [
                {
                    targets: [0, 1, 2, 5, 6], // Sortable columns
                    orderable: true
                },
                {
                    targets: [3, 4], // Quantity columns
                    orderable: true
                }
            ],

            order: [[6, 'desc']], // Sort by date column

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
                    action: function (e, dt, button, config) {
                        // Check if warehouse is selected
                        const warehouseId = $('#warehouseFilter').val();
                        if (!warehouseId || warehouseId === '') {
                            if (typeof alert !== 'undefined' && alert.Error2) {
                                alert.Error2('Please select a warehouse and search for data before exporting');
                            } else {
                                alert('Please select a warehouse and search for data before exporting');
                            }
                            return;
                        }

                        // Check if there's data in the table
                        const rowCount = $('#dataTableBody tr').length;
                        const hasData = rowCount > 0 && !$('#dataTableBody tr td[colspan]').length;

                        if (!hasData) {
                            if (typeof alert !== 'undefined' && alert.Error2) {
                                alert.Error2('No data available to export. Please search first.');
                            } else {
                                alert('No data available to export. Please search first.');
                            }
                            return;
                        }

                        // Proceed with export
                        $.fn.dataTable.ext.buttons.excelHtml5.action.call(this, e, dt, button, config);
                    },
                    exportOptions: {
                        columns: ':visible',
                        modifier: {
                            page: 'all'
                        },
                        rows: function (idx, data, node) {
                            // Skip rows with colspan (empty state row)
                            return $(node).find('td[colspan]').length === 0;
                        },
                        format: {
                            body: function (data, row, column, node) {
                                // Clean HTML and get text content
                                const $temp = $('<div>').html(data);

                                if (column === 0) {
                                    const refCode = $temp.find('h6').text().trim();
                                    const barcode = $temp.find('small').text().trim();
                                    return barcode ? `${refCode}\n${barcode}` : refCode || data;
                                }

                                // For all other columns, just get clean text
                                const cleanText = $temp.text().trim();
                                return cleanText || data;
                            }
                        }
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Inventory Transactions Report',
                    action: function (e, dt, button, config) {
                        // Check if warehouse is selected
                        const warehouseId = $('#warehouseFilter').val();
                        if (!warehouseId || warehouseId === '') {
                            if (typeof alert !== 'undefined' && alert.Error2) {
                                alert.Error2('Please select a warehouse and search for data before printing');
                            } else {
                                alert('Please select a warehouse and search for data before printing');
                            }
                            return;
                        }

                        // Check if there's data in the table
                        const rowCount = $('#dataTableBody tr').length;
                        const hasData = rowCount > 0 && !$('#dataTableBody tr td[colspan]').length;

                        if (!hasData) {
                            if (typeof alert !== 'undefined' && alert.Error2) {
                                alert.Error2('No data available to print. Please search first.');
                            } else {
                                alert('No data available to print. Please search first.');
                            }
                            return;
                        }

                        // Proceed with print
                        $.fn.dataTable.ext.buttons.print.action.call(this, e, dt, button, config);
                    },
                    exportOptions: {
                        columns: ':visible',
                        modifier: {
                            page: 'all'
                        },
                        rows: function (idx, data, node) {
                            // Skip rows with colspan (empty state row)
                            return $(node).find('td[colspan]').length === 0;
                        },
                        format: {
                            body: function (data, row, column, node) {
                                // Clean HTML and get text content
                                const $temp = $('<div>').html(data);

                                if (column === 0) {
                                    const refCode = $temp.find('h6').text().trim();
                                    const barcode = $temp.find('small').text().trim();
                                    return barcode ? `${refCode}\n${barcode}` : refCode || data;
                                }

                                // For all other columns, just get clean text
                                const cleanText = $temp.text().trim();
                                return cleanText || data;
                            }
                        }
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

    initializeTooltips() {
        $('[data-bs-toggle="tooltip"]').tooltip();
    }

    setupEventListeners() {
        // Page size change
        $('#pageSizeSelect').on('change', (e) => {
            // Validate warehouse before loading data
            if (!this.validateWarehouseSelection()) {
                console.log('Page size change blocked - no warehouse selected');
                return;
            }

            this.currentState.pageSize = parseInt($(e.target).val());
            this.currentState.pageNumber = 1;
            console.log('Page size changed to:', this.currentState.pageSize);
            this.loadData(this.currentState);
        });

        // Remove validation error when warehouse is selected
        $('#warehouseFilter').on('change', () => {
            this.hideWarehouseError();
        });

        // Enter key in search fields (only if they exist)
        const barcodeElement = $('#barcodeSearch');
        const createdByElement = $('#createdBySearch');

        if (barcodeElement.length || createdByElement.length) {
            $(document).on('keypress', '#barcodeSearch, #createdBySearch', (e) => {
                if (e.which === 13) {
                    e.preventDefault();
                    this.handleSearch();
                }
            });
        }
    }

    validateWarehouseSelection() {
        const warehouseElement = $('#warehouseFilter');
        const warehouseId = warehouseElement.length ? warehouseElement.val() : null;

        console.log('Validating warehouse selection:', warehouseId);

        if (!warehouseId || warehouseId === '' || warehouseId === '@ErpResources.AllWarehouses') {
            console.log('Warehouse validation failed - showing error');
            this.showWarehouseError();
            return false;
        }

        console.log('Warehouse validation passed');
        this.hideWarehouseError();
        return true;
    }

    showWarehouseError() {
        // Show error message in the existing span
        const errorMessage = '<i class="fas fa-exclamation-circle me-1"></i>' + resources.warehouseError;
        $('#warehouseError').html(errorMessage);

        // Add red border to select
        $('#warehouseFilter').addClass('border-danger');

        // Scroll to the warehouse filter
        $('html, body').animate({
            scrollTop: $('#warehouseFilter').offset().top - 100
        }, 300);
    }

    hideWarehouseError() {
        // Clear error message
        $('#warehouseError').html('');

        // Remove red border
        $('#warehouseFilter').removeClass('border-danger');
    }

    handleSearch() {
        console.log('=== handleSearch called ===');

        // Validate warehouse selection first
        if (!this.validateWarehouseSelection()) {
            console.log('=== Warehouse validation FAILED - STOPPING search ===');
            return false; // Explicitly return false to stop execution
        }

        console.log('=== Warehouse validation PASSED - proceeding with search ===');

        // Get product ID from hidden input
        const productIdInput = document.getElementById('productIdSearch');
        const productId = productIdInput ? productIdInput.value : null;

        // Get filter values safely (check if element exists first)
        const barcodeElement = $('#barcodeSearch');
        const warehouseElement = $('#warehouseFilter');
        const createdByElement = $('#createdBySearch');
        const dateFromElement = $('#dateFromFilter');
        const dateToElement = $('#dateToFilter');

        // Update state with current filter values (using correct property names for DTO)
        this.currentState = {
            ...this.currentState,
            productId: productId,
            barcode: barcodeElement.length ? (barcodeElement.val() || '').trim() || null : null,
            warehouseId: warehouseElement.length ? warehouseElement.val() || null : null,
            createdByEmail: createdByElement.length ? (createdByElement.val() || '').trim() || null : null,
            startDate: dateFromElement.length ? dateFromElement.val() || null : null,
            endDate: dateToElement.length ? dateToElement.val() || null : null,
            pageNumber: 1
        };

        console.log('Search criteria:', this.currentState);
        console.log('=== Calling loadData ===');
        this.loadData(this.currentState);
        return true;
    }

    clearFilters() {
        console.log('Clearing filters...');

        // Clear input fields safely (check if they exist first)
        const barcodeElement = $('#barcodeSearch');
        const createdByElement = $('#createdBySearch');
        const warehouseElement = $('#warehouseFilter');

        if (barcodeElement.length) barcodeElement.val('');
        if (createdByElement.length) createdByElement.val('');
        if (warehouseElement.length) warehouseElement.val('').trigger('change');

        // Clear date pickers
        if (this.dateFromPicker) this.dateFromPicker.clear();
        if (this.dateToPicker) this.dateToPicker.clear();

        // Hide any validation errors
        this.hideWarehouseError();

        // Get product ID from hidden input (keep it)
        const productIdInput = document.getElementById('productIdSearch');
        const productId = productIdInput ? productIdInput.value : null;

        // Reset state but keep product ID
        this.currentState = {
            pageNumber: 1,
            pageSize: this.currentState.pageSize,
            productId: productId,
            barcode: null,
            warehouseId: null,
            createdByEmail: null,
            dateFrom: null,
            dateTo: null
        };

        // Clear the table and show initial message
        this.renderTable([]);

        console.log('Filters cleared');
    }

    loadData(state) {
        console.log('=== loadData called with state:', state);
        console.log('=== Call stack:', new Error().stack);

        // Extra validation: Don't load if no warehouse is selected
        if (!state.warehouseId || state.warehouseId === null || (typeof state.warehouseId === 'string' && state.warehouseId.trim() === '')) {
            console.log('=== BLOCKED: loadData called without warehouseId ===');
            console.log('warehouseId value:', state.warehouseId);
            console.log('warehouseId type:', typeof state.warehouseId);
            alert.Error2('Please select a warehouse before searching');
            return;
        }

        // Prepare criteria object
        const criteria = {
            pageNumber: state.pageNumber,
            pageSize: state.pageSize
        };

        // Add optional parameters only if they have values
        if (state.productId) criteria.productId = state.productId;
        if (state.barcode) criteria.barcode = state.barcode;
        if (state.warehouseId) criteria.warehouseId = state.warehouseId;
        if (state.createdByEmail) criteria.createdByEmail = state.createdByEmail;
        if (state.dateFrom) criteria.StartDate = state.dateFrom;
        if (state.dateTo) criteria.EndDate = state.dateTo;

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

                // Handle different response structures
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

                // Update DataTable data if it exists - SAME PATTERN AS PRODUCTS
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
                            <h5>No transactions found</h5>
                            <p class="mb-0">Select a warehouse and click search to load transactions</p>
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
            const productTitle = transaction.ProductTitle || transaction.productTitle || 'Unknown Product';
            const warehouseId = transaction.WarehouseId || transaction.warehouseId;
            const barCode = transaction.BarCode || transaction.barCode || 'N/A';
            const referenceCode = transaction.ReferenceCode || transaction.referenceCode || 'N/A';
            const warehouseName = transaction.WarehousesName || transaction.warehousesName || transaction.WarehouseNameEn || transaction.warehouseNameEn || 'Unknown';
            const transactionType = transaction.Type !== undefined ? transaction.Type : transaction.type;
            const quantity = transaction.Quantity || transaction.quantity || 0;
            const runingBalance = transaction.RunningBalance || transaction.runningBalance || 0;
            const createdBy = transaction.CreatedByEmail || transaction.createdByEmail || 'System';
            const createdDate = transaction.CreatedDateLocal || transaction.createdDateLocal;

            // Format date
            const formattedDate = createdDate ? new Date(createdDate).toLocaleDateString() + ' ' + new Date(createdDate).toLocaleTimeString() : '-';

            // Get transaction type info
            const typeInfo = transactionTypes[transactionType] || {
                name: 'Unknown',
                class: 'text-secondary',
                icon: 'fa-question',
                textClass: 'text-muted',
                operator: ''
            };

            const row = `
                <tr>
                    <td>
                        <div class="d-flex align-items-center">
                            <div>
                                <h6>${referenceCode}</h6>
                               
                            </div>
                        </div>
                    </td>
                    <td>
                        <span class="text-bold">${warehouseName}</span>
                    </td>
                    <td>
                        <div class="d-flex align-items-center">
                            <i class="fas ${typeInfo.icon} me-2"></i>
                            <span class="${typeInfo.class}">${typeInfo.name}</span>
                        </div>
                    </td>
                    <td >
                        <div class="d-flex align-items-center  ${typeInfo.textClass}">
                            <span class="${typeInfo.textClass}">${typeInfo.operator}${Math.abs(parseFloat(quantity)).toFixed(1)}</span>
                        </div>
                    </td>
                    <td class=" cost">${runingBalance}</td>
                    <td>
                        <div class="d-flex align-items-center">
                            <span class="text-truncate" style="max-width: 120px;" title="${createdBy}">${createdBy}</span>
                        </div>
                    </td>
                    <td>
                        <div class="text-muted">
                            <div>${formattedDate.split(' ')[0]}</div>
                            <small>${formattedDate.split(' ')[1] || ''}</small>
                        </div>
                    </td>
                </tr>
            `;

            $tableBody.append(row);
        });

        this.initializeTooltips();
    }

    updateResultsSummary(data) {
        const totalRecords = data.TotalRecords || data.totalRecords || 0;
        const summaryText = totalRecords === 0 ? 'No results found' : `Showing ${totalRecords} transaction${totalRecords !== 1 ? 's' : ''}`;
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
    if (window.inventoryTransactionsPagination) {
        window.inventoryTransactionsPagination.handleSearch();
    }
}

function clearFilters() {
    if (window.inventoryTransactionsPagination) {
        window.inventoryTransactionsPagination.clearFilters();
    }
}

// Initialize when DOM is ready
let inventoryTransactionsPagination;

$(document).ready(() => {
    console.log('DOM ready, initializing InventoryTransactionsPagination...');
    inventoryTransactionsPagination = new InventoryTransactionsPagination();
    window.inventoryTransactionsPagination = inventoryTransactionsPagination;

    // Delegate pagination clicks
    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber) && inventoryTransactionsPagination) {
            // Validate warehouse before loading data
            if (!inventoryTransactionsPagination.validateWarehouseSelection()) {
                console.log('Pagination blocked - no warehouse selected');
                return;
            }

            inventoryTransactionsPagination.currentState.pageNumber = pageNumber;
            inventoryTransactionsPagination.loadData(inventoryTransactionsPagination.currentState);
        }
    });
});