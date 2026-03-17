$(document).ready(() => {
    window.suppliersPagination = new GenericPagination({
        tableId: 'suppliersTable',
        tbodyId: 'dataTableBody',
        apiBase: '/api/Suppliers',
        extraQueryParams: () => ({
            referenceCode: ($('#supplierCodeInput').val() || '').trim()
        }),
        reportTitle: 'Suppliers Report',
        exportFilename: 'Suppliers',
        printLabel: 'طباعة',
        noDataMessage: resources.suppliersEmptyTitle,
        noDataSubtext: resources.adjustSearchOrFilter,
        noDataIcon: 'fas fa-truck',
        noDataAction: {
            label: resources.addTitle,
            icon: 'fas fa-plus-circle',
            onClick() {
                window.location.href = '/Dashboard/Suppliers/Create';
            }
        },
        isSearchingFn: () => {
            return $('#searchInput').val().trim() !== '' ||
                $('#supplierCodeInput').val().trim() !== '';
        },

        renderRow(supplier, index, rowNumber) {
            const id = supplier?.id || supplier?.Id || '';
            const referenceCode = supplier?.referenceCode || supplier?.ReferenceCode || '—';
            const name = supplier?.name || supplier?.Name || '—';
            const phone = supplier?.phone || supplier?.Phone || '—';
            const balance = supplier?.balance ?? supplier?.Balance;
            const balanceText = (balance === null || typeof balance === 'undefined') ? '—' : balance;

            return `
                <tr>
                    <td class="text-center">${rowNumber}</td>
                    <td class="text-center"><strong>${referenceCode}</strong></td>
                    <td class="text-center">${name}</td>
                    <td class="text-center">${phone}</td>
                    <td class="text-center"><strong>${balanceText}</strong></td>
                    <td>
                        <div class="d-flex justify-content-center">
                            <div class="btn-group">
                                <button type="button"
                                        class="btn btn-sm btn-outline-primary dropdown-toggle"
                                        data-bs-toggle="dropdown"   data-bs-boundary="viewport">
                                    <i class="fa-solid fa-ellipsis-vertical"></i>
                                </button>
                                <ul class="dropdown-menu">
                                    <li>
                                        <button type="button" class="dropdown-item" data-action="view" data-id="${id}">
                                            <i class="fa-solid fa-eye"></i> ${resources.viewBtn}
                                        </button>
                                    </li>
                                    <li>
                                        <button type="button" class="dropdown-item" data-action="edit" data-id="${id}">
                                            <i class="fa-solid fa-pen-to-square"></i> ${resources.editBtn}
                                        </button>
                                    </li>
                                    <li>
                                        <button type="button" class="dropdown-item text-danger" data-action="delete" data-id="${id}">
                                            <i class="fa-solid fa-trash"></i> ${resources.deleteBtn}
                                        </button>
                                    </li>
                                </ul>
                            </div>
                        </div>
                    </td>
                </tr>`;
        }
    });

    $(document).on('click', '[data-action="view"]', function () {
        const id = $(this).data('id');
        if (!id) return;
        window.location.href = `/Dashboard/Suppliers/View?id=${id}`;
    });

    $(document).on('click', '[data-action="edit"]', function () {
        const id = $(this).data('id');
        if (!id) return;
        window.location.href = `/Dashboard/Suppliers/Edit?id=${id}`;
    });

    $(document).on('click', '[data-action="delete"]', function () {
        const id = $(this).data('id');
        if (!id) return;
        alert.DeleteConfirmation((confirmed) => {
            if (!confirmed) return;

            $.ajax({
                url: '/api/Suppliers/delete',
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                data: JSON.stringify(id),
                success: (response) => {
                    if (response?.success) {
                        alert.Success2?.(response?.message);
                        window.suppliersPagination?.reload?.();
                    } else {
                        alert.Error2?.(response?.message);
                    }
                },
                error: (xhr) => {
                    const msg = xhr?.responseJSON?.message || xhr?.responseJSON?.Message;
                    alert.Error2?.(msg);
                }
            });
        });
    });

    $('#supplierCodeInput').on('keydown', function (e) {
        if (e.key === 'Enter') {
            e.preventDefault();
            $('#searchForm').trigger('submit');
        }
    });

    $('#clearFiltersBtn').on('click', function () {
        $('#searchInput').val('');
        $('#supplierCodeInput').val('');

        if (window.suppliersPagination?.currentState) {
            window.suppliersPagination.currentState.searchTerm = '';
            window.suppliersPagination.currentState.pageNumber = 1;
        }

        window.suppliersPagination?.reload?.();
    });
});
