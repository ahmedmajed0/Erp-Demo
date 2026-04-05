$(document).ready(async () => {
	let suppliersMap = {};
	let warehousesMap = {};

	const initializeDatePickers = () => {
		if (typeof flatpickr === 'undefined') return;
		flatpickr('#dateFromFilter', { dateFormat: 'Y-m-d', allowInput: true });
		flatpickr('#dateToFilter', { dateFormat: 'Y-m-d', allowInput: true });
	};

	const loadSuppliers = async () => {
		try {
			const response = await $.get('/api/Suppliers');
			if (!response?.success || !response?.data) return;

			suppliersMap = {};
			const $supplier = $('#supplierFilter');

			// ✅ destroy الأول عشان تمسح الـ duplicate
			//if ($supplier.data('selectpicker')) {
			//	$supplier.selectpicker('destroy');
			//}

			(response.data || []).forEach(s => {
				const id = s.Id || s.id;
				const name = s.Name || s.name || '—';
				if (id) suppliersMap[id] = name;
				$supplier.append($('<option>', { value: id, text: name }));
			});

			$supplier.select2({
				width: '100%',
				allowClear: true,
				placeholder: $supplier.find('option:first').text()
			});
		} catch {
			// optional
		}
	};

	const loadWarehouses = async () => {
		try {
			const response = await $.get('/api/Warehouses');
			if (!response?.success || !response?.data) return;

			warehousesMap = {};
			const $warehouse = $('#warehouseFilter');

			if ($warehouse.data('selectpicker')) {
				$warehouse.selectpicker('destroy');
			}

			(response.data || []).forEach(w => {
				const id = w.Id || w.id;
				const name = w.Name || w.name || '—';
				if (id) warehousesMap[id] = name;
				$warehouse.append($('<option>', { value: id, text: name }));
			});

			$warehouse.selectpicker({ style: 'btn-default', width: '100%' });
		} catch {
			// optional
		}
	};

	initializeDatePickers();
	await loadSuppliers();
	await loadWarehouses();

	window.purchaseOrdersPagination = new GenericPagination({
		tableId: 'purchaseOrdersTable',
		tbodyId: 'dataTableBody',
		apiBase: '/api/PurchaseOrders',
		searchInputId: '#__purchaseOrdersSearchInput__',
		extraQueryParams: () => ({
			supplierId: $('#supplierFilter').val() || null,
			warehouseId: $('#warehouseFilter').val() || null,
			status: ($('#statusFilter').val() || '').trim() !== '' ? parseInt($('#statusFilter').val()) : null,
			referenceCode: ($('#referenceCodeFilter').val() || '').trim() || null,
			startDate: ($('#dateFromFilter').val() || '').trim() || null,
			endDate: ($('#dateToFilter').val() || '').trim() || null,
		}),
		reportTitle: resources.purchaseOrdersReport,
		exportFilename: 'PurchaseOrders',
		printLabel: 'طباعة',
		noDataMessage: resources.noPurchaseOrdersFound, 
		noDataSubtext: resources.adjustSearchOrFilter,
		noDataIcon: 'fas fa-clipboard-list',
		isSearchingFn: () => {
			return ($('#supplierFilter').val() || '').trim() !== '' ||
				($('#warehouseFilter').val() || '').trim() !== '' ||
				($('#statusFilter').val() || '').trim() !== '' ||
				($('#referenceCodeFilter').val() || '').trim() !== '' ||
				($('#dateFromFilter').val() || '').trim() !== '' ||
				($('#dateToFilter').val() || '').trim() !== '';
		},
		renderRow(po, index, rowNumber) {
			const id = po?.id || po?.Id || '';
			const referenceCode = po?.referenceCode || po?.ReferenceCode || '—';
			const issueDate = po?.issueDate || po?.IssueDate;
			const dueDate = po?.dueDate || po?.DueDate;
			const formattedIssue = issueDate ? new Date(issueDate).toLocaleDateString() : '—';
			const formattedDue = dueDate ? new Date(dueDate).toLocaleDateString() : '—';
			const supplierId = po?.supplierId || po?.SupplierId;
			const supplierName = supplierId ? (suppliersMap?.[supplierId] || '—') : '—';
			const netTotal = po?.netTotal ?? po?.NetTotal;
			const netTotalText = (netTotal === null || typeof netTotal === 'undefined')
				? '—'
				: Number(netTotal).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
			const status = po?.status ?? po?.Status;
			const statusText = po?.statusText || po?.StatusText || (status != null ? String(status) : '—');

			let statusClass = 'badge bg-label-secondary rounded-pill';
			if (status === 1) statusClass = 'status-badge status-badge--draft';
			else if (status === 2) statusClass = 'status-badge status-badge--approved';
			else if (status === 3) statusClass = 'status-badge bg-label-primary ';
			else if (status === 4) statusClass = 'status-badge status-badge--cancelled';

			const showApprove = status === 1;
			const showConvertToInvoice = status === 2;
			const showEdit = status === 1;
			const showDelete = status === 1;

			return `
				<tr>
					<td class="text-center" dir="ltr"><strong>${referenceCode}</strong></td>
					<td class="text-center">${supplierName}</td>
					<td class="text-center">${formattedIssue}</td>
					<td class="text-center">${formattedDue}</td>
					<td class="text-center" dir="ltr"><strong>${netTotalText}</strong></td>
					<td class="text-center"><span class="${statusClass}">${statusText}</span></td>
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
										<button type="button" class="dropdown-item" data-action="view" data-id="${id}">
											<i class="fa-solid fa-eye"></i> ${resources?.viewBtn || 'View'}
										</button>
									</li>
									<li>
										<button type="button" class="dropdown-item" data-action="download" data-id="${id}">
											<i class="fa-solid fa-file-pdf text-danger"></i> ${resources?.downloadBtn || 'Pdf'}
										</button>
									</li>
									${showApprove ? `
									<li>
										<button type="button" class="dropdown-item" data-action="approve" data-id="${id}">
											<i class="fa-solid fa-check"></i> ${resources?.approveBtn || 'Approve'}
										</button>
									</li>` : ''}
									${showConvertToInvoice ? `
									<li>
										<button type="button" class="dropdown-item" data-action="convert" data-id="${id}">
											<i class="fa-solid fa-file-invoice"></i> ${resources?.convertBtn || 'Convert'}
										</button>
									</li>` : ''}
									${showEdit ? `
									<li>
										<button type="button" class="dropdown-item" data-action="edit" data-id="${id}">
											<i class="fa-solid fa-pen-to-square"></i> ${resources?.editBtn || 'Edit'}
										</button>
									</li>` : ''}
									${showDelete ? `
									<li>
										<button type="button" class="dropdown-item text-danger" data-action="delete" data-id="${id}">
											<i class="fa-solid fa-trash"></i> ${resources?.deleteBtn || 'Delete'}
										</button>
									</li>` : ''}
								</ul>
							</div>
						</div>
					</td>
				</tr>`;
		}
	});

	$(document).on('click', '[data-action="download"]', function () {
		const id = $(this).data('id');
		if (!id) return;

		const link = document.createElement('a');
		link.href = `/api/PurchaseOrders/download/${id}`;
		link.download = `PurchaseReturn_${id}.pdf`;
		document.body.appendChild(link);
		link.click();
		document.body.removeChild(link);
	});

	$('#clearFiltersBtn').on('click', function () {
		$('#supplierFilter').val('');
		$('#warehouseFilter').val('');
		$('#statusFilter').val('');
		$('#referenceCodeFilter').val('');
		$('#dateFromFilter').val('');
		$('#dateToFilter').val('');

		// ✅ supplier - select2
		if ($('#supplierFilter').data('select2')) {
			$('#supplierFilter').val('').trigger('change');
		} else {
			$('#supplierFilter').val('');
		}

		// ✅ warehouse - selectpicker
		if ($('#warehouseFilter').data('selectpicker')) {
			$('#warehouseFilter').selectpicker('val', '');
		} else {
			$('#warehouseFilter').val('');
		}

		// ✅ status - selectpicker
		if ($('#statusFilter').data('selectpicker')) {
			$('#statusFilter').selectpicker('val', '');
		} else {
			$('#statusFilter').val('');
		}

		if (window.purchaseOrdersPagination?.currentState) {
			window.purchaseOrdersPagination.currentState.searchTerm = '';
			window.purchaseOrdersPagination.currentState.pageNumber = 1;
		}

		window.purchaseOrdersPagination?.reload?.();
	});

	$(document).on('click', '[data-action="view"]', function () {
		const id = $(this).data('id');
		if (!id) return;
		window.location.href = `/Dashboard/PurchaseOrders/View?id=${id}`;
	});

	$(document).on('click', '[data-action="edit"]', function () {
		const id = $(this).data('id');
		if (!id) return;
		window.location.href = `/Dashboard/PurchaseOrders/Edit?id=${id}`;
	});

	$(document).on('click', '[data-action="approve"]', function () {
		const id = $(this).data('id');
		if (!id) return;

		alert.GenericConfirmation({
			title: resources?.approveConfirmationTitle || 'تأكيد الموافقة',
			text: resources?.approveConfirmationMessage || 'هل أنت متأكد من الموافقة على هذا الأمر؟',
			icon: 'warning',
			confirmButtonColor: '#28a745',
			confirmButtonText: resources?.approveBtn || 'نعم، وافق',
			cancelButtonText: resources?.cancelButton || 'إلغاء'
		}, function () {
			$.ajax({
				url: '/api/PurchaseOrders/approve',
				type: 'POST',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify(id),
				success: (response) => {
					if (response?.success) {
						alert.Success2?.(response?.message);
						window.purchaseOrdersPagination?.reload?.();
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

	$(document).on('click', '[data-action="convert"]', function () {
		const id = $(this).data('id');
		if (!id) return;

		alert.GenericConfirmation({
			title: resources?.convertConfirmationTitle || 'تأكيد التحويل',
			text: resources?.convertConfirmationMessage || 'سيتم تحويل أمر الشراء إلى فاتورة ولا يمكن التراجع عن هذه العملية.',
			icon: 'warning',
			confirmButtonColor: '#0d6efd',
			confirmButtonText: resources?.convertBtn || 'نعم، متابعة',
			cancelButtonText: resources?.cancelButton || 'إلغاء'
		}, function () {
			$.ajax({
				url: '/api/PurchaseOrders/ConvertToPurchaseInvoice',
				type: 'POST',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify(id),
				success: (response) => {
					if (response?.success) {
						alert.Success2?.(response?.message);
						window.purchaseOrdersPagination?.reload?.();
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

	$(document).on('click', '[data-action="delete"]', function () {
		const id = $(this).data('id');
		if (!id) return;

		alert.GenericConfirmation({
			title: resources?.deleteConfirmationTitle || 'تأكيد الحذف',
			text: resources?.deleteConfirmationMessage || 'لن تتمكن من الرجوع في هذا القرار!',
			icon: 'warning',
			confirmButtonColor: '#d33',
			confirmButtonText: resources?.confirmDeleteButton || 'نعم، احذف',
			cancelButtonText: resources?.cancelButton || 'إلغاء'
		}, function () {
			$.ajax({
				url: '/api/PurchaseOrders/delete',
				type: 'POST',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify(id),
				success: (response) => {
					if (response?.success) {
						alert.Success2?.(response?.message);
						window.purchaseOrdersPagination?.reload?.();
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
});
