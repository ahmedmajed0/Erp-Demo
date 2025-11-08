class WarehousesPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            searchTerm: ''
        };

        this.dataTable = null;
        this.init();
    }

    init() {
        this.loadData(this.currentState);

        // Initialize DataTable AFTER first data load
        setTimeout(() => {
            this.initializeDataTable();
        }, 100);

        // Search form submission
        $('#searchForm').on('submit', (e) => {
            e.preventDefault();
            this.handleSearch();
        });

        // Page size change
        $('#pageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = $(e.target).val();
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });
    }

    initializeDataTable() {
        this.dataTable = $('#warehousesTable').DataTable({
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
                    targets: 0,
                    orderable: true,
                    className: 'text-start'
                },
                {
                    targets: 1,
                    orderable: true,
                    className: 'text-start'
                },
                {
                    targets: 2,
                    orderable: true,
                    className: 'text-start'
                },
                {
                    targets: 3,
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
                    title: 'Warehouses Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `Warehouses_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Warehouses Report',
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

    handleSearch() {
        this.currentState.searchTerm = $('#searchInput').val().trim();
        this.currentState.pageNumber = 1;
        this.loadData(this.currentState);
    }

    loadData(state) {
        const criteria = {
            pageNumber: state.pageNumber,
            pageSize: state.pageSize,
            searchTerm: state.searchTerm
        };

        $.ajax({
            url: '/api/Warehouses/search',
            type: 'GET',
            data: criteria,
            success: (response) => {
                if (response.success) {
                    this.renderTable(response.data.items);
                    this.renderPagination(response.data);
                    this.updateCounters(response.data);

                    if (this.dataTable) {
                        this.dataTable.clear();
                        this.dataTable.rows.add($('#dataTableBody tr')).draw(false);
                    }
                } else {
                    this.renderTable([]);
                    if (typeof alert !== 'undefined' && alert.Error2) {
                        alert.Error2(response.message);
                    }
                }
            },
            error: (xhr, status, error) => {
                console.error('Error loading data:', error);
                if (typeof toastr !== 'undefined') {
                    toastr.error('Failed to load warehouses. Please try again.');
                } else {
                    alert('Failed to load warehouses. Please try again.');
                }
            }
        });
    }

    renderTable(items) {
        const $tableBody = $('#dataTableBody');
        $tableBody.empty();

        if (items.length === 0) {
            $tableBody.append(`
                <tr>
                    <td colspan="4" class="text-center py-3">
                        <div class="d-flex flex-column align-items-center">
                            <i class="bx bx-search-alt fs-1 text-muted mb-2"></i>
                            <h5 class="text-muted">No warehouses found</h5>
                            <p class="text-muted mb-0">Try adjusting your search or filter</p>
                        </div>
                    </td>
                </tr>
            `);
            return;
        }

        items.forEach((warehouse) => {
            let actionColumn = `
                <div class="action-buttons">
                    <a href="/Dashboard/Warehouses/Details?id=${warehouse.id}" class="btn-action btn-edit" title="Edit">
 <i class="fas fa-edit"></i>
                    </a>
                    <a href="/Dashboard/Warehouse/Details/${warehouse.id}" class="btn-action btn-info-dt" title="View">
<i class="fas fa-eye"></i>

                    </a>
                </div>
            `;

            $tableBody.append(`
                <tr>
                    <td><strong>${warehouse.name}</strong></td>
                    <td>${warehouse.address || '-'}</td>
                    <td>${warehouse.city || '-'}</td>
                    <td>${actionColumn}</td>
                </tr>
            `);
        });
    }

    updateCounters(data) {
        const startItem = ((data.pageNumber - 1) * data.pageSize) + 1;
        const endItem = Math.min(data.pageNumber * data.pageSize, data.totalRecords);

        $('#startItem').text(startItem);
        $('#endItem').text(endItem);
        $('#totalRecords').text(data.totalRecords);
        $('#pageSizeSelect').val(data.pageSize);
    }

    renderPagination(data) {
        const $paginationList = $('#paginationList');
        $paginationList.empty();

        if (data.totalPages <= 1) return;

        // Previous button
        const prevDisabled = data.pageNumber <= 1 ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item prev ${prevDisabled}">
                <a class="page-link" href="javascript:void(0);" 
                   data-page="${data.pageNumber - 1}"
                   ${prevDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

        // Page numbers logic
        const maxVisiblePages = 5;
        let startPage = Math.max(1, data.pageNumber - Math.floor(maxVisiblePages / 2));
        let endPage = Math.min(data.totalPages, startPage + maxVisiblePages - 1);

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
            const active = i === data.pageNumber ? 'active' : '';
            $paginationList.append(`
                <li class="page-item ${active}">
                    <a class="page-link" href="javascript:void(0);" data-page="${i}">${i}</a>
                </li>
            `);
        }

        // Last page and ellipsis
        if (endPage < data.totalPages) {
            if (endPage < data.totalPages - 1) {
                $paginationList.append(`
                    <li class="page-item disabled">
                        <a class="page-link" href="javascript:void(0);">...</a>
                    </li>
                `);
            }
            $paginationList.append(`
                <li class="page-item">
                    <a class="page-link" href="javascript:void(0);" data-page="${data.totalPages}">${data.totalPages}</a>
                </li>
            `);
        }

        // Next button
        const nextDisabled = data.pageNumber >= data.totalPages ? 'disabled' : '';
        $paginationList.append(`
            <li class="page-item next ${nextDisabled}">
                <a class="page-link" href="javascript:void(0);" 
                   data-page="${data.pageNumber + 1}"
                   ${nextDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);
    }
}

// Initialize when DOM is ready
$(document).ready(() => {
    const pagination = new WarehousesPagination();

    // Delegate pagination clicks
    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber)) {
            pagination.currentState.pageNumber = pageNumber;
            pagination.loadData(pagination.currentState);
        }
    });
});