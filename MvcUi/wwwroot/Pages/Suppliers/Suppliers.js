class SuppliersPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            searchTerm: '',
            overdueOnly: false
        };

        this.dataTable = null;
        this.init();
    }

    async init() {
        console.log('Initializing SuppliersPagination...');
        this.loadData(this.currentState);
        this.setupEventListeners();
        this.initializeTooltips();

        setTimeout(() => {
            this.initializeDataTable();
        }, 100);
    }

    setupEventListeners() {
        // Search input
        $('#searchTermFilter').on('input', (e) => {
            this.currentState.searchTerm = e.target.value;
        });

        // Overdue only checkbox
        $('#overdueOnlyFilter').on('change', (e) => {
            this.currentState.overdueOnly = e.target.checked;
        });

        // Page size change
        $('#pageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = parseInt(e.target.value);
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });

        // Search button
        window.handleSearch = () => {
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        };

        // Clear filters
        window.clearFilters = () => {
            this.currentState = {
                pageNumber: 1,
                pageSize: parseInt($('#pageSizeSelect').val()) || 10,
                searchTerm: '',
                overdueOnly: false
            };
            
            $('#searchTermFilter').val('');
            $('#overdueOnlyFilter').prop('checked', false);
            
            this.loadData(this.currentState);
        };
    }

    async loadData(criteria) {
        this.showLoading(true);
        try {
            const response = await $.get('/api/Suppliers/search', criteria);
            if (response.success) {
                // API returns data directly with pagination info
                const items = response.data.items || [];
                const paginationData = response.data;
                
                this.renderTable(items);
                this.renderPagination(paginationData);
                this.updateSummary(paginationData);
            } else {
                console.error('Error loading suppliers:', response.message);
            }
        } catch (error) {
            console.error('Error loading suppliers:', error);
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
            const status = item.isDeleted ? 'Deleted' : (item.balance < 0 ? 'Overdue' : 'Active');
            const statusClass = item.isDeleted ? 'bg-danger' : (item.balance < 0 ? 'bg-warning' : 'bg-success');
            const id = item.id;

            const viewButton = `<a class="btn btn-sm btn-info" href="/Dashboard/Suppliers/Details?id=${id}" data-bs-toggle="tooltip" title="View"><i class="fas fa-eye"></i></a>`;
            const editButton = `<a class="btn btn-sm btn-primary" href="/Dashboard/Suppliers/Details?id=${id}" data-bs-toggle="tooltip" title="Edit"><i class="fas fa-edit"></i></a>`;
            const deleteButton = `<button class="btn btn-sm btn-danger delete-btn" data-id="${id}" data-bs-toggle="tooltip" title="Delete"><i class="fas fa-trash"></i></button>`;

            const row = `
                <tr>
                    <td class="text-center">${item.referenceCode || ''}</td>
                    <td class="text-center">${item.name || ''}</td>
                    <td class="text-center">${item.phone || ''}</td>
                    <td class="text-center">${item.email || ''}</td>
                    <td class="text-center">${this.formatMoney(item.balance)}</td>
                    <td class="text-center">${this.formatMoney(item.overdueBalance)}</td>
                    <td class="text-center">
                        <span class="badge ${statusClass}">${status}</span>
                    </td>
                    <td class="text-center">
                        <div class="d-flex gap-1 justify-content-center">
                            ${viewButton}
                            ${editButton}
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

        if (!data || data.totalPages <= 1) return;

        const currentPage = data.pageNumber || 1;
        const totalPages = data.totalPages || 1;
        const totalCount = data.totalRecords || 0;

        // Previous button
        const prevDisabled = currentPage <= 1 ? 'disabled' : '';
        $pagination.append(`
            <li class="page-item ${prevDisabled}">
                <a class="page-link" href="#" data-page="${currentPage - 1}" tabindex="-1">
                    <i class="fas fa-chevron-left"></i>
                </a>
            </li>
        `);

        // Page numbers
        let startPage = Math.max(1, currentPage - 2);
        let endPage = Math.min(totalPages, startPage + 4);

        if (endPage - startPage < 4) {
            startPage = Math.max(1, endPage - 4);
        }

        for (let i = startPage; i <= endPage; i++) {
            const active = i === currentPage ? 'active' : '';
            $pagination.append(`
                <li class="page-item ${active}">
                    <a class="page-link" href="#" data-page="${i}">${i}</a>
                </li>
            `);
        }

        // Next button
        const nextDisabled = currentPage >= totalPages ? 'disabled' : '';
        $pagination.append(`
            <li class="page-item ${nextDisabled}">
                <a class="page-link" href="#" data-page="${currentPage + 1}">
                    <i class="fas fa-chevron-right"></i>
                </a>
            </li>
        `);

        // Pagination click events
        $pagination.find('a.page-link').on('click', (e) => {
            e.preventDefault();
            const page = parseInt($(e.target).closest('a').data('page'));
            if (page && page !== this.currentState.pageNumber) {
                this.currentState.pageNumber = page;
                this.loadData(this.currentState);
            }
        });
    }

    updateSummary(data) {
        if (!data) return;

        const totalCount = data.totalRecords || 0;
        const currentPage = data.pageNumber || 1;
        const pageSize = data.pageSize || 10;
        
        const startItem = totalCount === 0 ? 0 : (currentPage - 1) * pageSize + 1;
        const endItem = Math.min(currentPage * pageSize, totalCount);

        $('#startItem').text(startItem);
        $('#endItem').text(endItem);
        $('#totalRecords').text(totalCount);
        $('#resultsSummary').text(` ${totalCount}`);
    }

    initializeDataTable() {
        // Initialize DataTable with export functionality
        this.dataTable = $('#suppliersTable').DataTable({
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
                    title: 'Suppliers Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `Suppliers_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Suppliers Report',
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

    showLoading(show) {
        if (show) {
            $('#loadingOverlay').show();
        } else {
            $('#loadingOverlay').hide();
        }
    }

    // Helper methods
    formatMoney(amount) {
        if (amount === null || amount === undefined) return '0.00';
        return parseFloat(amount).toFixed(2);
    }
}

// Initialize when DOM is ready
$(document).ready(function() {
    new SuppliersPagination();
});
