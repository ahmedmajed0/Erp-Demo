class SupplierPaymentVouchersPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            supplierId: null,
            accountId: null,
            referenceCode: null,
            minAmount: null,
            maxAmount: null,
            startDate: null,
            endDate: null
        };

        this.dataTable = null;
        this.suppliers = [];
        this.accounts = [];
        this.init();
    }

    async deleteSupplierPaymentVoucher(id) {
        if (!id) {
            console.error('Invalid supplier payment voucher ID');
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
            $('#loadingOverlay').show();

            const response = await $.ajax({
                url: '/api/SupplierPaymentVouchers/delete',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(id)
            });

            if (response && response.success) {
                if (typeof alert !== 'undefined' && alert.Success2) {
                    alert.Success2(response.message || 'Voucher deleted successfully');
                } else {
                    alert(response.message || 'Voucher deleted successfully');
                }

                this.loadData(this.currentState);
            } else {
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2((response && (response.message || response.Message)) || 'Failed to delete voucher');
                } else {
                    alert((response && (response.message || response.Message)) || 'Failed to delete voucher');
                }
            }
        } catch (error) {
            console.error('Error deleting supplier payment voucher:', error);

            let errorMessage = 'Failed to delete voucher';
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

    async init() {
        await this.loadSuppliers();
        await this.loadAccounts();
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
            this.suppliers = [];
        }
    }

    async loadAccounts() {
        try {
            const response = await $.get('/api/ChartOfAccounts');
            if (response.success && response.data) {
                this.accounts = response.data;
                this.populateAccountFilter();
            }
        } catch (error) {
            this.accounts = [];
        }
    }

    populateSupplierFilter() {
        const $supplierFilter = $('#supplierFilter');
        this.suppliers.forEach(supplier => {
            const name = supplier.Name || supplier.name || 'Unknown';
            const id = supplier.Id || supplier.id;
            $supplierFilter.append($('<option>', { value: id, text: name }));
        });
    }

    populateAccountFilter() {
        const $accountFilter = $('#accountFilter');
        this.accounts.forEach(acc => {
            const name = acc.Name || acc.name || acc.AccountName || acc.accountName || acc.NameEn || acc.nameEn || 'Unknown';
            const id = acc.Id || acc.id;
            $accountFilter.append($('<option>', { value: id, text: name }));
        });
    }

    initializeTooltips() {
        $('[data-bs-toggle="tooltip"]').tooltip();
    }

    initializeDataTable() {
        this.dataTable = $('#supplierPaymentVouchersTable').DataTable({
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
            order: [[1, 'desc']],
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
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Supplier Payment Vouchers Report',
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

        $('#supplierFilter, #accountFilter, #referenceCodeFilter, #minAmountFilter, #maxAmountFilter, #dateFromFilter, #dateToFilter').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });
    }

    handleSearch() {
        const supplierId = $('#supplierFilter').val();
        const accountId = $('#accountFilter').val();
        const referenceCode = $('#referenceCodeFilter').val();
        const minAmount = $('#minAmountFilter').val();
        const maxAmount = $('#maxAmountFilter').val();
        const dateFromValue = $('#dateFromFilter').val();
        const dateToValue = $('#dateToFilter').val();

        this.currentState = {
            ...this.currentState,
            supplierId: supplierId || null,
            accountId: accountId || null,
            referenceCode: referenceCode || null,
            minAmount: minAmount || null,
            maxAmount: maxAmount || null,
            startDate: dateFromValue || null,
            endDate: dateToValue || null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    clearFilters() {
        $('#supplierFilter').val('');
        $('#accountFilter').val('');
        $('#referenceCodeFilter').val('');
        $('#minAmountFilter').val('');
        $('#maxAmountFilter').val('');
        $('#dateFromFilter').val('');
        $('#dateToFilter').val('');

        this.currentState = {
            ...this.currentState,
            supplierId: null,
            accountId: null,
            referenceCode: null,
            minAmount: null,
            maxAmount: null,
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
            supplierId: state.supplierId,
            accountId: state.accountId,
            referenceCode: state.referenceCode,
            minAmount: state.minAmount,
            maxAmount: state.maxAmount,
            startDate: state.startDate,
            endDate: state.endDate
        };

        Object.keys(criteria).forEach(key => {
            if (criteria[key] === null || criteria[key] === '') {
                delete criteria[key];
            }
        });

        $('#loadingOverlay').show();

        $.ajax({
            url: '/api/SupplierPaymentVouchers/search',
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
            error: () => {
                this.renderTable([]);
                this.renderPagination({ TotalPages: 0, PageNumber: 1 });
                this.updateCounters({ TotalRecords: 0, PageNumber: 1, PageSize: state.pageSize });
                this.updateResultsSummary({ TotalRecords: 0 });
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
                <td colspan="9" class="text-center py-4">
                    <div class="d-flex flex-column align-items-center text-muted">
                        <i class="bx bx-search-alt fs-1 mb-2"></i>
                        <h5>No supplier payment vouchers found</h5>
                        <p class="mb-0">Try adjusting your search or filter</p>
                    </div>
                </td>
            </tr>
        `);
            return;
        }

        items.forEach((v) => {
            const id = v.VoucherId || v.voucherId || v.Id || v.id;
            const referenceCode = v.ReferenceCode || v.referenceCode || '-';
            const paymentDate = v.PaymentDate || v.paymentDate;
            const paymentDateText = paymentDate ? new Date(paymentDate).toLocaleDateString() : '-';

            const supplierName = v.SupplierName || v.supplierName || '-';
            const accountName = v.AccountName || v.accountName || v.AccountNameEn || v.accountNameEn || v.AccountCode || v.accountCode || '-';

            const typeText = v.TypeText || v.typeText || '-';

            const totalAmount = (v.TotalAmount != null ? v.TotalAmount : v.totalAmount);
            const totalAmountText = (totalAmount != null) ? Number(totalAmount).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '-';

            const payOldFirst = (v.PayOldFirst != null ? v.PayOldFirst : v.payOldFirst);
            const payOldFirstText = (payOldFirst === true) ? 'Yes' : 'No';

            const desc = v.Description || v.description || '-';

            const viewButton = id
                ? `<a class="btn btn-sm btn-info" href="/Dashboard/SupplierPaymentVouchers/Preview?id=${id}" data-bs-toggle="tooltip" title="View">
                        <i class="fas fa-eye"></i>
                   </a>`
                : '';

            const deleteButton = id
                ? `
            <button class="btn btn-sm btn-danger delete-btn" data-id="${id}"
               data-bs-toggle="tooltip" title="Delete">
                <i class="fas fa-trash"></i>
            </button>
        `
                : '';

            const row = `
            <tr>
                <td class="text-center" dir="ltr">${referenceCode}</td>
                <td class="text-center">${paymentDateText}</td>
                <td class="text-center">${supplierName}</td>
                <td class="text-center">${accountName}</td>
                <td class="text-center">${typeText}</td>
                <td class="text-center" dir="ltr">${totalAmountText}</td>
                <td class="text-center">${payOldFirstText}</td>
                <td class="text-center">${desc}</td>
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

        if (!data) return;

        const pageNumber = data.PageNumber || data.pageNumber || 1;
        const totalPages = data.TotalPages || data.totalPages || 0;

        if (totalPages <= 1) return;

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
    if (supplierPaymentVouchersPagination) {
        supplierPaymentVouchersPagination.handleSearch();
    }
}

function clearFilters() {
    if (supplierPaymentVouchersPagination) {
        supplierPaymentVouchersPagination.clearFilters();
    }
}

let supplierPaymentVouchersPagination;

$(document).ready(() => {
    supplierPaymentVouchersPagination = new SupplierPaymentVouchersPagination();

    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber)) {
            supplierPaymentVouchersPagination.currentState.pageNumber = pageNumber;
            supplierPaymentVouchersPagination.loadData(supplierPaymentVouchersPagination.currentState);
        }
    });

    $(document).on('click', '.delete-btn', function (e) {
        e.preventDefault();
        e.stopPropagation();
        const id = $(this).data('id');
        if (id) {
            supplierPaymentVouchersPagination.deleteSupplierPaymentVoucher(id);
        }
    });
});
