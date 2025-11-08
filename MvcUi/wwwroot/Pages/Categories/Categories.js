
class CategoriesPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            searchTerm: ''
        };

        this.dataTable = null; // Add this property
        this.init();
    }

    openEditModal(categoryId) {
        const self = this;

        // Show loading state
        const saveBtn = $('button[type="submit"]', '#addNewCCForm');
        const originalBtnText = saveBtn.html();
        saveBtn.prop('disabled', true);
        saveBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Loading...');

        // Fetch category data
        $.get(`/api/Categories/${categoryId}`)
            .done(function (response) {
                if (response.success) {
                    const category = response.data;
                    $('.modal-content .text-center h4').text(resources.editTitle);
                    $('#categoryId').val(category.id);
                    $('#categoryNameAr').val(category.titleAr);
                    $('#categoryNameEn').val(category.titleEn);
                    $('#addNewCCModal').modal('show');
                } else {
                    alert.Error2(response.message || 'Failed to load category data');
                }
            })
            .fail(function (xhr) {
                let errorMessage = 'Failed to load category data';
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
                    console.error(errorMessage);
                    alert(errorMessage);
                }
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
        $('#categoryId').val('');
        $('#categoryNameAr').val('');
        $('#categoryNameEn').val('');
        $('#addNewCCForm')[0].classList.remove('was-validated');

        // Reset validation state
        $('#categoryNameAr').removeClass('is-invalid');
        $('#categoryNameEn').removeClass('is-invalid');


        // Explicitly reset the submit button
        const submitBtn = $('#addNewCCForm').find('button[type="submit"]');
        submitBtn.prop('disabled', false);
        submitBtn.removeClass('disabled');
        submitBtn.html(resources.SaveBtn);

    }

    handleAddCategoryForm() {
        const self = this;

        $('#addNewCCForm').on('submit', function (e) {
            e.preventDefault();

            // Validate form
            const form = this;
            if (!form.checkValidity()) {
                form.classList.add('was-validated');
                return;
            }

            // Prepare category data
            const categoryId = $('#categoryId').val();
            const categoryData = {
                id: categoryId || undefined, // Send undefined for new categories
                titleAr: $('#categoryNameAr').val().trim(),
                titleEn: $('#categoryNameEn').val().trim()
            };

            // Show loading state
            const submitBtn = $(this).find('button[type="submit"]');
            const originalBtnText = submitBtn.html();
            submitBtn.prop('disabled', true);
            submitBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Saving...');

            // Call API
            $.ajax({
                url: '/api/Categories/save',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(categoryData),
                success: function (response) {
                    if (response.success) {
                        alert.Success2(response.message);
                        $('#addNewCCModal').modal('hide');
                        self.resetAddModal();
                        self.loadData(self.currentState);
                    } else {
                        alert.Error2(response.message || 'Failed to save category');
                    }
                },
                error: function (xhr) {
                    let errorMessage = 'Failed to save category';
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
                        console.error(errorMessage);
                        alert(errorMessage);
                    }
                },
                complete: function () {
                    submitBtn.prop('disabled', false);
                    submitBtn.html(originalBtnText);
                }
            });
        });

        // Reset form when add button is clicked
        $('.btn-success[data-bs-target="#addNewCCModal"]').on('click', function () {
            self.resetAddModal();
        });

        // Reset form when modal is closed
        $('#addNewCCModal').on('hidden.bs.modal', function () {
            self.resetAddModal();
        });
    }

    handleDelete(categoryId) {
        const self = this;

        alert.DeleteConfirmation(function (result) {
            if (result) {
                // Show loading state
                const deleteBtn = $(`button.delete-category[data-category-id="${categoryId}"]`);
                const originalBtnText = deleteBtn.html();
                deleteBtn.prop('disabled', true);
                deleteBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>');

                // Call delete API
                $.ajax({
                    url: '/api/Categories/delete',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(categoryId),
                    success: function (response) {
                        if (response.success) {
                            alert.Success2(response.message);
                            // Refresh the data
                            self.loadData(self.currentState);
                        } else {
                            alert.Error2(response.message || 'Failed to delete category');
                        }
                    },
                    error: function (xhr) {
                        let errorMessage = 'Failed to delete category';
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
        this.handleAddCategoryForm();

        // Initialize DataTable AFTER first data load
        setTimeout(() => {
            this.initializeDataTable();
        }, 100);

        // Search form submission
        $('#searchForm').on('submit', (e) => {
            e.preventDefault();
            this.handleSearch();
        });

        // Update the delete button handler to use our new method
        $(document).on('click', '.delete-category', (e) => {
            e.preventDefault();
            const categoryId = $(e.currentTarget).data('category-id');
            this.handleDelete(categoryId);
        });

        // Page size change
        $('#pageSizeSelect').on('change', (e) => {
            this.currentState.pageSize = $(e.target).val();
            this.currentState.pageNumber = 1;
            this.loadData(this.currentState);
        });

        // Add event delegation for edit and delete buttons
        $(document).on('click', '.edit-category', (e) => {
            e.preventDefault();
            const categoryId = $(e.currentTarget).data('category-id');
            this.openEditModal(categoryId);
        });

    }

    initializeDataTable() {
        // Initialize DataTable with export buttons
        this.dataTable = $('#categoriesTable').DataTable({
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
                    targets: 0, // Name column
                    orderable: true,
                    className: 'text-start'
                },
                {
                    targets: 1, // Actions column  
                    orderable: false,
                    className: 'text-center no-sort'
                }
            ],

            // Set default sorting
            order: [[0, 'asc']], // Sort by name column ascending by default

            // Configure buttons
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel',
                    text: '<i class="fas fa-file-excel me-2"></i>Excel',
                    className: 'dropdown-item',
                    title: 'Categories Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `Categories_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)' // Exclude actions column
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Categories Report',
                    exportOptions: {
                        columns: ':not(:last-child)' // Exclude actions column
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

            // Move buttons to your custom location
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
            url: '/api/Categories/search',
            type: 'GET',
            data: criteria,
            success: (response) => {
                if (response.success) {
                    this.renderTable(response.data.items);
                    this.renderPagination(response.data);
                    this.updateCounters(response.data);

                    // Update DataTable data if it exists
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
                    toastr.error('Failed to load categories. Please try again.');
                } else {
                    alert('Failed to load categories. Please try again.');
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
                            <h5 class="text-muted">No categories found</h5>
                            <p class="text-muted mb-0">Try adjusting your search or filter</p>
                        </div>
                    </td>
                </tr>
            `);
            return;
        }

        items.forEach((category) => {
            let actionColumn = `
                <div class="d-flex gap-2 justify-content-center">
                <button class="btn btn-sm btn-primary edit-category" data-category-id="${category.id}">
                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24"><path fill="currentColor" d="m16.757 2.997l-7.466 7.466l.008 4.247l4.238-.008L21 7.24v12.758a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1v-16a1 1 0 0 1 1-1zm3.728-.9L21.9 3.511l-9.193 9.193l-1.412.002l-.002-1.416z"/></svg>
                </button>
                    <button class="btn btn-sm btn-danger delete-category" data-category-id="${category.id}">
                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24"><path fill="currentColor" d="M4 8h16v13a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1zm3-3V3a1 1 0 0 1 1-1h8a1 1 0 0 1 1 1v2h5v2H2V5zm2-1v1h6V4zm0 8v6h2v-6zm4 0v6h2v-6z"/></svg>
                    </button>
                </div>
            `;

            $tableBody.append(`
                <tr>
                    <td><strong>${category.title}</strong></td>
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

        // Update page size selector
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
    const pagination = new CategoriesPagination();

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