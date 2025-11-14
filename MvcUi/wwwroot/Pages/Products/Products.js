class ProductsPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            productName: '',
            barcode: '',
            categoryId: null,
            isService: null,
            showLowStock: null
        };

        this.dataTable = null;
        this.categories = [];
        this.init();
    }

    async init() {
        console.log('Initializing ProductsPagination...');
        await this.loadCategories();
        this.loadData(this.currentState);
        this.setupEventListeners();
        this.initializeTooltips();

        // Initialize DataTable AFTER first data load - same timing as categories
        setTimeout(() => {
            this.initializeDataTable();
        }, 100);
    }

    initializeDataTable() {
        // Initialize DataTable with export buttons - EXACT same pattern as categories
        this.dataTable = $('#productsTable').DataTable({
            // Disable DataTables' built-in features since you're handling them manually
            paging: false,
            searching: false,
            info: false,
            ordering: true,
            processing: false,
            serverSide: false,
            retrieve: true, // Allow re-initialization
            destroy: true,  // Destroy existing instance if any

            // Configure column definitions for proper sorting
            columnDefs: [
                {
                    targets: [0, 1, 2], // Name, Barcode, Category columns
                    orderable: true
                },
                {
                    targets: [3, 4, 5], // Price columns and quantity
                    orderable: true,
                    className: 'text-end'
                },
                {
                    targets: 6, // Type column
                    orderable: true,
                    className: 'text-center'
                },
                {
                    targets: 7, // Actions column  
                    orderable: false,
                    className: 'text-center no-sort'
                }
            ],

            // Set default sorting
            order: [[0, 'asc']], // Sort by name column ascending by default

            // Configure buttons - EXACT same as categories
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel',
                    text: '<i class="fas fa-file-excel me-2"></i>Excel',
                    className: 'dropdown-item',
                    title: 'Products Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `Products_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)', // Exclude actions column
                        format: {
                            body: function (data, row, column, node) {
                                // Clean up HTML for export
                                if (column === 0) {
                                    // Extract product name from complex HTML structure
                                    const $temp = $('<div>').html(data);
                                    const name = $temp.find('h6').text().trim();
                                    const desc = $temp.find('small').text().trim();
                                    return desc ? `${name} - ${desc}` : name || data;
                                }
                                if (column === 1) {
                                    // Extract barcode from badge
                                    const $temp = $('<div>').html(data);
                                    return $temp.find('.badge').text().trim() || data;
                                }
                                if (column === 5) {
                                    // Extract quantity, remove extra formatting
                                    const $temp = $('<div>').html(data);
                                    return $temp.find('span').text().trim() || data;
                                }
                                if (column === 6) {
                                    // Extract type from badge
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
                    title: 'Products Report',
                    exportOptions: {
                        columns: ':not(:last-child)', // Exclude actions column
                        format: {
                            body: function (data, row, column, node) {
                                // Same cleanup as Excel
                                if (column === 0) {
                                    const $temp = $('<div>').html(data);
                                    const name = $temp.find('h6').text().trim();
                                    const desc = $temp.find('small').text().trim();
                                    return desc ? `${name}\n${desc}` : name || data;
                                }
                                if (column === 1) {
                                    const $temp = $('<div>').html(data);
                                    return $temp.find('.badge').text().trim() || data;
                                }
                                if (column === 5) {
                                    const $temp = $('<div>').html(data);
                                    return $temp.find('span').text().trim() || data;
                                }
                                if (column === 6) {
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

                        // Add header - same as categories
                        $(win.document.body).prepend(
                            '<div style="text-align: right; margin-bottom: 20px; font-size: 10pt; color: #666;">' +
                            'Printed on: ' + new Date().toLocaleDateString() +
                            '</div>'
                        );
                    }
                }
            ],

            // Move buttons to your custom location - EXACT same as categories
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

    async loadCategories() {
        try {
            const response = await $.get('/api/Categories');
            console.log('Categories response:', response);
            if (response.success) {
                this.categories = response.data;
                this.populateCategoryFilter();
            }
        } catch (error) {
            console.log('Categories loading optional - continuing without categories:', error);
            this.categories = [];
        }
    }

    populateCategoryFilter() {
        const $categoryFilter = $('#categoryFilter');
        this.categories.forEach(category => {
            $categoryFilter.append($('<option>', {
                value: category.id,
                text: category.title || category.name || category.titleAr || 'Unknown'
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
        $('#productNameSearch, #barcodeSearch').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });

        // Low stock toggle
        // Low stock toggle - AUTOMATIC FILTERING
        $('#lowStockToggle').on('change', (e) => {
            this.currentState.showLowStock = $(e.target).is(':checked') ? true : null;
            this.currentState.pageNumber = 1; // Reset to first page
            console.log('Low stock filter changed to:', this.currentState.showLowStock);
            this.loadData(this.currentState);
        });

        // Product type filter change - update tabs
        $('#productTypeFilter').on('change', (e) => {
            const value = $(e.target).val();
            const isService = value === '' ? null : value === 'true';
            
            // Update tabs
            $('.nav-link').removeClass('active');
            if (isService === null) {
                $('#all-tab').addClass('active');
            } else if (isService === true) {
                $('#services-tab').addClass('active');
            } else {
                $('#products-tab').addClass('active');
            }
        });



        // Add event delegation for edit and delete buttons
        $(document).on('click', '.edit-product', (e) => {
            e.preventDefault();
            const productId = $(e.currentTarget).data('product-id');
            this.handleEdit(productId);
        });

        $(document).on('click', '.delete-product', (e) => {
            e.preventDefault();
            const productId = $(e.currentTarget).data('product-id');
            this.handleDelete(productId);
        });

        $(document).on('click', '.view-product', (e) => {
            e.preventDefault();
            const productId = $(e.currentTarget).data('product-id');
            this.handleView(productId);
        });
    }

    handleEdit(productId) {
        console.log('Edit product:', productId);
        window.location.href = `/Dashboard/Products/Details?id=${productId}`;
    }

    handleView(productId) {
        console.log('View product:', productId);
        window.location.href = `/Dashboard/Products/View?id=${productId}`;
    }

    handleDelete(productId) {
        const self = this;

        // Use same confirmation pattern as categories
        if (typeof alert !== 'undefined' && alert.DeleteConfirmation) {
            alert.DeleteConfirmation(function (result) {
                if (result) {
                    self.executeDelete(productId);
                }
            });
        } else {
            // Fallback confirmation
            if (confirm('Are you sure you want to delete this product?')) {
                self.executeDelete(productId);
            }
        }
    }

    executeDelete(productId) {
        const self = this;

        // Show loading state
        const deleteBtn = $(`button.delete-product[data-product-id="${productId}"]`);
        const originalBtnText = deleteBtn.html();
        deleteBtn.prop('disabled', true);
        deleteBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>');

        // Call delete API - same pattern as categories
        $.ajax({
            url: '/api/Products/delete',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(productId),
            success: function (response) {
                if (response.success) {
                    if (typeof alert !== 'undefined' && alert.Success2) {
                        alert.Success2(response.message);
                    } else {
                        alert('Product deleted successfully');
                    }
                    self.loadData(self.currentState);
                } else {
                    if (typeof alert !== 'undefined' && alert.Error2) {
                        alert.Error2(response.message || 'Failed to delete product');
                    } else {
                        alert(response.message || 'Failed to delete product');
                    }
                }
            },
            error: function (xhr) {
                let errorMessage = 'Failed to delete product';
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

        // Add this debug line
        const selectedCategoryValue = $('#categoryFilter').val();
        console.log('Selected category value:', selectedCategoryValue, typeof selectedCategoryValue);

        this.currentState = {
            ...this.currentState,
            productName: $('#productNameSearch').val().trim(),
            barcode: $('#barcodeSearch').val().trim(),
            categoryId: $('#categoryFilter').val() || null,
            isService: $('#productTypeFilter').val() ? $('#productTypeFilter').val() === 'true' : null,
            showLowStock: $('#lowStockToggle').is(':checked') ? true : null, // This is the key change
            pageNumber: 1
        };
        console.log('Search criteria:', this.currentState);
        this.loadData(this.currentState);
    }

    clearFilters() {
        console.log('Clearing filters...');
        $('#productNameSearch').val('');
        $('#barcodeSearch').val('');
        $('#categoryFilter').val('');
        $('#productTypeFilter').val('');
        $('#lowStockToggle').prop('checked', false);

        this.currentState = {
            ...this.currentState,
            productName: '',
            barcode: '',
            categoryId: null,
            isService: null,
            showLowStock: null, // Set to null when cleared
            pageNumber: 1
        };
        this.loadData(this.currentState);
    }

    loadData(state) {
        const criteria = {
            pageNumber: state.pageNumber,
            pageSize: state.pageSize,
            productName: state.productName || '',
            barcode: state.barcode || '',
            categoryId: state.categoryId,
            isService: state.isService,
            showLowStock: state.showLowStock // ADD THIS LINE
        };

        // Use AJAX pattern exactly like categories
        $.ajax({
            url: '/api/Products/search',
            type: 'GET',
            data: criteria,
            success: (response) => {
                let actualData = response;
                let items = [];

                // Handle response based on your API structure
                if (response.Items) {
                    items = response.Items;
                } else if (response.items) {
                    items = response.items;
                } else if (response.success && response.data) {
                    if (response.data.Items) {
                        items = response.data.Items;
                        actualData = response.data;
                    } else if (response.data.items) {
                        items = response.data.items;
                        actualData = response.data;
                    }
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

                    // Update tab counts from Extras if available
                    const extras = actualData.Extras || actualData.extras;
                    if (extras) {
                        const all = extras.All ?? extras.all ?? 0;
                        const productsCount = extras.Products ?? extras.products ?? all;
                        const servicesCount = extras.Services ?? extras.services ?? 0;

                        $('#allCount').text(all);
                        $('#productsCount').text(productsCount);
                        $('#servicesCount').text(servicesCount);
                    }
                }
            },
            error: (xhr, status, error) => {
                console.error('Error loading data:', error);
                let errorMessage = 'Failed to load products';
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

    renderTable(items) {
        const $tableBody = $('#dataTableBody');
        $tableBody.empty();

        if (!items || items.length === 0) {
            $tableBody.append(`
                <tr>
                    <td colspan="8" class="text-center py-4">
                        <div class="d-flex flex-column align-items-center text-muted">
                            <i class="bx bx-search-alt fs-1 mb-2"></i>
                            <h5>No products found</h5>
                            <p class="mb-0">Try adjusting your search or filter</p>
                        </div>
                    </td>
                </tr>
            `);
            return;
        }

        items.forEach((product) => {
            // Try different property name combinations
            const productId = product.ProductId || product.productId || product.Id || product.id;
            const productName = product.ProductName || product.productName || product.Name || product.name;
            const barCode = product.BarCode || product.barCode || product.Barcode || product.barcode;
            const category = product.Category || product.category || product.CategoryTitleEn || product.CategoryTitleAr;
            const purchasePrice = product.PurchasePrice || product.purchasePrice || 0;
            const salesPrice = product.SalesPrice || product.salesPrice || product.Price || product.price || 0;
            const totalAvailableQuantity = product.TotalAvailableQuantity || product.totalAvailableQuantity || product.Quantity || product.quantity || 0;
            const reorderPoint = product.ReorderPoint || product.reorderPoint || 0;
            const unit = product.Unit || product.unit || product.UnitTitleEn || product.UnitTitleAr;
            const isService = product.IsService || product.isService || false;
            const description = product.Description || product.description || '';

            const isLowStock = !isService && totalAvailableQuantity <= reorderPoint;
            const stockClass = isService ? 'text-muted' : (isLowStock ? 'stock-low' : 'stock-good');
            const stockDisplay = isService ? '<span class="text-muted fst-italic">N/A</span>' : 
                `<span class="${stockClass}">
                    ${parseFloat(totalAvailableQuantity).toFixed(2)}
                    ${unit ? ` ${unit}` : ''}
                </span>`;

            const actionColumn = `
                <div class="d-flex gap-1 justify-content-center">
                    <button class="btn btn-sm btn-primary edit-product" data-product-id="${productId}"
                            data-bs-toggle="tooltip" title="Edit">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="btn btn-sm btn-info view-product" data-product-id="${productId}"
                            data-bs-toggle="tooltip" title="View">
                        <i class="fas fa-eye"></i>
                    </button>
                    <button class="btn btn-sm btn-danger delete-product" data-product-id="${productId}"
                            data-bs-toggle="tooltip" title="Delete">
                        <i class="fas fa-trash"></i>
                    </button>
                </div>
            `;

            // Use different avatar color for services
            const avatarClass = isService ? 'bg-label-danger' : 'bg-label-primary';
            const avatarIcon = isService ? 'S' : (productName || 'P').charAt(0).toUpperCase();

            const row = `
                <tr class="${isService ? 'table-row-service' : ''}">
                    <td>
                        <div class="d-flex align-items-center">
                            <div class="avatar avatar-sm me-3 ${avatarClass}">
                                <span class="avatar-initial rounded">${avatarIcon}</span>
                            </div>
                            <div>
                                <h6 class="mb-0">${productName || 'No Name'}</h6>
                                <small class="text-muted">${description || '-'}</small>
                            </div>
                        </div>
                    </td>
                    <td>
                        <span class="badge bg-label-dark">${barCode || 'N/A'}</span>
                    </td>
                    <td>${category || '-'}</td>
                    <td class="text-end price">${parseFloat(purchasePrice).toFixed(2)}</td>
                    <td class="text-end price">${parseFloat(salesPrice).toFixed(2)}</td>
                    <td class="text-end">
                        ${stockDisplay}
                    </td>
                    <td class="text-center">
                        <span class="badge ${isService ? 'badge-service' : 'badge-product'}">
                            ${isService ? resources.service : resources.product}
                        </span>
                    </td>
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
        const summaryText = totalRecords === 0 ? 'No results found' : `${resources.show} ${totalRecords} ${resources.products}`;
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

        // Previous button - same as categories
        const prevDisabled = pageNumber <= 1 ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item prev ${prevDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber - 1}"
                   ${prevDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

        // Page numbers logic - same as categories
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

        // Next button - same as categories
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
    if (productsPagination) {
        productsPagination.handleSearch();
    }
}

function clearFilters() {
    if (productsPagination) {
        productsPagination.clearFilters();
    }
}

// Function to switch product type via tabs
function switchProductType(isService) {
    if (productsPagination) {
        // Update the filter dropdown
        if (isService === null) {
            $('#productTypeFilter').val('');
            productsPagination.currentState.isService = null;
        } else {
            $('#productTypeFilter').val(isService.toString());
            productsPagination.currentState.isService = isService;
        }
        
        // Reset to first page and reload
        productsPagination.currentState.pageNumber = 1;
        productsPagination.loadData(productsPagination.currentState);
        
        // Update active tab
        $('.nav-link').removeClass('active');
        if (isService === null) {
            $('#all-tab').addClass('active');
        } else if (isService === true) {
            $('#services-tab').addClass('active');
        } else {
            $('#products-tab').addClass('active');
        }
    }
}

// Initialize when DOM is ready
let productsPagination;

$(document).ready(() => {
    console.log('DOM ready, initializing ProductsPagination...');
    productsPagination = new ProductsPagination();

    // Delegate pagination clicks - same as categories
    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber)) {
            productsPagination.currentState.pageNumber = pageNumber;
            productsPagination.loadData(productsPagination.currentState);
        }
    });
});