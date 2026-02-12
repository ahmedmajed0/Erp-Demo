class OrganizationUsersPagination {
    constructor() {
        this.currentState = {
            pageNumber: 1,
            pageSize: 10,
            searchTerm: null,
            firstName: null,
            lastName: null,
            email: null,
            phone: null
        };

        this.dataTable = null;
        this.init();
    }

    async init() {
        this.loadData(this.currentState);
        this.setupEventListeners();
        this.initializeTooltips();

        setTimeout(() => {
            this.initializeDataTable();
        }, 100);
    }

    initializeTooltips() {
        $('[data-bs-toggle="tooltip"]').tooltip();
    }

    initializeDataTable() {
        this.dataTable = $('#organizationUsersTable').DataTable({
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
            order: [[0, 'asc']],
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel',
                    text: '<i class="fas fa-file-excel me-2"></i>Excel',
                    className: 'dropdown-item',
                    title: 'Organization Users Report',
                    filename: function () {
                        const date = new Date().toISOString().split('T')[0];
                        return `OrganizationUsers_${date}`;
                    },
                    exportOptions: {
                        columns: ':not(:last-child)'
                    }
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item',
                    title: 'Organization Users Report',
                    exportOptions: {
                        columns: ':not(:last-child)'
                    },
                    customize: function (win) {
                        $(win.document.body).css('font-size', '12pt');
                        $(win.document.body).find('table').addClass('compact').css('font-size', 'inherit');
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

        $('#searchTermFilter, #firstNameFilter, #lastNameFilter, #emailFilter, #phoneFilter').on('keypress', (e) => {
            if (e.which === 13) {
                this.handleSearch();
            }
        });
    }

    handleSearch() {
        const searchTerm = $('#searchTermFilter').val();
        const firstName = $('#firstNameFilter').val();
        const lastName = $('#lastNameFilter').val();
        const email = $('#emailFilter').val();
        const phone = $('#phoneFilter').val();

        this.currentState = {
            ...this.currentState,
            searchTerm: searchTerm || null,
            firstName: firstName || null,
            lastName: lastName || null,
            email: email || null,
            phone: phone || null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    clearFilters() {
        $('#searchTermFilter').val('');
        $('#firstNameFilter').val('');
        $('#lastNameFilter').val('');
        $('#emailFilter').val('');
        $('#phoneFilter').val('');

        this.currentState = {
            ...this.currentState,
            searchTerm: null,
            firstName: null,
            lastName: null,
            email: null,
            phone: null,
            pageNumber: 1
        };

        this.loadData(this.currentState);
    }

    loadData(state) {
        const criteria = {
            pageNumber: state.pageNumber,
            pageSize: state.pageSize,
            searchTerm: state.searchTerm,
            firstName: state.firstName,
            lastName: state.lastName,
            email: state.email,
            phone: state.phone
        };

        Object.keys(criteria).forEach(key => {
            if (criteria[key] === null || criteria[key] === '') {
                delete criteria[key];
            }
        });

        $('#loadingOverlay').show();

        $.ajax({
            url: '/api/OrganizationUsers/search',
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
            error: (xhr, status, error) => {
                console.error('Error loading organization users:', error);

                this.renderTable([]);
                this.renderPagination({ TotalPages: 0, PageNumber: 1 });
                this.updateCounters({
                    TotalRecords: 0,
                    PageNumber: 1,
                    PageSize: state.pageSize
                });
                this.updateResultsSummary({ TotalRecords: 0 });

                let errorMessage = 'Failed to load organization users';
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

    renderTable(items) {
        const $tableBody = $('#dataTableBody');
        $tableBody.empty();

        if (!items || items.length === 0) {
            $tableBody.append(`
            <tr>
                <td colspan="8" class="text-center py-4">
                    <div class="d-flex flex-column align-items-center text-muted">
                        <i class="bx bx-search-alt fs-1 mb-2"></i>
                        <h5>No users found</h5>
                        <p class="mb-0">Try adjusting your search</p>
                    </div>
                </td>
            </tr>
        `);
            return;
        }

        items.forEach((u) => {
            const userId = u.UserId || u.userId;
            const firstName = u.FirstName || u.firstName || '-';
            const lastName = u.LastName || u.lastName || '-';
            const email = u.Email || u.email || '-';
            const phone = u.PhoneNumber || u.phoneNumber || '-';
            const lastLoginDate = u.LastLoginDate || u.lastLoginDate;
            const userState = u.UserState ?? u.userState;
            const roleName = u.RoleName || u.roleName || '-';

            const userStateText = this.getUserStateText(userState);
            const lastLoginDateText = this.formatDateTime(lastLoginDate);

            const editButton = `
                <a class="btn btn-sm btn-primary" href="/Dashboard/OrganizationUsers/Edit?id=${userId}"
                   data-bs-toggle="tooltip" title="Edit">
                    <i class="fas fa-edit"></i>
                </a>
            `;

            const deleteButton = `
                <button type="button" class="btn btn-sm btn-danger btn-delete-user" data-id="${userId}"
                        data-bs-toggle="tooltip" title="Delete">
                    <i class="fas fa-trash"></i>
                </button>
            `;

            const row = `
            <tr>
                <td class="text-center">${firstName}</td>
                <td class="text-center">${lastName}</td>
                <td class="text-center">${email}</td>
                <td class="text-center">${phone}</td>
                <td class="text-center">${roleName}</td>
                <td class="text-center">${lastLoginDateText}</td>
                <td class="text-center">${userStateText}</td>
                <td class="text-center">
                    <div class="d-flex gap-1 justify-content-center">
                        ${editButton}
                        ${deleteButton}
                    </div>
                </td>
            </tr>
        `;

            $tableBody.append(row);
        });

        this.initializeTooltips();
    }

    getUserStateText(state) {
        const s = parseInt(state, 10);
        if (s === 1) return 'Active';
        if (s === 2) return 'Pending';
        if (s === 3) return 'Banned';
        if (s === 4) return 'Restricted';
        if (s === 5) return 'Deleted';
        return '-';
    }

    formatDateTime(value) {
        if (!value) return '-';

        const date = new Date(value);
        if (isNaN(date.getTime())) return '-';

        const yyyy = date.getFullYear();
        const mm = String(date.getMonth() + 1).padStart(2, '0');
        const dd = String(date.getDate()).padStart(2, '0');
        const hh = String(date.getHours()).padStart(2, '0');
        const min = String(date.getMinutes()).padStart(2, '0');

        return `${yyyy}-${mm}-${dd} ${hh}:${min}`;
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
}

function handleSearch() {
    if (organizationUsersPagination) {
        organizationUsersPagination.handleSearch();
    }
}

function clearFilters() {
    if (organizationUsersPagination) {
        organizationUsersPagination.clearFilters();
    }
}

let organizationUsersPagination;

$(document).ready(() => {
    organizationUsersPagination = new OrganizationUsersPagination();

    $(document).on('click', '.page-link[data-page]', function (e) {
        e.preventDefault();
        const pageNumber = parseInt($(this).data('page'));
        if (!isNaN(pageNumber)) {
            organizationUsersPagination.currentState.pageNumber = pageNumber;
            organizationUsersPagination.loadData(organizationUsersPagination.currentState);
        }
    });

    $(document).on('click', '.btn-delete-user', function () {
        const id = $(this).data('id');
        if (!id) return;

        const self = organizationUsersPagination;
        alert.DeleteConfirmation(function (result) {
            if (!result) return;

            const deleteBtn = $(`button.btn-delete-user[data-id="${id}"]`);
            const originalBtnHtml = deleteBtn.html();
            deleteBtn.prop('disabled', true);
            deleteBtn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>');

            $.ajax({
                url: '/api/OrganizationUsers/delete',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(id),
                success: function (response) {
                    if (response && response.success) {
                        alert.Success2(response.message);
                        self.loadData(self.currentState);
                    } else {
                        alert.Error2((response && response.message) || 'Delete failed');
                    }
                },
                error: function (xhr) {
                    let errorMessage = 'Delete failed';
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
                    deleteBtn.prop('disabled', false).html(originalBtnHtml);
                }
            });
        });
    });
});
