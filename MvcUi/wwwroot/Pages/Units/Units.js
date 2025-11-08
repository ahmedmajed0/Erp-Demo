class UnitsPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            searchTerm: ''
        };

        this.dataTable = null;
        this.init();
    }

    openEditModal(unitId) {
        const self = this;

        // Show loading state
        const saveBtn = $('button[type="submit"]', '#addNewUnitForm');
        const originalBtnText = saveBtn.html();
        saveBtn.prop('disabled', true);
        saveBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Loading...');

        // Fetch unit data
        $.get(`/api/Units/${unitId}`)
            .done(function (response) {
                if (response.success) {
                    const unit = response.data;
                    $('.modal-content .text-center h4').text(resources.editTitle);
                    $('#unitId').val(unit.id);
                    $('#unitNameAr').val(unit.titleAr);
                    $('#unitNameEn').val(unit.titleEn);
                    $('#addNewUnitModal').modal('show');
                } else {
                    alert.Error2(response.message || 'Failed to load unit data');
                }
            })
            .fail(function (xhr) {
                let errorMessage = 'Failed to load unit data';
                if (xhr.responseText) {
                    try {
                        const response = JSON.parse(xhr.responseText);
                        errorMessage = response.message || errorMessage;
                    } catch (e) {
                        errorMessage = xhr.responseText;
                    }
                }
                alert.Error2(errorMessage);
            })
            .always(function () {
                saveBtn.prop('disabled', false);
                saveBtn.html(originalBtnText);
            });
    }

    resetAddModal() {
        // Set modal title
        $('.modal-content .text-center h4').text(resources.addTitle);

        // Clear form
        $('#unitId').val('');
        $('#unitNameAr').val('');
        $('#unitNameEn').val('');
        $('#addNewUnitForm')[0].classList.remove('was-validated');

        // Reset validation state
        $('#unitNameAr').removeClass('is-invalid');
        $('#unitNameEn').removeClass('is-invalid');

        // Reset submit button
        const submitBtn = $('#addNewUnitForm').find('button[type="submit"]');
        submitBtn.prop('disabled', false);
        submitBtn.removeClass('disabled');
        submitBtn.html(resources.SaveBtn);
    }

    handleAddUnitForm() {
        const self = this;

        $('#addNewUnitForm').on('submit', function (e) {
            e.preventDefault();

            // Validate form
            const form = this;
            if (!form.checkValidity()) {
                form.classList.add('was-validated');
                return;
            }

            // Prepare unit data
            const unitId = $('#unitId').val();
            const unitData = {
                id: unitId || undefined,
                titleAr: $('#unitNameAr').val().trim(),
                titleEn: $('#unitNameEn').val().trim()
            };

            // Show loading state
            const submitBtn = $(this).find('button[type="submit"]');
            const originalBtnText = submitBtn.html();
            submitBtn.prop('disabled', true).addClass('disabled');
            submitBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Saving...');

            // Call API
            $.ajax({
                url: '/api/Units/save',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(unitData),
                success: function (response) {
                    if (response.success) {
                        alert.Success2(response.message);
                        $('#addNewUnitModal').modal('hide');
                        self.resetAddModal();
                        self.loadData(self.currentState);
                    } else {
                        alert.Error2(response.message || 'Failed to save unit');
                        submitBtn.prop('disabled', false).removeClass('disabled').html(originalBtnText);
                    }
                },
                error: function (xhr) {
                    let errorMessage = 'Failed to save unit';
                    if (xhr.responseText) {
                        try {
                            const response = JSON.parse(xhr.responseText);
                            errorMessage = response.message || errorMessage;
                        } catch (e) {
                            errorMessage = xhr.responseText;
                        }
                    }
                    alert.Error2(errorMessage);
                    submitBtn.prop('disabled', false).removeClass('disabled').html(originalBtnText);
                }
            });
        });

        // Reset form when add button is clicked
        $('.btn-success[data-bs-target="#addNewUnitModal"]').on('click', function () {
            self.resetAddModal();
        });

        // Reset form when modal is closed
        $('#addNewUnitModal').on('hidden.bs.modal', function () {
            const submitBtn = $('#addNewUnitForm').find('button[type="submit"]');
            submitBtn.prop('disabled', false).removeClass('disabled');
            submitBtn.html('@ActionsResources.Save');
            self.resetAddModal();
        });
    }

    handleDelete(unitId) {
        const self = this;

        alert.DeleteConfirmation(function (result) {
            if (result) {
                // Show loading state
                const deleteBtn = $(`button.delete-unit[data-unit-id="${unitId}"]`);
                const originalBtnText = deleteBtn.html();
                deleteBtn.prop('disabled', true);
                deleteBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>');

                // Call delete API
                $.ajax({
                    url: '/api/Units/delete',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(unitId),
                    success: function (response) {
                        if (response.success) {
                            alert.Success2(response.message);
                            self.loadData(self.currentState);
                        } else {
                            alert.Error2(response.message || 'Failed to delete unit');
                        }
                    },
                    error: function (xhr) {
                        let errorMessage = 'Failed to delete unit';
                        if (xhr.responseText) {
                            try {
                                const response = JSON.parse(xhr.responseText);
                                errorMessage = response.message || errorMessage;
                            } catch (e) {
                                errorMessage = xhr.responseText;
                            }
                        }
                        alert.Error2(errorMessage);
                    },
                    complete: function () {
                        deleteBtn.prop('disabled', false).html(originalBtnText);
                    }
                });
            }
        });
    }

    init() {
        this.loadData(this.currentState);
        this.handleAddUnitForm();

        // Initialize DataTable AFTER first data load
        setTimeout(() => {
            this.initializeDataTable();
        }, 100);

        // Search form submission
        $('#searchForm').on('submit', (e) => {
            e.preventDefault();
            this.handleSearch();
        });

        // Delete button handler
        $(document).on('click', '.delete-unit', (e) => {
            e.preventDefault();
            const unitId = $(e.currentTarget).data('unit-id');
            this.handleDelete(unitId);
        });

        // Page size change
        $('#pageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = $(e.target).val();
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });

        // Edit button handler
        $(document).on('click', '.edit-unit', (e) => {
            e.preventDefault();
            const unitId = $(e.currentTarget).data('unit-id');
            this.openEditModal(unitId);
        });
    }

    initializeDataTable() {
        this.dataTable = $('#unitsTable').DataTable({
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
                    title: 'Units Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `Units_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Units Report',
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
            url: '/api/Units/search',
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
                    toastr.error('Failed to load units. Please try again.');
                } else {
                    alert('Failed to load units. Please try again.');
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
                    <td colspan="2" class="text-center py-3">
                        <div class="d-flex flex-column align-items-center">
                            <i class="bx bx-search-alt fs-1 text-muted mb-2"></i>
                            <h5 class="text-muted">No units found</h5>
                            <p class="text-muted mb-0">Try adjusting your search or filter</p>
                        </div>
                    </td>
                </tr>
            `);
            return;
        }

        items.forEach((unit) => {
            let actionColumn = `
                <div class="d-flex gap-2 justify-content-center">
                    <button class="btn btn-sm btn-primary edit-unit" data-unit-id="${unit.id}">
                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24"><path fill="currentColor" d="m16.757 2.997l-7.466 7.466l.008 4.247l4.238-.008L21 7.24v12.758a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1v-16a1 1 0 0 1 1-1zm3.728-.9L21.9 3.511l-9.193 9.193l-1.412.002l-.002-1.416z"/></svg>
                    </button>
                    <button class="btn btn-sm btn-danger delete-unit" data-unit-id="${unit.id}">
                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24"><path fill="currentColor" d="M4 8h16v13a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1zm3-3V3a1 1 0 0 1 1-1h8a1 1 0 0 1 1 1v2h5v2H2V5zm2-1v1h6V4zm0 8v6h2v-6zm4 0v6h2v-6z"/></svg>
                    </button>
                </div>
            `;

            $tableBody.append(`
                <tr>
                    <td><strong>${unit.title}</strong></td>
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
    const pagination = new UnitsPagination();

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