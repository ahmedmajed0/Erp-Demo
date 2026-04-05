(function () {
    'use strict';

    function formatDate(iso) {
        if (!iso) return '';
        const d = new Date(iso);
        if (isNaN(d.getTime())) return '';
        return d.toLocaleDateString();
    }

    function numberOrZero(v) {
        const n = Number(v);
        return isNaN(n) ? 0 : n;
    }

    class SupplierPaymentVoucherDetails {
        constructor(config) {
            this.config = config || {};
            this.currentInvoices = [];
            this.init();
        }

        init() {
            this.cacheDom();
            this.bindEvents();

            if (this.$supplierSelect.length && this.$supplierSelect.val()) {
                this.onSupplierChanged();
            }
        }

        cacheDom() {
            this.$supplierSelect = $('#supplierSelect');
            this.$payOldFirstSwitch = $('#payOldFirstSwitch');

            this.$supplierLoading = $('#supplierLoading');
            this.$invoicesLoading = $('#invoicesLoading');

            this.$supNameText = $('#supNameText');
            this.$supPhoneText = $('#supPhoneText');
            this.$supEmailText = $('#supEmailText');
            this.$supVATText = $('#supVATText');

            this.$unpaidInvoicesBody = $('#unpaidInvoicesBody');
            this.$invoicesEmptyState = $('#invoicesEmptyState');
            this.$selectedInvoicesInputs = $('#selectedInvoicesInputs');

            this.$selectAllInvoicesBtn = $('#selectAllInvoicesBtn');
            this.$clearInvoicesBtn = $('#clearInvoicesBtn');
        }

        bindEvents() {
            const self = this;

            this.$supplierSelect.on('change', function () {
                self.onSupplierChanged();
            });

            this.$selectAllInvoicesBtn.on('click', function () {
                self.currentInvoices.forEach(x => x._selected = true);
                self.renderInvoicesTable();
            });

            this.$clearInvoicesBtn.on('click', function () {
                self.currentInvoices.forEach(x => x._selected = false);
                self.renderInvoicesTable();
            });

            this.$payOldFirstSwitch.on('change', function () {
                self.renderInvoicesTable();
            });

            $(document).on('change', '.spv-invoice-check', function () {
                const id = $(this).data('id');
                const inv = self.currentInvoices.find(x => String(x.id) === String(id));
                if (inv) {
                    inv._selected = $(this).is(':checked');
                    self.renderSelectedInvoiceInputs();
                }
            });
        }

        setLoading($el, isLoading) {
            if (!$el || $el.length === 0) return;
            $el.css('display', isLoading ? 'flex' : 'none');
        }

        clearSupplierInfo() {
            this.$supNameText.text('');
            this.$supPhoneText.text('');
            this.$supEmailText.text('');
            this.$supVATText.text('');
        }

        resetInvoicesUIToEmpty() {
            this.currentInvoices = [];
            this.$unpaidInvoicesBody.empty();

            const msg = (this.$invoicesEmptyState.length ? this.$invoicesEmptyState.text() : '');
            this.$unpaidInvoicesBody.append(
                $('<tr>').append(
                    $('<td>', {
                        colSpan: 6,
                        class: 'text-center text-muted py-4',
                        text: msg
                    })
                )
            );

            this.$selectAllInvoicesBtn.prop('disabled', true);
            this.$clearInvoicesBtn.prop('disabled', true);
            this.renderSelectedInvoiceInputs();
        }

        sortInvoices() {
            if (this.$payOldFirstSwitch.is(':checked')) {
                this.currentInvoices.sort((a, b) => {
                    const ad = new Date(a.dueDate || a.DueDate || 0).getTime();
                    const bd = new Date(b.dueDate || b.DueDate || 0).getTime();

                    if (ad !== bd) return ad - bd;

                    const getNum = ref => {
                        const parts = (ref || '').split('-');
                        return parseInt(parts[parts.length - 1], 10) || 0;
                    };

                    const aNum = getNum(a.referenceCode || a.ReferenceCode);
                    const bNum = getNum(b.referenceCode || b.ReferenceCode);

                    // ? ?????? = ??? ???? = ??????
                    return aNum - bNum;
                });
                return;
            }

            this.currentInvoices.sort((a, b) => {
                const ai = (typeof a._originalIndex === 'number') ? a._originalIndex : 0;
                const bi = (typeof b._originalIndex === 'number') ? b._originalIndex : 0;
                return ai - bi;
            });
        }

        renderSelectedInvoiceInputs() {
            this.$selectedInvoicesInputs.empty();

            const selected = this.currentInvoices.filter(x => x._selected);
            for (let i = 0; i < selected.length; i++) {
                $('<input>', {
                    type: 'hidden',
                    name: 'SupplierPaymentVoucher.PurchaseInvoiceIds[' + i + ']',
                    value: selected[i].id
                }).appendTo(this.$selectedInvoicesInputs);
            }
        }

        renderInvoicesTable() {
            this.$unpaidInvoicesBody.empty();

            if (!this.currentInvoices || this.currentInvoices.length === 0) {
                this.$unpaidInvoicesBody.append(
                    $('<tr>').append(
                        $('<td>', {
                            colSpan: 6,
                            class: 'text-center text-muted py-4',
                            text: (this.config.noDataText || 'No data found')
                        })
                    )
                );
                this.$selectAllInvoicesBtn.prop('disabled', true);
                this.$clearInvoicesBtn.prop('disabled', true);
                this.renderSelectedInvoiceInputs();
                return;
            }

            this.sortInvoices();

            for (let i = 0; i < this.currentInvoices.length; i++) {
                const inv = this.currentInvoices[i];

                const reference = inv.referenceCode || inv.ReferenceCode || '';
                const dueDate = inv.dueDate || inv.DueDate || inv.dueDateUtc || inv.DueDateUtc;
                const desc = inv.description || inv.Description || inv.notes || inv.Notes || '';
                const paymentStatusText = inv.paymentStatusText || inv.PaymentStatusText || '';

                const paymentStatus = (inv.paymentStatus != null) ? inv.paymentStatus : inv.PaymentStatus;
                let paymentStatusClass = '';
                switch (paymentStatus) {
                    case 0:
                        paymentStatusClass = 'status-badge status-badge--unpaid fw-bolder';
                        break;
                    case 1:
                        paymentStatusClass = 'status-badge status-badge--partially-paid fw-bolder';
                        break;
                    case 2:
                        paymentStatusClass = 'status-badge status-badge--fully-paid fw-bolder';
                        break;
                    default:
                        paymentStatusClass = 'status-badge status-badge--unpaid fw-bolder';
                        break;
                }

                // IMPORTANT: correct remaining field
                const remaining = numberOrZero(inv.remainingAmountToPay || inv.RemainingAmountToPay);

                const $tr = $('<tr>');

                $tr.append(
                    $('<td>', { class: 'text-center' }).append(
                        $('<input>', {
                            type: 'checkbox',
                            class: 'form-check-input spv-invoice-check ',
                            'data-id': inv.id,
                            checked: !!inv._selected
                        })
                    )
                );

                $tr.append($('<td>', { class: 'text-center', text: reference }));
                $tr.append($('<td>', { class: 'text-center', text: formatDate(dueDate) }));
                $tr.append($('<td>', { class: 'text-center', text: desc }));
                $tr.append($('<td>', { class: 'text-center', text: remaining.toFixed(2) }));
                $tr.append(
                    $('<td>', { class: 'text-center' }).append(
                        $('<span>', { class: paymentStatusClass, text: paymentStatusText })
                    )
                );

                this.$unpaidInvoicesBody.append($tr);
            }

            this.$selectAllInvoicesBtn.prop('disabled', false);
            this.$clearInvoicesBtn.prop('disabled', false);
            this.renderSelectedInvoiceInputs();
        }

        loadSupplierDetails(supplierId) {
            const self = this;
            this.setLoading(this.$supplierLoading, true);

            return $.ajax({
                url: '/api/Suppliers/' + supplierId,
                type: 'GET'
            }).done(function (payload) {
                if (!payload || payload.success !== true) return;
                const s = payload.data;
                self.$supNameText.text((s && (s.name || s.Name)) ? (s.name || s.Name) : '');
                self.$supPhoneText.text((s && (s.phone || s.Phone || s.mobile || s.Mobile)) ? (s.phone || s.Phone || s.mobile || s.Mobile) : '');
                self.$supEmailText.text((s && (s.email || s.Email)) ? (s.email || s.Email) : '');
                self.$supVATText.text((s && (s.vatNumber || s.VATNumber || s.taxNumber || s.TaxNumber)) ? (s.vatNumber || s.VATNumber || s.taxNumber || s.TaxNumber) : '');
            }).always(function () {
                self.setLoading(self.$supplierLoading, false);
            });
        }

        loadUnpaidInvoices(supplierId) {
            const self = this;
            this.setLoading(this.$invoicesLoading, true);

            return $.ajax({
                url: '/api/PurchaseInvoices/unpaid-by-supplierId',
                type: 'GET',
                data: { supplierId: supplierId }
            }).done(function (payload) {
                if (!payload || payload.success !== true) {
                    self.currentInvoices = [];
                    self.renderInvoicesTable();
                    return;
                }

                const list = payload.data || [];
                self.currentInvoices = (list || []).map((x, idx) => {
                    const id = x.id || x.Id;
                    return Object.assign({}, x, { id: id, _selected: false, _originalIndex: idx });
                }).filter(x => !!x.id);

                self.renderInvoicesTable();
            }).always(function () {
                self.setLoading(self.$invoicesLoading, false);
            });
        }

        onSupplierChanged() {
            const supplierId = this.$supplierSelect.val();

            this.clearSupplierInfo();
            this.resetInvoicesUIToEmpty();

            if (!supplierId) return;

            $.when(
                this.loadSupplierDetails(supplierId),
                this.loadUnpaidInvoices(supplierId)
            );
        }
    }

    $(function () {
        if (window.supplierPaymentVoucherDetailsConfig) {
            window.supplierPaymentVoucherDetails = new SupplierPaymentVoucherDetails(window.supplierPaymentVoucherDetailsConfig);
        } else {
            window.supplierPaymentVoucherDetails = new SupplierPaymentVoucherDetails({});
        }
    });
})();
