class ProductReportsPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            productName: null,
            barcode: null,
            isService: null,
            lowStockOnly: null
        };

        this.dataTable = null;
        this.init();
    }

    async init() {
        this.loadData(this.currentState);
        this.loadKpis();
        this.setupEventListeners();

        setTimeout(() => {
            this.initializeDataTable();
        }, 100);
    }

    initializeDataTable() {
        this.dataTable = $('#productReportsTable').DataTable({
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
                    targets: [1, 2, 3, 4, 5, 6],
                    orderable: true,
                    className: 'text-center'
                },
                {
                    targets: 0,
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
                    title: 'Product Reports',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `ProductReports_${date}`;
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Product Reports'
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
            this.loadKpis();
        });

        $('#productNameFilter, #barcodeFilter').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });

        $('#isServiceFilter, #lowStockOnlyFilter').on('change', () => {
            this.handleSearch();
        });
    }

    handleSearch() {
        const productName = $('#productNameFilter').val();
        const barcode = $('#barcodeFilter').val();
        const isService = $('#isServiceFilter').val();
        const lowStockOnly = $('#lowStockOnlyFilter').is(':checked');

        this.currentState = {
            ...this.currentState,
            productName: productName || null,
            barcode: barcode || null,
            isService: isService === '' ? null : isService,
            lowStockOnly: lowStockOnly ? true : null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
        this.loadKpis();
    }

    clearFilters() {
        $('#productNameFilter').val('');
        $('#barcodeFilter').val('');
        $('#isServiceFilter').val('');
        $('#lowStockOnlyFilter').prop('checked', false);

        this.currentState = {
            ...this.currentState,
            productName: null,
            barcode: null,
            isService: null,
            lowStockOnly: null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
        this.loadKpis();
    }

    loadData(state) {
        const criteria = {
            pageNumber: state.pageNumber,
            pageSize: state.pageSize,
            productName: state.productName,
            barcode: state.barcode,
            isService: state.isService,
            lowStockOnly: state.lowStockOnly
        };

        Object.keys(criteria).forEach(key => {
            if (criteria[key] === null || criteria[key] === '') {
                delete criteria[key];
            }
        });

        $('#loadingOverlay').show();

        $.ajax({
            url: '/api/StockReport/search',
            type: 'GET',
            data: criteria,
            success: (response) => {
                let actualData = response;
                let items = [];

                if (response && response.success && response.data) {
                    actualData = response.data;
                    items = response.data.items || response.data.Items || [];
                } else if (response.Items) {
                    items = response.Items;
                } else if (response.items) {
                    items = response.items;
                }

                const pageNumber = actualData.PageNumber || actualData.pageNumber || state.pageNumber || 1;
                const pageSize = actualData.PageSize || actualData.pageSize || state.pageSize || 10;
                const startIndex = ((pageNumber - 1) * pageSize) + 1;

                this.renderTable(items, startIndex);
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
                console.error('Error loading product reports:', error);

                this.renderTable([]);
                this.renderPagination({ TotalPages: 0, PageNumber: 1 });
                this.updateCounters({
                    TotalRecords: 0,
                    PageNumber: 1,
                    PageSize: state.pageSize
                });
                this.updateResultsSummary({ TotalRecords: 0 });

                let errorMessage = 'Failed to load report';
                if (xhr.responseJSON) {
                    errorMessage = xhr.responseJSON.message || xhr.responseJSON.Message || errorMessage;
                }

                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2(errorMessage);
                }
            },
            complete: () => {
                $('#loadingOverlay').hide();
            }
        });
    }

    renderTable(items, startIndex) {
        const $tableBody = $('#dataTableBody');
        $tableBody.empty();

        if (!items || items.length === 0) {
            $tableBody.append(`
            <tr>
                <td colspan="7" class="text-center py-4">
                    <div class="d-flex flex-column align-items-center text-muted">
                        <i class="bx bx-search-alt fs-1 mb-2"></i>
                        <h5>No data found</h5>
                        <p class="mb-0">Try adjusting your filters</p>
                    </div>
                </td>
            </tr>
        `);
            return;
        }

        const baseIndex = startIndex || 1;
        items.forEach((p, idx) => {
            const productName = p.ProductName || p.productName || '-';
            const barCode = p.BarCode || p.barCode || '-';
            const salesPrice = p.SalesPrice ?? p.salesPrice;
            const purchasePrice = p.PurchasePrice ?? p.purchasePrice;
            const reorderPoint = p.ReorderPoint ?? p.reorderPoint;
            const totalAvailableQuantity = p.TotalAvailableQuantity ?? p.totalAvailableQuantity;
            const rowNumber = baseIndex + idx;

            const row = `
            <tr>
                <td class="text-center">${rowNumber}</td>
                <td class="text-center">${productName}</td>
                <td class="text-center">${barCode}</td>
                <td class="text-center">${this.formatNumber(salesPrice)}</td>
                <td class="text-center">${this.formatNumber(purchasePrice)}</td>
                <td class="text-center">${this.formatNumber(reorderPoint)}</td>
                <td class="text-center">${this.formatNumber(totalAvailableQuantity)}</td>
                <td class="text-center">
                    <button type="button" 
                            onclick="productReportsPagination.showWarehouseInventory('${p.ProductId ?? p.productId}')" 
                            class="btn btn-sm btn-outline-primary"
                            title="View Warehouse Inventory">
                        <i class="fas fa-warehouse"></i>
                    </button>
                </td>
            </tr>
        `;

            $tableBody.append(row);
        });
    }

    formatNumber(value) {
        if (value === null || value === undefined || value === '') return '-';
        const n = Number(value);
        if (isNaN(n)) return value;
        return n.toLocaleString();
    }

    updateResultsSummary(data) {
        const totalRecords = data.TotalRecords || data.totalRecords || 0;
        $('#resultsSummary').text(` ${totalRecords} `);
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

    loadKpis() {
        const $cards = $('#stockReportKpiCards');
        if (!$cards.length) { return; }
        
        $cards.addClass('opacity-50');
        
        $.ajax({
            url: '/api/StockReport/get-report-kpis',
            type: 'GET',
            success: (response) => {
                const data = (response && response.success && response.data) ? response.data : response;
                if (!data) { return; }
                
                this.setText('#kpiTotalProducts', this.formatInt(data.TotalProducts ?? data.totalProducts));
                this.setText('#kpiProductsLowStock', this.formatInt(data.ProductsLowStock ?? data.productsLowStock));
                this.setText('#kpiProductsOutOfStock', this.formatInt(data.ProductsOutOfStock ?? data.productsOutOfStock));
                this.setText('#kpiStockAtPurchasePrice', this.formatMoney(data.StockAtPurchasePrice ?? data.stockAtPurchasePrice));
                this.setText('#kpiStockAtSalesPrice', this.formatMoney(data.StockAtSalesPrice ?? data.stockAtSalesPrice));
                this.setText('#kpiStockGrossMargin', this.formatMoney(data.StockGrossMargin ?? data.stockGrossMargin));
                this.setText('#kpiEstimatedReorderCost', this.formatMoney(data.EstimatedReorderCost ?? data.estimatedReorderCost));
            },
            error: () => {
                console.error('Failed to load KPI data');
            },
            complete: () => {
                $cards.removeClass('opacity-50');
            }
        });
    }

    formatInt(value) {
        if (value === null || value === undefined) return '0';
        return parseInt(value).toLocaleString();
    }

    formatMoney(value) {
        if (value === null || value === undefined) return '0.00';
        return parseFloat(value).toLocaleString('en-US', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }

    setText(selector, text) {
        $(selector).text(text);
    }

    showWarehouseInventory(productId) {
        if (!productId) return;
        
        // Find the product data from current table data
        const productData = this.findProductById(productId);
        
        // Populate product information
        $('#modalProductName').text(productData?.productName || 'Unknown');
        $('#modalBarCode').text(productData?.barCode || 'Unknown');
        
        // Reset modal body with loading state
        $('#warehouseInventoryBody').html(`
            <tr>
                <td colspan="3" class="text-center">
                    <div class="spinner-border spinner-border-sm me-2" role="status"></div>
                    Loading warehouse inventory...
                </td>
            </tr>
        `);
        
        // Show modal
        const modal = new bootstrap.Modal(document.getElementById('warehouseInventoryModal'));
        modal.show();
        
        // Load warehouse inventory data
        $.ajax({
            url: `/api/Inventories/GetByProductId/${productId}`,
            type: 'GET',
            success: (response) => {
                const data = (response && response.success && response.data) ? response.data : response;
                this.renderWarehouseInventory(data);
            },
            error: (xhr, status, error) => {
                console.error('Error loading warehouse inventory:', error);
                $('#warehouseInventoryBody').html(`
                    <tr>
                        <td colspan="3" class="text-center text-danger">
                            <i class="fas fa-exclamation-triangle me-2"></i>
                            Failed to load warehouse inventory data
                        </td>
                    </tr>
                `);
            }
        });
    }

    findProductById(productId) {
        // Find product from the current table data
        const allRows = $('#dataTableBody tr');
        for (let row of allRows) {
            const onclickAttr = $(row).find('button').attr('onclick');
            if (onclickAttr && onclickAttr.includes(productId)) {
                const cells = $(row).find('td');
                return {
                    productName: $(cells[1]).text().trim(),
                    barCode: $(cells[2]).text().trim()
                };
            }
        }
        return null;
    }

    renderWarehouseInventory(inventories) {
        const $tbody = $('#warehouseInventoryBody');
        $tbody.empty();
        
        if (!inventories || !inventories.length) {
            $tbody.html(`
                <tr>
                    <td colspan="3" class="text-center text-muted">
                        <i class="fas fa-info-circle me-2"></i>
                        No inventory data found for this product
                    </td>
                </tr>
            `);
            return;
        }
        
        inventories.forEach((inv, index) => {
            const warehouseName = inv.WarehousesName || inv.warehousesName || 'Unknown Warehouse';
            const availableQuantity = inv.AvailableQuantity || inv.availableQuantity || 0;
            
            const row = `
                <tr>
                    <td class="text-center">${index + 1}</td>
                    <td class="text-center">${warehouseName}</td>
                    <td class="text-center">${this.formatNumber(availableQuantity)}</td>
                </tr>
            `;
            $tbody.append(row);
        });
    }
}

function handleSearch() {
    if (productReportsPagination) {
        productReportsPagination.handleSearch();
    }
}

function clearFilters() {
    if (productReportsPagination) {
        productReportsPagination.clearFilters();
    }
}

let productReportsPagination;

$(document).ready(() => {
    productReportsPagination = new ProductReportsPagination();

    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber)) {
            productReportsPagination.currentState.pageNumber = pageNumber;
            productReportsPagination.loadData(productReportsPagination.currentState);
        }
    });
});
