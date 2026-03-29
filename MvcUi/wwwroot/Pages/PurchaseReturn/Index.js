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
		if (raw === '') return { status: null, returnStatus: null };

		const prefixes = (window.STATUS_FILTER_PREFIX || {});
		const approvalPrefix = (prefixes.approval || 'p');
		const returnPrefix = (prefixes.return || 'return');
		const approvalToken = `${approvalPrefix}:`;
		const returnToken = `${returnPrefix}:`;

		if (raw.startsWith(approvalToken)) {
			const parsed = parseInt(raw.substring(approvalToken.length), 10);
			return { status: Number.isNaN(parsed) ? null : parsed, returnStatus: null };
		}
		if (raw.startsWith(returnToken)) {
			const parsed = parseInt(raw.substring(returnToken.length), 10);
			return { status: null, returnStatus: Number.isNaN(parsed) ? null : parsed };
		}

		const parsed = parseInt(raw, 10);
		return { status: Number.isNaN(parsed) ? null : parsed, returnStatus: null };
	};

	const openApplyAsCreditModal = (payload) => {
		const id = payload?.id;
		$('#applyAsCreditPurchaseReturnId').val(id);
		$('#applyAsCreditReferenceCode').text(payload?.referenceCode || '-');
		$('#applyAsCreditSupplierName').text(payload?.supplierName || '-');
		$('#applyAsCreditOriginalInvoiceRemainingToPay').text(
			payload?.originalInvoiceRemainingToPay != null
				? parseFloat(payload.originalInvoiceRemainingToPay).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 })
				: '0.00'
		);
		$('#applyAsCreditAvailableBalance').text(
			payload?.availableBalance != null
				? parseFloat(payload.availableBalance).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 })
				: '0.00'
		);
		$('#applyAsCreditUsedAmount').val('');
		$('#applyAsCreditForm').find('.field-validation-error').text('').removeClass('field-validation-error').addClass('field-validation-valid');
		$('#applyAsCreditModal').modal('show');
	};

	const loadAccountsForRefund = () => {
		const $accountSelect = $('#receiveRefundAccountId');
		$accountSelect.empty().append('<option value="">اختر الحساب</option>');

		$.get('/api/ChartOfAccounts')
			.done(function (response) {
				if (response?.success && response?.data) {
					response.data.forEach(account => {
						const accountId = account.id || account.Id;
						const accountName = account.name || account.Name || 'Unknown';
						$accountSelect.append(`<option value="${accountId}">${accountName}</option>`);
					});
				}
			})
			.fail(function () {
				alert.Error2?.('Failed to load accounts');
			});
	};

	const openReceiveRefundModal = (payload) => {
		$('#receiveRefundPurchaseReturnId').val(payload?.id);
		$('#receiveRefundReferenceCode').text(payload?.referenceCode || '-');
		$('#receiveRefundSupplierName').text(payload?.supplierName || '-');
		$('#receiveRefundOriginalInvoiceRemainingToPay').text(
			payload?.originalInvoiceRemainingToPay != null
				? parseFloat(payload.originalInvoiceRemainingToPay).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 })
				: '0.00'
		);
		$('#receiveRefundAvailableBalance').text(
			payload?.availableBalance != null
				? parseFloat(payload.availableBalance).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 })
				: '0.00'
		);
		$('#receiveRefundForm')[0].reset();
		$('#receiveRefundPaymentDate').val(new Date().toISOString().split('T')[0]);
		$('#receiveRefundForm').find('.field-validation-error').text('').removeClass('field-validation-error').addClass('field-validation-valid');
		loadAccountsForRefund();
		$('#receiveRefundModal').modal('show');
	};

	initializeDatePickers();
	await loadSuppliers();
	await loadWarehouses();

	window.purchaseReturnsPagination = new GenericPagination({
		tableId: 'purchaseReturnsTable',
		tbodyId: 'dataTableBody',
		apiBase: '/api/PurchaseReturns',
		searchInputId: '#__purchaseReturnsSearchInput__',
		extraQueryParams: () => {
			const statusRaw = $('#statusFilter').val();
			const parsed = parseStatusFilter(statusRaw);
			return {
				supplierId: $('#supplierFilter').val() || null,
				warehouseId: $('#warehouseFilter').val() || null,
				status: parsed.status,
				returnStatus: parsed.returnStatus,
				referenceCode: ($('#referenceCodeFilter').val() || '').trim() || null,
				startDate: ($('#dateFromFilter').val() || '').trim() || null,
				endDate: ($('#dateToFilter').val() || '').trim() || null,
			};
		},
		reportTitle: resources.purchaseReturnsReport,
		exportFilename: 'PurchaseReturns',
		printLabel: resources.printBtn,
		noDataMessage: resources.noPurchaseReturnsFound,
		noDataSubtext: resources.adjustSearchOrFilter,
		noDataIcon: 'fas fa-undo',
		isSearchingFn: () => {
			return ($('#supplierFilter').val() || '').trim() !== '' ||
				($('#warehouseFilter').val() || '').trim() !== '' ||
				($('#statusFilter').val() || '').trim() !== '' ||
				($('#referenceCodeFilter').val() || '').trim() !== '' ||
				($('#dateFromFilter').val() || '').trim() !== '' ||
				($('#dateToFilter').val() || '').trim() !== '';
		},
		renderRow(pr, index, rowNumber) {
			const id = pr?.id || pr?.Id || '';
			const referenceCode = pr?.referenceCode || pr?.ReferenceCode || '—';
			const formattedReturnDate = pr?.returnDateFormatted || pr?.ReturnDateFormatted || '—';
			const supplierId = pr?.supplierId || pr?.SupplierId;
			const supplierName = supplierId ? (suppliersMap?.[supplierId] || pr?.supplierName || pr?.SupplierName || '—') : (pr?.supplierName || pr?.SupplierName || '—');
			const originalInvoiceId = pr?.originalInvoiceId || pr?.OriginalInvoiceId;
			const originalInvoiceRemainingToPay = pr?.originalInvoiceRemainingToPay || pr?.OriginalInvoiceRemainingToPay;
			const netTotal = pr?.netTotal ?? pr?.NetTotal;
			const availableBalance = pr?.availableBalance ?? pr?.AvailableBalance;

			const netTotalText = (netTotal === null || typeof netTotal === 'undefined')
				? '—'
				: Number(netTotal).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
			const availableText = (availableBalance === null || typeof availableBalance === 'undefined')
				? '—'
				: Number(availableBalance).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });

			const status = pr?.status ?? pr?.Status;
			const statusText = pr?.statusText || pr?.StatusText || (status != null ? String(status) : '—');
			const returnStatus = pr?.returnStatus ?? pr?.ReturnStatus;
			const returnStatusText = pr?.returnStatusText || pr?.ReturnStatusText || (returnStatus != null ? String(returnStatus) : '—');

			let statusClass = 'status-badge status-badge--draft fw-bolder';
			if (status === 1) statusClass = 'status-badge status-badge--draft fw-bolder';
			else if (status === 2) statusClass = 'status-badge status-badge--approved fw-bolder';
			else if (status === 3) statusClass = 'status-badge status-badge--cancelled fw-bolder';
			else if (status === 4) statusClass = 'status-badge status-badge--cancelled fw-bolder';

			let returnStatusClass = 'status-badge status-badge--draft fw-bolder';
			if (returnStatus === 1) returnStatusClass = 'status-badge status-badge--partially-paid fw-bolder';
			else if (returnStatus === 2) returnStatusClass = 'status-badge status-badge--partially-used fw-bolder';
			else if (returnStatus === 3) returnStatusClass = 'status-badge status-badge--fully-paid fw-bolder';

			const showApprove = status === 1;
			const showEdit = status === 1;
			const showDelete = status === 1;
			const canUseBalance = Number(availableBalance || 0) > 0 && status !== 3;

			const originalInvoiceLink = originalInvoiceId
				? `<a href="/Dashboard/PurchaseInvoices/View?id=${originalInvoiceId}" class="text-decoration-none" data-bs-toggle="tooltip" >   <i class="fas fa-file-invoice text-primary"></i></a>`
				: '—';

			return `
				<tr>
					<td class="text-center" dir="ltr"><strong>${referenceCode}</strong></td>
					<td class="text-center">${formattedReturnDate}</td>
					<td class="text-center">${supplierName}</td>
					<td class="text-center">${originalInvoiceLink}</td>
					<td class="text-center" dir="ltr"><strong>${netTotalText}</strong></td>
					<td class="text-center" dir="ltr"><strong>${availableText}</strong></td>
					<td class="text-center"><span class="${statusClass}" data-bs-toggle="tooltip" title="${statusText}">${statusText}</span></td>
					<td class="text-center"><span class="${returnStatusClass}" data-bs-toggle="tooltip" title="${returnStatusText}">${returnStatusText}</span></td>
					<td>
						<div class="d-flex justify-content-center">
							<div class="btn-group">
								<button type="button" class="btn btn-sm btn-outline-primary dropdown-toggle" data-bs-toggle="dropdown" data-bs-boundary="viewport">
									<i class="fa-solid fa-ellipsis-vertical"></i>
								</button>
								<ul class="dropdown-menu dropdown-menu-end">
									<li>
										<button type="button" class="dropdown-item" data-action="view" data-id="${id}">
											<i class="fa-solid fa-eye"></i> ${resources?.viewBtn || 'View'}
										</button>
									</li>
									${showApprove ? `
									<li>
										<button type="button" class="dropdown-item approve-active" data-action="approve" data-id="${id}">
											<i class="fa-solid fa-check action-icon action-icon--success"></i> ${resources?.approveBtn || 'Approve'}
										</button>
									</li>` : ''}
									${showEdit ? `
									<li>
										<button type="button" class="dropdown-item" data-action="edit" data-id="${id}">
											<i class="fa-solid fa-pen-to-square"></i> ${resources?.editBtn || 'Edit'}
										</button>
									</li>` : ''}
									${canUseBalance ? `
									<li><hr class="dropdown-divider"></li>
									<li>
										<button type="button" class="dropdown-item" data-action="apply-credit"
											data-id="${id}"
											data-reference-code="${referenceCode}"
											data-supplier-name="${supplierName}"
											data-available-balance="${availableBalance || 0}"
											data-original-invoice-remaining-to-pay="${originalInvoiceRemainingToPay || 0}">
											<i class="fa-solid fa-credit-card"></i> ${resources?.useAsPayment || 'Apply as credit'}
										</button>
									</li>
									<li>
										<button type="button" class="dropdown-item" data-action="receive-refund"
											data-id="${id}"
											data-reference-code="${referenceCode}"
											data-supplier-name="${supplierName}"
											data-available-balance="${availableBalance || 0}"
											data-original-invoice-remaining-to-pay="${originalInvoiceRemainingToPay || 0}">
											<i class="fa-solid fa-hand-holding-dollar"></i> ${resources?.receiveCash || 'Receive refund'}
										</button>
									</li>` : ''}

								   <li><hr class="dropdown-divider"></li>
								   	${showDelete ? `
									<li>
										<button type="button" class="dropdown-item text-danger" data-action="delete" data-id="${id}">
											<i class="fa-regular fa-trash-can  action-icon action-icon--danger" s></i> ${resources?.deleteBtn || 'Delete'}
										</button>
									</li>` : ''}
								</ul>
							</div>
						</div>
					</td>
				</tr>`;
		}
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

		if (window.purchaseReturnsPagination?.currentState) {
			window.purchaseReturnsPagination.currentState.searchTerm = '';
			window.purchaseReturnsPagination.currentState.pageNumber = 1;
		}

		window.purchaseReturnsPagination?.reload?.();
	});

	$(document).on('click', '[data-action="view"]', function () {
		const id = $(this).data('id');
		if (!id) return;
		window.location.href = `/Dashboard/PurchaseReturns/View?id=${id}`;
	});

	$(document).on('click', '[data-action="edit"]', function () {
		const id = $(this).data('id');
		if (!id) return;
		window.location.href = `/Dashboard/PurchaseReturns/Edit?id=${id}`;
	});

	$(document).on('click', '[data-action="approve"]', function () {
		const id = $(this).data('id');
		if (!id) return;

		alert.GenericConfirmation({
			title: resources?.approveConfirmationTitle || 'تأكيد الموافقة',
			text: resources?.approveConfirmationMessage || 'هل أنت متأكد من الموافقة؟',
			icon: 'warning',
			confirmButtonColor: '#28a745',
			confirmButtonText: resources?.approveBtn || 'نعم، وافق',
			cancelButtonText: resources?.cancelButton || 'إلغاء'
		}, function () {
			$.ajax({
				url: '/api/PurchaseReturns/approve',
				type: 'POST',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify(id),
				success: (response) => {
					if (response?.success) {
						alert.Success2?.(response?.message);
						window.purchaseReturnsPagination?.reload?.();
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
				url: '/api/PurchaseReturns/delete',
				type: 'POST',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify(id),
				success: (response) => {
					if (response?.success) {
						alert.Success2?.(response?.message);
						window.purchaseReturnsPagination?.reload?.();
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

	$(document).on('click', '[data-action="apply-credit"]', function () {
		const $btn = $(this);
		openApplyAsCreditModal({
			id: $btn.data('id'),
			referenceCode: $btn.data('reference-code'),
			supplierName: $btn.data('supplier-name'),
			availableBalance: $btn.data('available-balance'),
			originalInvoiceRemainingToPay: $btn.data('original-invoice-remaining-to-pay')
		});
	});

	$(document).on('click', '[data-action="receive-refund"]', function () {
		const $btn = $(this);
		openReceiveRefundModal({
			id: $btn.data('id'),
			referenceCode: $btn.data('reference-code'),
			supplierName: $btn.data('supplier-name'),
			availableBalance: $btn.data('available-balance'),
			originalInvoiceRemainingToPay: $btn.data('original-invoice-remaining-to-pay')
		});
	});

	$('#saveApplyAsCredit').on('click', function () {
		const $form = $('#applyAsCreditForm');
		$form.find('.field-validation-valid').text('').removeClass('field-validation-error').addClass('field-validation-valid');
		const purchaseReturnId = $('#applyAsCreditPurchaseReturnId').val();
		const usedAmount = $('#applyAsCreditUsedAmount').val();
		if (!usedAmount || usedAmount <= 0) {
			const $errorMsg = $('#applyAsCreditUsedAmount').next('.field-validation-valid');
			$errorMsg.text('Please enter a valid amount').removeClass('field-validation-valid').addClass('field-validation-error');
			return;
		}

		const data = { purchaseReturnId, usedAmount: parseFloat(usedAmount) };
		const $btn = $(this);
		const originalBtnText = $btn.html();
		$btn.prop('disabled', true);
		$btn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Processing...');

		$.ajax({
			url: '/api/PurchaseReturnUsages/use-return-to-pay',
			type: 'POST',
			contentType: 'application/json',
			data: JSON.stringify(data),
			success: function (response) {
				if (response?.success) {
					$('#applyAsCreditModal').modal('hide');
					alert.Success2?.(response?.message || 'Applied as credit successfully');
					window.purchaseReturnsPagination?.reload?.();
				} else {
					alert.Error2?.(response?.message || 'Failed to apply as credit');
				}
			},
			error: function (xhr) {
				let errorMessage = 'Failed to apply as credit';
				if (xhr?.responseText) {
					try {
						const response = JSON.parse(xhr.responseText);
						errorMessage = response.message || errorMessage;
						if (response.errors) {
							for (const [, messages] of Object.entries(response.errors)) {
								const $field = $('#applyAsCreditUsedAmount');
								const $errorMsg = $field.next('.field-validation-valid, .field-validation-error');
								if (messages && messages.length > 0) {
									$errorMsg.text(messages[0]).removeClass('field-validation-valid').addClass('field-validation-error');
								}
							}
						}
					} catch {
						errorMessage = xhr.responseText;
					}
				}
				alert.Error2?.(errorMessage);
			},
			complete: function () {
				$btn.prop('disabled', false);
				$btn.html(originalBtnText);
			}
		});
	});

	$('#saveReceiveRefund').on('click', function () {
		const $form = $('#receiveRefundForm');
		$form.find('.field-validation-valid').text('').removeClass('field-validation-error').addClass('field-validation-valid');
		const purchaseReturnId = $('#receiveRefundPurchaseReturnId').val();
		const accountId = $('#receiveRefundAccountId').val();
		const totalAmount = $('#receiveRefundTotalAmount').val();
		const paymentDate = $('#receiveRefundPaymentDate').val();
		const description = $('#receiveRefundDescription').val();

		let hasError = false;
		if (!accountId) {
			const $errorMsg = $('#receiveRefundAccountId').next('.field-validation-valid');
			$errorMsg.text('Please select an account').removeClass('field-validation-valid').addClass('field-validation-error');
			hasError = true;
		}
		if (!totalAmount || totalAmount <= 0) {
			const $errorMsg = $('#receiveRefundTotalAmount').next('.field-validation-valid');
			$errorMsg.text('Please enter a valid amount').removeClass('field-validation-valid').addClass('field-validation-error');
			hasError = true;
		}
		if (!paymentDate) {
			const $errorMsg = $('#receiveRefundPaymentDate').next('.field-validation-valid');
			$errorMsg.text('Please select payment date').removeClass('field-validation-valid').addClass('field-validation-error');
			hasError = true;
		}
		if (hasError) return;

		const data = {
			purchaseReturnId,
			accountId,
			totalAmount: parseFloat(totalAmount),
			paymentDate,
			description
		};

		const $btn = $(this);
		const originalBtnText = $btn.html();
		$btn.prop('disabled', true);
		$btn.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Processing...');

		$.ajax({
			url: '/api/PurchaseReturnUsages/refund-from-supplier',
			type: 'POST',
			contentType: 'application/json',
			data: JSON.stringify(data),
			success: function (response) {
				if (response?.success) {
					$('#receiveRefundModal').modal('hide');
					alert.Success2?.(response?.message || 'Refund received successfully');
					window.purchaseReturnsPagination?.reload?.();
				} else {
					alert.Error2?.(response?.message || 'Failed to receive refund');
				}
			},
			error: function (xhr) {
				let errorMessage = 'Failed to receive refund';
				if (xhr?.responseText) {
					try {
						const response = JSON.parse(xhr.responseText);
						errorMessage = response.message || errorMessage;
						if (response.errors) {
							for (const [field, messages] of Object.entries(response.errors)) {
								const $field = $(`#receiveRefund${field}`);
								const $errorMsg = $field.next('.field-validation-valid, .field-validation-error');
								if (messages && messages.length > 0 && $errorMsg.length > 0) {
									$errorMsg.text(messages[0]).removeClass('field-validation-valid').addClass('field-validation-error');
								}
							}
						}
					} catch {
						errorMessage = xhr.responseText;
					}
				}
				alert.Error2?.(errorMessage);
			},
			complete: function () {
				$btn.prop('disabled', false);
				$btn.html(originalBtnText);
			}
		});
	});
});
