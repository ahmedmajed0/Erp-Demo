$(document).ready(async () => {
	let suppliersMap = {};
	let accountsMap = {};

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

	const loadAccounts = async () => {
		try {
			const response = await $.get('/api/ChartOfAccounts');
			if (!response?.success || !response?.data) return;

			accountsMap = {};
			const $account = $('#accountFilter');
			(response.data || []).forEach(a => {
				const id = a.Id || a.id;
				const name = a.Name || a.name || a.AccountName || a.accountName || a.NameEn || a.nameEn || '—';
				if (id) accountsMap[id] = name;
				$account.append($('<option>', { value: id, text: name }));
			});

			$account.select2({
				width: '100%',
				allowClear: true,
				placeholder: $account.find('option:first').text()
			});
		} catch {
			// optional
		}
	};

	initializeDatePickers();
	await loadSuppliers();
	await loadAccounts();

	window.supplierPaymentsPagination = new GenericPagination({
		tableId: 'supplierPaymentVouchersTable',
		tbodyId: 'dataTableBody',
		apiBase: '/api/SupplierPayments',
		searchInputId: '#__supplierPaymentsSearchInput__',
		extraQueryParams: () => {
			const minAmountRaw = ($('#minAmountFilter').val() || '').toString().trim();
			const maxAmountRaw = ($('#maxAmountFilter').val() || '').toString().trim();
			const minAmount = minAmountRaw === '' ? null : parseFloat(minAmountRaw);
			const maxAmount = maxAmountRaw === '' ? null : parseFloat(maxAmountRaw);
			return {
				supplierId: $('#supplierFilter').val() || null,
				accountId: $('#accountFilter').val() || null,
				referenceCode: ($('#referenceCodeFilter').val() || '').trim() || null,
				minAmount: Number.isNaN(minAmount) ? null : minAmount,
				maxAmount: Number.isNaN(maxAmount) ? null : maxAmount,
				startDate: ($('#dateFromFilter').val() || '').trim() || null,
				endDate: ($('#dateToFilter').val() || '').trim() || null,
			};
		},
		reportTitle: resources?.supplierPaymentsReport || 'Supplier Payments',
		exportFilename: 'SupplierPayments',
		printLabel: 'طباعة',
		noDataMessage: resources?.noSupplierPaymentsFound || 'No data found',
		noDataIcon: 'fas fa-money-check-alt',
		isSearchingFn: () => {
			return ($('#supplierFilter').val() || '').trim() !== '' ||
				($('#accountFilter').val() || '').trim() !== '' ||
				($('#referenceCodeFilter').val() || '').trim() !== '' ||
				($('#minAmountFilter').val() || '').trim() !== '' ||
				($('#maxAmountFilter').val() || '').trim() !== '' ||
				($('#dateFromFilter').val() || '').trim() !== '' ||
				($('#dateToFilter').val() || '').trim() !== '';
		},
		renderRow(sp, index, rowNumber) {
			const id = sp?.id || sp?.Id || '';
			const referenceCode = sp?.referenceCode || sp?.ReferenceCode || '—';
			const paymentDateText =  sp?.paymentDateFormatted || sp?.PaymentDateFormatted || '—';

			const supplierId = sp?.supplierId || sp?.SupplierId;
			const supplierName = supplierId
				? (suppliersMap?.[supplierId] || sp?.supplierName || sp?.SupplierName || '—')
				: (sp?.supplierName || sp?.SupplierName || '—');

			const accountId = sp?.accountId || sp?.AccountId;
			const accountName = accountId
				? (accountsMap?.[accountId] || sp?.accountName || sp?.AccountName || sp?.accountNameEn || sp?.AccountNameEn || '—')
				: (sp?.accountName || sp?.AccountName || sp?.accountNameEn || sp?.AccountNameEn || '—');

			const typeText = sp?.typeText || sp?.TypeText || '—';

			const typeRaw = sp?.type || sp?.Type;
			let typeClass = 'status-badge fw-bolder';
			if (typeRaw === 1) typeClass += ' status-badge--cancelled';  // أحمر - دفعة للمورد
			else if (typeRaw === 2) typeClass += ' status-badge--approved'; // أخضر - استرداد


			const totalAmount = sp?.totalAmount ?? sp?.TotalAmount;
			const totalAmountText = (totalAmount === null || typeof totalAmount === 'undefined')
				? '—'
				: Number(totalAmount).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
			const desc = sp?.description || sp?.Description || '—';




			return `
				<tr>
					<td class="text-center" dir="ltr"><strong>${referenceCode}</strong></td>
					<td class="text-center">${paymentDateText}</td>
					<td class="text-center">${supplierName}</td>
					<td class="text-center">${accountName}</td>
					<td class="text-center">    <span class="${typeClass}">${typeText}</span></td>
					<td class="text-center" dir="ltr"><strong>${totalAmountText}</strong></td>
					<td class="text-center">${desc}</td>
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
											<i class="fa-solid fa-file-pdf text-danger"></i> ${resources?.downloadBtn ||  'Pdf'}
										</button>
									</li>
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
		link.href = `/api/SupplierPayments/download/${id}`;
		link.download = `SupplierPayment_${id}.pdf`;
		document.body.appendChild(link);
		link.click();
		document.body.removeChild(link);
	});

	$('#clearFiltersBtn').on('click', function () {
		if ($('#supplierFilter').data('select2')) $('#supplierFilter').val('').trigger('change');
		else $('#supplierFilter').val('');

		if ($('#accountFilter').data('select2')) $('#accountFilter').val('').trigger('change');
		else $('#accountFilter').val('');

		$('#referenceCodeFilter').val('');
		$('#minAmountFilter').val('');
		$('#maxAmountFilter').val('');
		$('#dateFromFilter').val('');
		$('#dateToFilter').val('');

		if (window.supplierPaymentsPagination?.currentState) {
			window.supplierPaymentsPagination.currentState.searchTerm = '';
			window.supplierPaymentsPagination.currentState.pageNumber = 1;
		}

		window.supplierPaymentsPagination?.reload?.();
	});

	$(document).on('click', '[data-action="view"]', function () {
		const id = $(this).data('id');
		if (!id) return;
		window.location.href = `/Dashboard/SupplierPayments/View?id=${id}`;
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
				url: '/api/SupplierPayments/delete',
				type: 'POST',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify(id),
				success: (response) => {
					if (response?.success) {
						alert.Success2?.(response?.message);
						window.supplierPaymentsPagination?.reload?.();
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
