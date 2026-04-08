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

	const parseStatusFilter = (rawValue) => {
		const raw = (rawValue || '').trim();
		if (raw === '') return { status: null, paymentStatus: null };

		const prefixes = (window.STATUS_FILTER_PREFIX || {});
		const purchasePrefix = (prefixes.purchase || 'p');
		const paymentPrefix = (prefixes.payment || 'pay');
		const purchaseToken = `${purchasePrefix}:`;
		const paymentToken = `${paymentPrefix}:`;

		if (raw.startsWith(purchaseToken)) {
			const parsed = parseInt(raw.substring(purchaseToken.length), 10);
			return { status: Number.isNaN(parsed) ? null : parsed, paymentStatus: null };
		}
		if (raw.startsWith(paymentToken)) {
			const parsed = parseInt(raw.substring(paymentToken.length), 10);
			return { status: null, paymentStatus: Number.isNaN(parsed) ? null : parsed };
		}

		const parsed = parseInt(raw, 10);
		return { status: Number.isNaN(parsed) ? null : parsed, paymentStatus: null };
	};

	initializeDatePickers();
	await loadSuppliers();
	await loadWarehouses();

	window.purchaseInvoicesPagination = new GenericPagination({
		tableId: 'purchaseInvoicesTable',
		tbodyId: 'dataTableBody',
		apiBase: '/api/PurchaseInvoices',
		searchInputId: '#__purchaseInvoicesSearchInput__',
		extraQueryParams: () => {
			const statusRaw = $('#statusFilter').val();
			const parsed = parseStatusFilter(statusRaw);
			return {
				supplierId: $('#supplierFilter').val() || null,
				warehouseId: $('#warehouseFilter').val() || null,
				status: parsed.status,
				paymentStatus: parsed.paymentStatus,
				referenceCode: ($('#referenceCodeFilter').val() || '').trim() || null,
				startDate: ($('#dateFromFilter').val() || '').trim() || null,
				endDate: ($('#dateToFilter').val() || '').trim() || null,
			};
		},
		reportTitle: resources.purchaseInvoicesReport,
		exportFilename: 'PurchaseInvoices',
		printLabel: 'طباعة',
		noDataMessage: resources.noPurchaseInvoicesFound,
		noDataIcon: 'fas fa-file-invoice-dollar',
		isSearchingFn: () => {
			return ($('#supplierFilter').val() || '').trim() !== '' ||
				($('#warehouseFilter').val() || '').trim() !== '' ||
				($('#statusFilter').val() || '').trim() !== '' ||
				($('#referenceCodeFilter').val() || '').trim() !== '' ||
				($('#dateFromFilter').val() || '').trim() !== '' ||
				($('#dateToFilter').val() || '').trim() !== '';
		},
		renderRow(pi, index, rowNumber) {
			const id = pi?.id || pi?.Id || '';
			const referenceCode = pi?.referenceCode || pi?.ReferenceCode || '—';
			const formattedIssue = pi?.issueDateFormatted || pi?.IssueDateFormatted || '—';
			const formattedDue = pi?.dueDateFormatted || pi?.DueDateFormatted || '—';

			const supplierId = pi?.supplierId || pi?.SupplierId;
			const supplierName = supplierId ? (suppliersMap?.[supplierId] || pi?.supplierName || pi?.SupplierName || '—') : (pi?.supplierName || pi?.SupplierName || '—');

			const netTotal = pi?.netTotal ?? pi?.NetTotal;
			const remainingAmountToPay = pi?.remainingAmountToPay ?? pi?.RemainingAmountToPay;
			const netTotalText = (netTotal === null || typeof netTotal === 'undefined')
				? '—'
				: Number(netTotal).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
			const remainingText = (remainingAmountToPay === null || typeof remainingAmountToPay === 'undefined')
				? '—'
				: Number(remainingAmountToPay).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });

			const status = pi?.status ?? pi?.Status;
			const statusText = pi?.statusText || pi?.StatusText || (status != null ? String(status) : '—');
			const paymentStatus = pi?.paymentStatus ?? pi?.PaymentStatus;
			const paymentStatusText = pi?.paymentStatusText || pi?.PaymentStatusText || (paymentStatus != null ? String(paymentStatus) : '—');

			// Payment Status Badge Classes
			let paymentStatusClass = 'status-badge status-badge--unpaid fw-bolder';
			if (paymentStatus === 0) paymentStatusClass = 'status-badge status-badge--unpaid fw-bolder'; // Unpaid - red
			else if (paymentStatus === 1) paymentStatusClass = 'status-badge status-badge--partially-paid fw-bolder '; // Partially Paid - yellow
			else if (paymentStatus === 2) paymentStatusClass = 'status-badge status-badge--fully-paid fw-bolder'; // fully Paid - green
			else if (paymentStatus === 3) paymentStatusClass = 'badge bg-warning rounded-pill text-dark fw-bolder'; // Overdue - yellow

			// Document Status Badge Classes
			let statusClass = 'status-badge status-badge--draft';
			if (status === 1) statusClass = 'status-badge status-badge--draft fw-bolder'; // Draft - yellow
			else if (status === 2) statusClass = 'status-badge status-badge--approved fw-bolder'; // Approved - green
			else if (status === 3) statusClass = 'status-badge status-badge--cancelled fw-bolder'; // Cancelled - blue
			else if (status === 4) statusClass = 'status-badge status-badge--cancelled fw-bolder'; // Rejected - red

			const showApprove = status === 1;
			const showEdit = status === 1;
			const showDelete = status === 1;

			return `
				<tr>
					<td class="text-center" dir="ltr"><strong>${referenceCode}</strong></td>
					<td class="text-center">${supplierName}</td>
					<td class="text-center">${formattedIssue}</td>
					<td class="text-center">${formattedDue}</td>
					<td class="text-center" dir="ltr"><strong>${netTotalText}</strong></td>
					<td class="text-center" dir="ltr"><strong>${remainingText}</strong></td>
					<td class="text-center">
						<span class="${statusClass}" data-bs-toggle="tooltip" title="${statusText}">${statusText}</span>
					</td>
					<td class="text-center">
						<span class="${paymentStatusClass}" data-bs-toggle="tooltip" title="${paymentStatusText}">${paymentStatusText}</span>
					</td>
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
										<button type="button" class="dropdown-item approve-active" data-action="approve" data-id="${id}">
											<i class="fa-solid fa-check"></i> ${resources?.approveBtn || 'Approve'}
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
		link.href = `/api/PurchaseInvoices/download/${id}`;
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

		if ($('#supplierFilter').data('select2')) {
			$('#supplierFilter').val('').trigger('change');
		} else {
			$('#supplierFilter').val('');
		}

		if ($('#warehouseFilter').data('selectpicker')) {
			$('#warehouseFilter').selectpicker('val', '');
		} else {
			$('#warehouseFilter').val('');
		}

		if ($('#statusFilter').data('selectpicker')) {
			$('#statusFilter').selectpicker('val', '');
		} else {
			$('#statusFilter').val('');
		}

		if (window.purchaseInvoicesPagination?.currentState) {
			window.purchaseInvoicesPagination.currentState.searchTerm = '';
			window.purchaseInvoicesPagination.currentState.pageNumber = 1;
		}

		window.purchaseInvoicesPagination?.reload?.();
	});

	$(document).on('click', '[data-action="view"]', function () {
		const id = $(this).data('id');
		if (!id) return;
		window.location.href = `/Dashboard/PurchaseInvoices/View?id=${id}`;
	});

	$(document).on('click', '[data-action="edit"]', function () {
		const id = $(this).data('id');
		if (!id) return;
		window.location.href = `/Dashboard/PurchaseInvoices/Edit?id=${id}`;
	});

	$(document).on('click', '[data-action="approve"]', function () {
		const id = $(this).data('id');
		if (!id) return;

		alert.GenericConfirmation({
			title: resources?.approveConfirmationTitle || 'تأكيد الموافقة',
			text: resources?.approveConfirmationMessage || 'هل أنت متأكد من الموافقة على هذه الفاتورة؟',
			icon: 'warning',
			confirmButtonColor: '#28a745',
			confirmButtonText: resources?.approveBtn || 'نعم، وافق',
			cancelButtonText: resources?.cancelButton || 'إلغاء'
		}, function () {
			$.ajax({
				url: '/api/PurchaseInvoices/approve',
				type: 'POST',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify(id),
				success: (response) => {
					if (response?.success) {
						alert.Success2?.(response?.message);
						window.purchaseInvoicesPagination?.reload?.();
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
				url: '/api/PurchaseInvoices/delete',
				type: 'POST',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify(id),
				success: (response) => {
					if (response?.success) {
						alert.Success2?.(response?.message);
						window.purchaseInvoicesPagination?.reload?.();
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
