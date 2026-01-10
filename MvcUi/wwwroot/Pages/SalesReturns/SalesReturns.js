class SalesReturnsPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            customerId: null,
            warehouseId: null,
            status: null,
            startDate: null,
            endDate: null,
            referenceCode: null
        };

        this.dataTable = null;
        this.customers = [];
        this.warehouses = [];
        this.init();
    }

    async init() {
        await this.loadCustomers();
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

    async loadCustomers() {
        try {
            const response = await $.get('/api/Customers');
            if (response.success && response.data) {
                this.customers = response.data;
                this.populateCustomerFilter();
            }
        } catch (error) {
            this.customers = [];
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
            this.warehouses = [];
        }
    }

    populateCustomerFilter() {
        const $filter = $('#customerFilter');
        this.customers.forEach(c => {
            const id = c.id || c.Id;
            const name = c.name || c.Name;
            $filter.append(`<option value="${id}">${name}</option>`);
        });
    }

    populateWarehouseFilter() {
        const $filter = $('#warehouseFilter');
        this.warehouses.forEach(w => {
            const id = w.id || w.Id;
            const name = w.name || w.Name;
            $filter.append(`<option value="${id}">${name}</option>`);
        });
    }

    setupEventListeners() {
        const self = this;

        $('#customerFilter').on('change', function () {
            self.currentState.customerId = $(this).val() || null;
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

        $('#pageSizeSelect').on('change', function () {
            self.currentState.pageSize = parseInt($(this).val(), 10);
            self.currentState.pageNumber = 1;
            self.loadData(self.currentState);
        });

        $(document).on('click', '.apply-as-credit-btn', function () {
            const $btn = $(this);
            const id = $btn.data('id');
            const referenceCode = $btn.data('reference-code');
            const customerName = $btn.data('customer-name');
            const availableBalance = $btn.data('available-balance');
            const originalInvoiceRefCode = $btn.data('original-invoice-ref-code');
            const originalInvoiceRemainingToPay = $btn.data('original-invoice-remaining-to-pay');

            $('#applyAsCreditSalesReturnId').val(id);
            $('#applyAsCreditReferenceCode').text(referenceCode || '-');
            $('#applyAsCreditCustomerName').text(customerName || '-');
            $('#applyAsCreditOriginalInvoiceRefCode').text(originalInvoiceRefCode || '-');
            $('#applyAsCreditOriginalInvoiceRemainingToPay').text(originalInvoiceRemainingToPay ? parseFloat(originalInvoiceRemainingToPay).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '0.00');
            $('#applyAsCreditAvailableBalance').text(availableBalance ? parseFloat(availableBalance).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '0.00');
            $('#applyAsCreditUsedAmount').val('');
            $('#applyAsCreditForm').find('.field-validation-error').text('').removeClass('field-validation-error').addClass('field-validation-valid');
            $('#applyAsCreditModal').modal('show');
        });

        $(document).on('click', '.receive-refund-btn', function () {
            const $btn = $(this);
            const id = $btn.data('id');
            const referenceCode = $btn.data('reference-code');
            const customerName = $btn.data('customer-name');
            const availableBalance = $btn.data('available-balance');
            const originalInvoiceRefCode = $btn.data('original-invoice-ref-code');
            const originalInvoiceRemainingToPay = $btn.data('original-invoice-remaining-to-pay');

            $('#receiveRefundSalesReturnId').val(id);
            $('#receiveRefundReferenceCode').text(referenceCode || '-');
            $('#receiveRefundCustomerName').text(customerName || '-');
            $('#receiveRefundOriginalInvoiceRefCode').text(originalInvoiceRefCode || '-');
            $('#receiveRefundOriginalInvoiceRemainingToPay').text(originalInvoiceRemainingToPay ? parseFloat(originalInvoiceRemainingToPay).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '0.00');
            $('#receiveRefundAvailableBalance').text(availableBalance ? parseFloat(availableBalance).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '0.00');
            $('#receiveRefundForm')[0].reset();
            $('#receiveRefundPaymentDate').val(new Date().toISOString().split('T')[0]);
            $('#receiveRefundForm').find('.field-validation-error').text('').removeClass('field-validation-error').addClass('field-validation-valid');
            self.loadAccountsForRefund();
            $('#receiveRefundModal').modal('show');
        });

        $(document).on('click', '.approve-sales-return-btn', function () {
            const id = $(this).data('id');

            if (!id) return;

            if (!confirm('Approve this sales return?')) {
                return;
            }

            const $btn = $(this);
            const originalHtml = $btn.html();
            $btn.prop('disabled', true);
            $btn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>');

            $.ajax({
                url: '/api/SalesReturns/approve',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(id),
                success: function (response) {
                    if (response && response.success) {
                        if (typeof alert !== 'undefined' && alert.Success2) {
                            alert.Success2(response.message || 'Approved successfully');
                        }
                        window.salesReturnsPagination.loadData(window.salesReturnsPagination.currentState);
                    } else {
                        if (typeof alert !== 'undefined' && alert.Error2) {
                            alert.Error2((response && response.message) ? response.message : 'Failed to approve');
                        }
                    }
                },
                error: function (xhr) {
                    let errorMessage = 'Failed to approve';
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
                    }
                },
                complete: function () {
                    $btn.prop('disabled', false);
                    $btn.html(originalHtml);
                }
            });
        });

        $('#saveApplyAsCredit').on('click', function () {
            const $form = $('#applyAsCreditForm');
            $form.find('.field-validation-valid').text('').removeClass('field-validation-error').addClass('field-validation-valid');

            const salesReturnId = $('#applyAsCreditSalesReturnId').val();
            const usedAmount = $('#applyAsCreditUsedAmount').val();

            if (!usedAmount || usedAmount <= 0) {
                const $errorMsg = $('#applyAsCreditUsedAmount').next('.field-validation-valid');
                $errorMsg.text('Please enter a valid amount').removeClass('field-validation-valid').addClass('field-validation-error');
                return;
            }

            const data = {
                salesReturnId: salesReturnId,
                creditAmount: parseFloat(usedAmount)
            };

            const $btn = $(this);
            const originalBtnText = $btn.html();
            $btn.prop('disabled', true);
            $btn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Processing...');

            $.ajax({
                url: '/api/SalesReturnUsages/use-return-to-pay',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(data),
                success: function (response) {
                    if (response.success) {
                        $('#applyAsCreditModal').modal('hide');
                        if (typeof alert !== 'undefined' && alert.Success2) {
                            alert.Success2(response.message || 'Applied as credit successfully');
                        }
                        window.salesReturnsPagination.loadData(window.salesReturnsPagination.currentState);
                    } else {
                        if (typeof alert !== 'undefined' && alert.Error2) {
                            alert.Error2(response.message || 'Failed to apply as credit');
                        }
                    }
                },
                error: function (xhr) {
                    let errorMessage = 'Failed to apply as credit';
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
                    }
                },
                complete: function () {
                    $btn.prop('disabled', false);
                    $btn.html(originalBtnText);
                }
            });
        });

        $('#saveReceiveRefund').on('click', function () {
            const $form = $('#receiveRefundForm');
            $form.find('.field-validation-valid').text('').removeClass('field-validation-error').addClass('field-validation-valid');

            const salesReturnId = $('#receiveRefundSalesReturnId').val();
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

            if (hasError) return;

            const data = {
                salesReturnId: salesReturnId,
                accountId: accountId,
                totalAmount: parseFloat(totalAmount),
                paymentDate: paymentDate,
                description: description
            };

            const $btn = $(this);
            const originalBtnText = $btn.html();
            $btn.prop('disabled', true);
            $btn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Processing...');

            $.ajax({
                url: '/api/SalesReturnUsages/refund-to-customer',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(data),
                success: function (response) {
                    if (response.success) {
                        $('#receiveRefundModal').modal('hide');
                        if (typeof alert !== 'undefined' && alert.Success2) {
                            alert.Success2(response.message || 'Refund received successfully');
                        }
                        window.salesReturnsPagination.loadData(window.salesReturnsPagination.currentState);
                    } else {
                        if (typeof alert !== 'undefined' && alert.Error2) {
                            alert.Error2(response.message || 'Failed to receive refund');
                        }
                    }
                },
                error: function (xhr) {
                    let errorMessage = 'Failed to receive refund';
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
                    }
                },
                complete: function () {
                    $btn.prop('disabled', false);
                    $btn.html(originalBtnText);
                }
            });
        });

        $(document).on('click', '.print-btn', function () {
            const id = $(this).data('id');
            const printUrl = `/Dashboard/SalesReturns/View?id=${id}`;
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

        setTimeout(() => {
            this.initializeTooltips();
        }, 10);
    }

    async loadData(criteria) {
        this.showLoading(true);
        try {
            const query = {
                pageNumber: criteria.pageNumber,
                pageSize: criteria.pageSize,
                customerId: criteria.customerId,
                warehouseId: criteria.warehouseId,
                returnStatus: criteria.status,
                startDate: criteria.startDate,
                endDate: criteria.endDate,
                referenceCode: criteria.referenceCode
            };

            const response = await $.get('/api/SalesReturns/search', query);
            if (response.success) {
                const items = (response.data && response.data.items) ? response.data.items : [];
                this.renderTable(items);
                this.renderPagination(response.data);
                this.updateSummary(response.data);
            } else {
                this.renderTable([]);
                this.renderPagination(null);
                this.updateSummary(null);
            }
        } catch (error) {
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

            const showEdit = (status === 1);
            const showApprove = (status === 1);
            const showPay = !(status == 4 || status == 5);

            const editButton = showEdit
                ? `<a class="btn btn-sm btn-primary" href="/Dashboard/SalesReturns/Edit?salesReturnId=${id}" data-bs-toggle="tooltip" title="Edit"><i class="fas fa-edit"></i></a>`
                : '';

            const viewButton = `<a class="btn btn-sm btn-info" href="/Dashboard/SalesReturns/View?id=${id}" data-bs-toggle="tooltip" title="View"><i class="fas fa-eye"></i></a>`;
            const printButton = `<button class="btn btn-sm btn-secondary print-btn" data-id="${id}" data-bs-toggle="tooltip" title="Print"><i class="fas fa-print"></i></button>`;

            const approveButton = showApprove
                ? `<button class="btn btn-sm btn-success approve-sales-return-btn" data-id="${id}" data-bs-toggle="tooltip" title="Approve">
                        <i class="fas fa-check"></i>
                   </button>`
                : '';

            const applyAsCreditButton = showPay
                ? `<button class="btn btn-sm btn-warning apply-as-credit-btn"
                    data-id="${id}"
                    data-reference-code="${item.referenceCode || ''}"
                    data-customer-name="${item.customerName || ''}"
                    data-available-balance="${item.availableBalance || 0}"
                    data-original-invoice-ref-code="${item.originalInvoiceRefCode || ''}"
                    data-original-invoice-remaining-to-pay="${item.originalInvoiceRemainingToPay || 0}"
                    data-bs-toggle="tooltip" title="Apply as credit"><i class="fas fa-credit-card"></i></button>`
                : '';

            const receiveRefundButton = showPay
                ? `<button class="btn btn-sm btn-success receive-refund-btn"
                    data-id="${id}"
                    data-reference-code="${item.referenceCode || ''}"
                    data-customer-name="${item.customerName || ''}"
                    data-available-balance="${item.availableBalance || 0}"
                    data-original-invoice-ref-code="${item.originalInvoiceRefCode || ''}"
                    data-original-invoice-remaining-to-pay="${item.originalInvoiceRemainingToPay || 0}"
                    data-bs-toggle="tooltip" title="Refund to customer"><i class="fas fa-hand-holding-usd"></i></button>`
                : '';

            const originalInvoiceCell = item.originalInvoiceId
                ? `<a href="/Dashboard/SalesInvoices/View?id=${item.originalInvoiceId}" class="text-decoration-none" data-bs-toggle="tooltip" title="View Original Invoice">
                        ${item.originalInvoiceRefCode || 'View'}
                   </a>`
                : '-';

            const row = `
                <tr>
                    <td class="text-center">${item.referenceCode || ''}</td>
                    <td class="text-center">${this.formatDate(item.returnDate)}</td>
                    <td class="text-center">${item.customerName || ''}</td>
                    <td class="text-center">${originalInvoiceCell}</td>
                    <td class="text-center">${this.formatMoney(item.netTotal)}</td>
                    <td class="text-center">${this.formatMoney(item.availableBalance)}</td>
                    <td class="text-center">
                        <span class="badge ${this.getStatusClass(status)}" data-bs-toggle="tooltip" title="${statusText}">${statusText}</span>
                    </td>
                    <td class="text-center">
                        <div class="d-flex gap-1 justify-content-center">
                            ${editButton}
                            ${approveButton}
                            ${viewButton}
                            ${printButton}
                            ${applyAsCreditButton}
                            ${receiveRefundButton}
                        </div>
                    </td>
                </tr>
            `;
            $tbody.append(row);
        });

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

        const pageNumber = data.pageNumber;
        const totalPages = data.totalPages;

        const prevDisabled = pageNumber <= 1 ? 'disabled' : '';
        $pagination.append(`
            <li class="page-item prev ${prevDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber - 1}"
                   ${prevDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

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

        const nextDisabled = pageNumber >= totalPages ? 'disabled' : '';
        $pagination.append(`
            <li class="page-item next ${nextDisabled}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber + 1}"
                   ${nextDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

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

    showLoading(show) {
        if (show) {
            $('#loadingOverlay').show();
        } else {
            $('#loadingOverlay').hide();
        }
    }

    initializeDataTable() {
        this.dataTable = $('#salesReturnsTable').DataTable({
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
                    title: 'Sales Returns Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `SalesReturns_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Sales Returns Report',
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

        $('.dt-buttons').hide();
        $('.dt-buttons button').each(function () {
            const $button = $(this);
            const $listItem = $('<li>').addClass('dropdown-item');
            $listItem.append($button);
            $('#exportButtons').append($listItem);
        });
    }

    initializeTooltips() {
        const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl);
        });
    }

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
                return 'Partially Used';
            case 4:
                return 'Fully Used';
            case 5:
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

    loadAccountsForRefund() {
        const $accountSelect = $('#receiveRefundAccountId');
        $accountSelect.empty().append('<option value="">اختر الحساب</option>');

        $.get('/api/ChartOfAccounts')
            .done(function (response) {
                if (response.success && response.data) {
                    response.data.forEach(account => {
                        const accountName = account.name || account.Name || 'Unknown';
                        const id = account.id || account.Id;
                        $accountSelect.append(`<option value="${id}">${accountName}</option>`);
                    });
                }
            })
            .fail(function () {
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2('Failed to load accounts');
                }
            });
    }
}

function handleSearch() {
    if (window.salesReturnsPagination) {
        window.salesReturnsPagination.currentState.pageNumber = 1;
        window.salesReturnsPagination.loadData(window.salesReturnsPagination.currentState);
    }
}

function clearFilters() {
    if (window.salesReturnsPagination) {
        window.salesReturnsPagination.currentState = {
            pageNumber: 1,
            pageSize: window.salesReturnsPagination.currentState.pageSize,
            customerId: null,
            warehouseId: null,
            status: null,
            startDate: null,
            endDate: null,
            referenceCode: null
        };

        $('#customerFilter').val('');
        $('#warehouseFilter').val('');
        $('#statusFilter').val('');
        $('#referenceCodeFilter').val('');
        $('#dateFromFilter').val('');
        $('#dateToFilter').val('');

        window.salesReturnsPagination.loadData(window.salesReturnsPagination.currentState);
    }
}

$(document).ready(function () {
    window.salesReturnsPagination = new SalesReturnsPagination();
});
