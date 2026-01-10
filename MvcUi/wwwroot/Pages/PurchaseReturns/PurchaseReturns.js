class PurchaseReturnsPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            supplierId: null,
            warehouseId: null,
            status: null,
            startDate: null,
            endDate: null,
            referenceCode: null
        };

        this.dataTable = null;
        this.suppliers = [];
        this.warehouses = [];
        this.init();
    }

    async init() {
        console.log('Initializing PurchaseReturnsPagination...');
        await this.loadSuppliers();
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

    async loadSuppliers() {
        try {
            const response = await $.get('/api/Suppliers');
            if (response.success && response.data) {
                this.suppliers = response.data;
                this.populateSupplierFilter();
            }
        } catch (error) {
            console.log('Suppliers loading optional - continuing without suppliers:', error);
            this.suppliers = [];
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

    populateSupplierFilter() {
        const $filter = $('#supplierFilter');

        this.suppliers.forEach(supplier => {
            $filter.append(`<option value="${supplier.id}">${supplier.name}</option>`);
        });
    }

    populateWarehouseFilter() {
        const $filter = $('#warehouseFilter');

        this.warehouses.forEach(warehouse => {
            $filter.append(`<option value="${warehouse.id}">${warehouse.name}</option>`);
        });
    }

    setupEventListeners() {
        const self = this;

        // Filter changes
        $('#supplierFilter').on('change', function () {
            self.currentState.supplierId = $(this).val() || null;
        });

        $('#warehouseFilter').on('change', function () {
            self.currentState.warehouseId = $(this).val() || null;
        });

        $('#statusFilter').on('change', function () {
            self.currentState.status = $(this).val() || null;
        });

        $('#referenceCodeFilter').on('input', function () {
            self.currentState.referenceCode = $(this).val() || null;
        });

        // Page size change
        $('#pageSizeSelect').on('change', function () {
            self.currentState.pageSize = parseInt($(this).val(), 10);
            self.currentState.pageNumber = 1;
            self.loadData(self.currentState);
        });

        // Apply As Credit button
        $(document).on('click', '.apply-as-credit-btn', function () {
            const $btn = $(this);
            const id = $btn.data('id');
            const referenceCode = $btn.data('reference-code');
            const supplierName = $btn.data('supplier-name');
            const availableBalance = $btn.data('available-balance');
            const originalInvoiceRefCode = $btn.data('original-invoice-ref-code');
            const originalInvoiceRemainingToPay = $btn.data('original-invoice-remaining-to-pay');
            
            $('#applyAsCreditPurchaseReturnId').val(id);
            $('#applyAsCreditReferenceCode').text(referenceCode || '-');
            $('#applyAsCreditSupplierName').text(supplierName || '-');
            $('#applyAsCreditOriginalInvoiceRefCode').text(originalInvoiceRefCode || '-');
            $('#applyAsCreditOriginalInvoiceRemainingToPay').text(originalInvoiceRemainingToPay ? parseFloat(originalInvoiceRemainingToPay).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '0.00');
            $('#applyAsCreditAvailableBalance').text(availableBalance ? parseFloat(availableBalance).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '0.00');
            $('#applyAsCreditUsedAmount').val('');
            // Clear validation errors
            $('#applyAsCreditForm').find('.field-validation-error').text('').removeClass('field-validation-error').addClass('field-validation-valid');
            $('#applyAsCreditModal').modal('show');
        });

        // Receive Refund button
        $(document).on('click', '.receive-refund-btn', function () {
            const $btn = $(this);
            const id = $btn.data('id');
            const referenceCode = $btn.data('reference-code');
            const supplierName = $btn.data('supplier-name');
            const availableBalance = $btn.data('available-balance');
            const originalInvoiceRefCode = $btn.data('original-invoice-ref-code');
            const originalInvoiceRemainingToPay = $btn.data('original-invoice-remaining-to-pay');
            
            $('#receiveRefundPurchaseReturnId').val(id);
            $('#receiveRefundReferenceCode').text(referenceCode || '-');
            $('#receiveRefundSupplierName').text(supplierName || '-');
            $('#receiveRefundOriginalInvoiceRefCode').text(originalInvoiceRefCode || '-');
            $('#receiveRefundOriginalInvoiceRemainingToPay').text(originalInvoiceRemainingToPay ? parseFloat(originalInvoiceRemainingToPay).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '0.00');
            $('#receiveRefundAvailableBalance').text(availableBalance ? parseFloat(availableBalance).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '0.00');
            $('#receiveRefundForm')[0].reset();
            $('#receiveRefundPaymentDate').val(new Date().toISOString().split('T')[0]);
            // Clear validation errors
            $('#receiveRefundForm').find('.field-validation-error').text('').removeClass('field-validation-error').addClass('field-validation-valid');
            self.loadAccountsForRefund();
            $('#receiveRefundModal').modal('show');
        });

        // Save Apply As Credit
        $('#saveApplyAsCredit').on('click', function () {
            const $form = $('#applyAsCreditForm');
            
            // Clear previous validation messages
            $form.find('.field-validation-valid').text('').removeClass('field-validation-error').addClass('field-validation-valid');
            
            const purchaseReturnId = $('#applyAsCreditPurchaseReturnId').val();
            const usedAmount = $('#applyAsCreditUsedAmount').val();

            if (!usedAmount || usedAmount <= 0) {
                const $errorMsg = $('#applyAsCreditUsedAmount').next('.field-validation-valid');
                $errorMsg.text('Please enter a valid amount').removeClass('field-validation-valid').addClass('field-validation-error');
                return;
            }

            const data = {
                purchaseReturnId: purchaseReturnId,
                usedAmount: parseFloat(usedAmount)
            };

            // Show loading state
            const $btn = $(this);
            const originalBtnText = $btn.html();
            $btn.prop('disabled', true);
            $btn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Processing...');

            $.ajax({
                url: '/api/PurchaseReturnUsages/use-return-to-pay',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(data),
                success: function(response) {
                    if (response.success) {
                        $('#applyAsCreditModal').modal('hide');
                        alert.Success2(response.message || 'Applied as credit successfully');
                        // Reload data to update table
                        window.purchaseReturnsPagination.loadData(window.purchaseReturnsPagination.currentState);
                    } else {
                        alert.Error2(response.message || 'Failed to apply as credit');
                    }
                },
                error: function(xhr) {
                    let errorMessage = 'Failed to apply as credit';
                    if (xhr.responseText) {
                        try {
                            const response = JSON.parse(xhr.responseText);
                            errorMessage = response.message || errorMessage;
                            
                            // Handle validation errors
                            if (response.errors) {
                                for (const [field, messages] of Object.entries(response.errors)) {
                                    const $field = $(`#applyAsCreditUsedAmount`);
                                    const $errorMsg = $field.next('.field-validation-valid, .field-validation-error');
                                    if (messages && messages.length > 0) {
                                        $errorMsg.text(messages[0]).removeClass('field-validation-valid').addClass('field-validation-error');
                                    }
                                }
                            }
                        } catch (e) {
                            errorMessage = xhr.responseText;
                        }
                    }
                    alert.Error2(errorMessage);
                },
                complete: function() {
                    $btn.prop('disabled', false);
                    $btn.html(originalBtnText);
                }
            });
        });

        // Save Receive Refund
        $('#saveReceiveRefund').on('click', function () {
            const $form = $('#receiveRefundForm');
            
            // Clear previous validation messages
            $form.find('.field-validation-valid').text('').removeClass('field-validation-error').addClass('field-validation-valid');
            
            const purchaseReturnId = $('#receiveRefundPurchaseReturnId').val();
            const accountId = $('#receiveRefundAccountId').val();
            const totalAmount = $('#receiveRefundTotalAmount').val();
            const paymentDate = $('#receiveRefundPaymentDate').val();
            const description = $('#receiveRefundDescription').val();

            let hasError = false;

            if (!accountId) {
                const $errorMsg = $('#receiveRefundAccountId').next('.field-validation-valid');
                $errorMsg.text('Please select an account').removeClass('field-validation-valid').addClass('field-validation-error');
                hasError = true;
            }

            if (!totalAmount || totalAmount <= 0) {
                const $errorMsg = $('#receiveRefundTotalAmount').next('.field-validation-valid');
                $errorMsg.text('Please enter a valid amount').removeClass('field-validation-valid').addClass('field-validation-error');
                hasError = true;
            }

            if (!paymentDate) {
                const $errorMsg = $('#receiveRefundPaymentDate').next('.field-validation-valid');
                $errorMsg.text('Please select payment date').removeClass('field-validation-valid').addClass('field-validation-error');
                hasError = true;
            }

            if (hasError) {
                return;
            }

            const data = {
                purchaseReturnId: purchaseReturnId,
                accountId: accountId,
                totalAmount: parseFloat(totalAmount),
                paymentDate: paymentDate,
                description: description
            };

            // Show loading state
            const $btn = $(this);
            const originalBtnText = $btn.html();
            $btn.prop('disabled', true);
            $btn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Processing...');

            $.ajax({
                url: '/api/PurchaseReturnUsages/refund-from-supplier',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(data),
                success: function(response) {
                    if (response.success) {
                        $('#receiveRefundModal').modal('hide');
                        alert.Success2(response.message || 'Refund received successfully');
                        // Reload data to update table
                        window.purchaseReturnsPagination.loadData(window.purchaseReturnsPagination.currentState);
                    } else {
                        alert.Error2(response.message || 'Failed to receive refund');
                    }
                },
                error: function(xhr) {
                    let errorMessage = 'Failed to receive refund';
                    if (xhr.responseText) {
                        try {
                            const response = JSON.parse(xhr.responseText);
                            errorMessage = response.message || errorMessage;
                            
                            // Handle validation errors
                            if (response.errors) {
                                for (const [field, messages] of Object.entries(response.errors)) {
                                    const $field = $(`#receiveRefund${field}`);
                                    const $errorMsg = $field.next('.field-validation-valid, .field-validation-error');
                                    if (messages && messages.length > 0 && $errorMsg.length > 0) {
                                        $errorMsg.text(messages[0]).removeClass('field-validation-valid').addClass('field-validation-error');
                                    }
                                }
                            }
                        } catch (e) {
                            errorMessage = xhr.responseText;
                        }
                    }
                    alert.Error2(errorMessage);
                },
                complete: function() {
                    $btn.prop('disabled', false);
                    $btn.html(originalBtnText);
                }
            });
        });

        // Delete button
        $(document).on('click', '.delete-btn', function () {
            const id = $(this).data('id');
            console.log('Delete clicked for ID:', id);
            // TODO: Implement delete logic
        });

        // Print button
        $(document).on('click', '.print-btn', function () {
            const id = $(this).data('id');
            console.log('Print button clicked for ID:', id);
            
            const printUrl = `/Dashboard/PurchaseReturns/View?id=${id}`;
            console.log('Opening print URL:', printUrl);
            
            // Open the view page in a new window
            const printWindow = window.open(printUrl, '_blank', 'width=1000,height=800');
            
            if (!printWindow) {
                console.error('Failed to open print window. Please check popup blocker.');
                alert('Failed to open print window. Please allow popups for this site.');
                return;
            }
            
            // Try multiple approaches to trigger print
            let attempts = 0;
            const maxAttempts = 3;
            
            const tryPrint = () => {
                attempts++;
                console.log(`Print attempt ${attempts}`);
                
                try {
                    if (printWindow.document.readyState === 'complete') {
                        console.log('Document ready, triggering print');
                        printWindow.print();
                        printWindow.close();
                    } else if (attempts < maxAttempts) {
                        console.log('Document not ready, retrying...');
                        setTimeout(tryPrint, 1000);
                    } else {
                        console.log('Max attempts reached, forcing print');
                        printWindow.print();
                        printWindow.close();
                    }
                } catch (error) {
                    console.error('Error during print:', error);
                    if (attempts < maxAttempts) {
                        setTimeout(tryPrint, 1000);
                    } else {
                        printWindow.close();
                    }
                }
            };
            
            // Start trying to print after a short delay
            setTimeout(tryPrint, 500);
        });

        // Initialize tooltips for status badges and buttons
        setTimeout(() => {
            this.initializeTooltips();
        }, 10);
    }

    async loadData(criteria) {
        this.showLoading(true);
        try {
            const response = await $.get('/api/PurchaseReturns/search', criteria);
            if (response.success) {
                this.renderTable(response.data.items);
                this.renderPagination(response.data);
                this.updateSummary(response.data);
            } else {
                this.renderTable([]);
                this.renderPagination(null);
                this.updateSummary(null);
            }
        } catch (error) {
            console.error('Error loading purchase returns:', error);
            this.renderTable([]);
            this.renderPagination(null);
            this.updateSummary(null);
        } finally {
            this.showLoading(false);
        }
    }

    renderTable(items) {
        const $tbody = $('#dataTableBody');
        $tbody.empty();

        if (!items || items.length === 0) {
            $tbody.append('<tr><td colspan="8" class="text-center">No data found</td></tr>');
            return;
        }

        items.forEach(item => {
            const status = item.status;
            const statusText = item.statusText || this.getStatusText(status);
            const id = item.id;

            // Determine which buttons to show based on status
            const showEdit = (status === 1); // Draft
            const showDelete = true; // Draft
            const showPay = !(status == 4 || status == 5);

            const editButton = showEdit
                ? `<a class="btn btn-sm btn-primary" href="/PurchaseReturns/Edit/${id}" data-bs-toggle="tooltip" title="Edit"><i class="fas fa-edit"></i></a>`
                : '';

            const viewButton = `<a class="btn btn-sm btn-info"  href="/Dashboard/PurchaseReturns/View?id=${id}" data-bs-toggle="tooltip" title="View"><i class="fas fa-eye"></i></a>`;

            const printButton = `<button class="btn btn-sm btn-secondary print-btn" data-id="${id}" data-bs-toggle="tooltip" title="Print"><i class="fas fa-print"></i></button>`;

            const applyAsCreditButton = showPay
            ?
            `<button class="btn btn-sm btn-warning apply-as-credit-btn"
                data-id="${id}" 
                data-reference-code="${item.referenceCode || ''}" 
                data-supplier-name="${item.supplierName || ''}" 
                data-available-balance="${item.availableBalance || 0}"
                data-original-invoice-ref-code="${item.originalInvoiceRefCode || ''}"
                data-original-invoice-remaining-to-pay="${item.originalInvoiceRemainingToPay || 0}"
                data-bs-toggle="tooltip" title="استخدام المرتجع كرصيد على فاتورة مشتريات"><i class="fas fa-credit-card"></i></button>`
                : '';

            const receiveRefundButton = showPay
                ?
            `<button class="btn btn-sm btn-success receive-refund-btn"
                data-id="${id}" 
                data-reference-code="${item.referenceCode || ''}" 
                data-supplier-name="${item.supplierName || ''}" 
                data-available-balance="${item.availableBalance || 0}"
                data-original-invoice-ref-code="${item.originalInvoiceRefCode || ''}"
                data-original-invoice-remaining-to-pay="${item.originalInvoiceRemainingToPay || 0}"
                data-bs-toggle="tooltip" title="استلام قيمة المرتجع من المورد"><i class="fas fa-hand-holding-usd"></i></button>`
                : '';

            const deleteButton = showDelete
                ? `<button class="btn btn-sm btn-danger delete-btn" data-id="${id}" data-bs-toggle="tooltip" title="Delete"><i class="fas fa-trash"></i></button>`
                : '';

            const row = `
                <tr>
                    <td class="text-center">${item.referenceCode || ''}</td>
                    <td class="text-center">${this.formatDate(item.returnDate)}</td>
                    <td class="text-center">${item.supplierName || ''}</td>
                    <td class="text-center">
                        ${item.originalInvoiceId ? 
                            `<a href="/Dashboard/PurchaseInvoices/View?id=${item.originalInvoiceId}" class="text-decoration-none" data-bs-toggle="tooltip" title="View Original Invoice">
                                ${item.originalInvoiceRefCode || ''}
                            </a>` : 
                            '-'}
                    </td>
                    <td class="text-center">${this.formatMoney(item.netTotal)}</td>
                    <td class="text-center">${this.formatMoney(item.availableBalance)}</td>
                    <td class="text-center">
                        <span class="badge ${this.getStatusClass(status)}" data-bs-toggle="tooltip" title="${statusText}">${statusText}</span>
                    </td>
                    <td class="text-center">
                        <div class="d-flex gap-1 justify-content-center">
                            ${editButton}
                            ${viewButton}
                            ${printButton}
                            ${applyAsCreditButton}
                            ${receiveRefundButton}
                            ${deleteButton}
                        </div>
                    </td>
                </tr>
            `;
            $tbody.append(row);
        });

        // Initialize tooltips for status badges and buttons
        setTimeout(() => {
            this.initializeTooltips();
        }, 10);
    }

    renderPagination(data) {
        const $pagination = $('#paginationList');
        $pagination.empty();

        if (!data || data.totalPages <= 1) {
            return;
        }

        const { pageNumber, totalPages } = data;

        // Previous
        const prevDisabled = pageNumber <= 1 ? 'disabled' : '';
        $pagination.append(`
            <li class="page-item prev ${prevDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber - 1}"
                   ${prevDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

        // Page numbers
        const start = Math.max(1, pageNumber - 2);
        const end = Math.min(totalPages, pageNumber + 2);

        if (start > 1) {
            $pagination.append(`<li class="page-item"><a class="page-link" href="javascript:void(0);" data-page="1">1</a></li>`);
            if (start > 2) {
                $pagination.append(`<li class="page-item disabled"><a class="page-link" href="javascript:void(0);">...</a></li>`);
            }
        }

        for (let i = start; i <= end; i++) {
            const active = i === pageNumber ? 'active' : '';
            $pagination.append(`
                <li class="page-item ${active}">
                    <a class="page-link" href="javascript:void(0);" data-page="${i}">${i}</a>
                </li>
            `);
        }

        if (end < totalPages) {
            if (end < totalPages - 1) {
                $pagination.append(`<li class="page-item disabled"><a class="page-link" href="javascript:void(0);">...</a></li>`);
            }
            $pagination.append(`<li class="page-item"><a class="page-link" href="javascript:void(0);" data-page="${totalPages}">${totalPages}</a></li>`);
        }

        // Next
        const nextDisabled = pageNumber >= totalPages ? 'disabled' : '';
        $pagination.append(`
            <li class="page-item next ${nextDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber + 1}"
                   ${nextDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

        // Page click handlers
        $pagination.find('a.page-link').on('click', (e) => {
            e.preventDefault();
            const page = parseInt($(e.target).closest('a').data('page'), 10);
            if (page && page !== this.currentState.pageNumber) {
                this.currentState.pageNumber = page;
                this.loadData(this.currentState);
            }
        });
    }

    updateSummary(data) {
        if (data) {
            this.updateResultsSummary(data);
            this.updateCounters(data);
        } else {
            $('#resultsSummary').text('0');
            $('#startItem').text('0');
            $('#endItem').text('0');
            $('#totalRecords').text('0');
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

    showLoading(show) {
        if (show) {
            $('#loadingOverlay').show();
        } else {
            $('#loadingOverlay').hide();
        }
    }

    initializeDataTable() {
        // Initialize DataTable with export functionality
        this.dataTable = $('#purchaseReturnsTable').DataTable({
            paging: false,
            searching: false,
            ordering: false,
            info: false,
            lengthChange: false,
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel',
                    text: '<i class="fas fa-file-excel me-2"></i>Excel',
                    className: 'dropdown-item',
                    title: 'Purchase Returns Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `PurchaseReturns_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Purchase Returns Report',
                    exportOptions: {
                        columns: ':not(:last-child)'
                    },
                    customize: function (win) {
                        $(win.document.body).find('table')
                            .addClass('compact')
                            .css('font-size', 'inherit');
                        $(win.document.body).prepend(
                            '<div style="text-align: right; margin-bottom: 20px; font-size: 10pt; color: #666;">' +
                            'Printed on: ' + new Date().toLocaleDateString() +
                            '</div>'
                        );
                    }
                }
            ]
        });

        // Move DataTables buttons to custom dropdown
        $('.dt-buttons').hide();
        $('.dt-buttons button').each(function () {
            const $button = $(this);
            const $listItem = $('<li>')
                .addClass('dropdown-item');

            $listItem.append($button);
            $('#exportButtons').append($listItem);
        });
    }

    initializeTooltips() {
        // Initialize tooltips if any are present
        const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl);
        });
    }

    // Helper methods
    formatDate(dateStr) {
        if (!dateStr) return '';
        const date = new Date(dateStr);
        return date.toLocaleDateString();
    }

    formatMoney(amount) {
        if (amount === null || amount === undefined) return '0.00';
        return parseFloat(amount).toFixed(2);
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

    getStatusClass(status) {
        switch (status) {
            case 1:
                return 'bg-secondary';
            case 2:
                return 'bg-success';
            case 3:
                return 'bg-info';
            case 4:
                return 'bg-success';
            case 5:
                return 'bg-danger';
            default:
                return 'bg-secondary';
        }
    }

    // Load accounts for refund modal
    loadAccountsForRefund() {
        const $accountSelect = $('#receiveRefundAccountId');
        $accountSelect.empty().append('<option value="">اختر الحساب</option>');

        $.get('/api/ChartOfAccounts')
            .done(function(response) {
                console.log('Accounts API response:', response); // Debug log
                if (response.success && response.data) {
                    response.data.forEach(account => {
                        console.log('Account:', account); // Debug log each account
                        const accountName = account.name || account.Name || 'Unknown';
                        $accountSelect.append(`<option value="${account.id}">${accountName}</option>`);
                    });
                }
            })
            .fail(function(xhr) {
                console.error('Failed to load accounts:', xhr);
                alert.Error2('Failed to load accounts');
            });
    }
}

// Global functions for button onclick handlers
function handleSearch() {
    if (window.purchaseReturnsPagination) {
        window.purchaseReturnsPagination.currentState.pageNumber = 1;
        window.purchaseReturnsPagination.loadData(window.purchaseReturnsPagination.currentState);
    }
}

function clearFilters() {
    if (window.purchaseReturnsPagination) {
        // Reset all filters
        window.purchaseReturnsPagination.currentState = {
            pageNumber: 1,
            pageSize: parseInt($('#pageSizeSelect').val(), 10) || 10,
            supplierId: null,
            warehouseId: null,
            status: null,
            startDate: null,
            endDate: null,
            referenceCode: null
        };

        // Reset UI
        $('#supplierFilter').val('');
        $('#warehouseFilter').val('');
        $('#statusFilter').val('');
        $('#referenceCodeFilter').val('');
        $('#dateFromFilter').val('');
        $('#dateToFilter').val('');

        // Reload data
        window.purchaseReturnsPagination.loadData(window.purchaseReturnsPagination.currentState);
    }
}

// Initialize on document ready
let purchaseReturnsPagination;
$(document).ready(function () {
    purchaseReturnsPagination = new PurchaseReturnsPagination();
    window.purchaseReturnsPagination = purchaseReturnsPagination;
});
