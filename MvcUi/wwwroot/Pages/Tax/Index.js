$(document).ready(() => {
    window.taxesPagination = new GenericPagination({
        tableId: 'taxesTable',
        tbodyId: 'dataTableBody',
        apiBase: '/api/Taxes',
        reportTitle: 'Taxes Report',
        exportFilename: 'Taxes',
        printLabel: 'طباعة',
        noDataMessage: resources.noRecordsFound,
        noDataSubtext: resources.adjustSearchOrFilter,
        noDataIcon: 'fas fa-percentage',
        noDataAction: {
            label: resources.addTitle,
            icon: 'fas fa-plus-circle',
            onClick() {
                window.location.href = '/Dashboard/Taxes/Create';
            }
        },

        renderRow(tax, index, rowNumber) {
            const id = tax?.id || tax?.Id || '';
            const name = tax?.name || tax?.Name || tax?.nameAr || tax?.NameAr || tax?.nameEn || tax?.NameEn || '—';
            const rate = tax?.rate ?? tax?.Rate;
            const rateText = (rate === null || typeof rate === 'undefined') ? '—' : `${rate}%`;

            return `
                <tr>
                    <td class="text-center">${rowNumber}</td>
                    <td class="text-center"><strong>${name}</strong></td>
                    <td class="text-center"><span class="badge bg-info">${rateText}</span></td>
                    <td>
                        <div class="d-flex justify-content-center">
                            <div class="btn-group">
                                <button type="button"
                                        class="btn btn-sm btn-outline-primary dropdown-toggle"
                                        data-bs-toggle="dropdown" data-bs-boundary="viewport">
                                    <i class="fa-solid fa-ellipsis-vertical"></i>
                                </button>
                                <ul class="dropdown-menu">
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

    $(document).on('click', '[data-action="edit"]', function () {
        const id = $(this).data('id');
        if (!id) return;
        window.location.href = `/Dashboard/Taxes/Edit/${id}`;
    });

    $(document).on('click', '[data-action="delete"]', function () {
        const id = $(this).data('id');
        if (!id) return;
        alert.DeleteConfirmation((confirmed) => {
            if (!confirmed) return;

            $.ajax({
                url: '/api/Taxes/delete',
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                data: JSON.stringify(id),
                success: (response) => {
                    if (response?.success) {
                        alert.Success2?.(response?.message);
                        window.taxesPagination?.reload?.();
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

    $('#clearFiltersBtn').on('click', function () {
        $('#searchInput').val('');

        if (window.taxesPagination?.currentState) {
            window.taxesPagination.currentState.searchTerm = '';
            window.taxesPagination.currentState.pageNumber = 1;
        }

        window.taxesPagination?.reload?.();
    });
});