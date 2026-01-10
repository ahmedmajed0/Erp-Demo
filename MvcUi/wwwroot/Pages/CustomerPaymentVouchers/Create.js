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

    class CustomerPaymentVoucherCreate {
        constructor(config) {
            this.config = config || {};
            this.currentInvoices = [];
            this.init();
        }

        init() {
            this.cacheDom();
            this.bindEvents();

            if (this.$customerSelect.length && this.$customerSelect.val()) {
                this.onCustomerChanged();
            }
        }

        cacheDom() {
            this.$customerSelect = $('#customerSelect');
            this.$payOldFirstSwitch = $('#payOldFirstSwitch');

            this.$customerLoading = $('#customerLoading');
            this.$invoicesLoading = $('#invoicesLoading');

            this.$cusNameText = $('#cusNameText');
            this.$cusPhoneText = $('#cusPhoneText');
            this.$cusEmailText = $('#cusEmailText');
            this.$cusVATText = $('#cusVATText');

            this.$unpaidInvoicesBody = $('#unpaidInvoicesBody');
            this.$invoicesEmptyState = $('#invoicesEmptyState');
            this.$selectedInvoicesInputs = $('#selectedInvoicesInputs');

            this.$selectAllInvoicesBtn = $('#selectAllInvoicesBtn');
            this.$clearInvoicesBtn = $('#clearInvoicesBtn');
        }

        bindEvents() {
            const self = this;

            this.$customerSelect.on('change', function () {
                self.onCustomerChanged();
            });

            this.$selectAllInvoicesBtn.on('click', function () {
                if (!self.$customerSelect.val()) return;
                self.currentInvoices.forEach(x => x._selected = true);
                self.renderInvoicesTable();
            });

            this.$clearInvoicesBtn.on('click', function () {
                if (!self.$customerSelect.val()) return;
                self.currentInvoices.forEach(x => x._selected = false);
                self.renderInvoicesTable();
            });

            this.$payOldFirstSwitch.on('change', function () {
                if (!self.$customerSelect.val()) return;
                self.renderInvoicesTable();
            });

            $(document).on('change', '.cpv-invoice-check', function () {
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

        clearCustomerInfo() {
            this.$cusNameText.text('');
            this.$cusPhoneText.text('');
            this.$cusEmailText.text('');
            this.$cusVATText.text('');
        }

        resetInvoicesUIToEmpty() {
            this.currentInvoices = [];
            this.$unpaidInvoicesBody.empty();

            const msg = (this.$invoicesEmptyState.length ? this.$invoicesEmptyState.text() : (this.config.noDataText || 'No data found'));
            this.$unpaidInvoicesBody.append(
                $('<tr>').append(
                    $('<td>', {
                        colSpan: 6,
                        class: 'text-center erp-muted py-4',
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
                    const ad = new Date(a.dueDate || a.DueDate || a.dueDateUtc || a.DueDateUtc || 0).getTime();
                    const bd = new Date(b.dueDate || b.DueDate || b.dueDateUtc || b.DueDateUtc || 0).getTime();
                    return ad - bd;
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
                    name: 'CustomerPaymentVoucher.SalesInvoiceIds[' + i + ']',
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
                            class: 'text-center erp-muted py-4',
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
                        paymentStatusClass = 'badge bg-label-warning rounded-pill';
                        break;
                    case 1:
                    case 2:
                        paymentStatusClass = 'badge bg-label-success rounded-pill';
                        break;
                    case 3:
                        paymentStatusClass = 'badge bg-label-danger rounded-pill';
                        break;
                    default:
                        paymentStatusClass = 'badge bg-label-secondary rounded-pill';
                        break;
                }

                const remaining = numberOrZero(inv.remainingAmountToPay || inv.RemainingAmountToPay);

                const $tr = $('<tr>');

                $tr.append(
                    $('<td>', { class: 'text-center' }).append(
                        $('<input>', {
                            type: 'checkbox',
                            class: 'form-check-input cpv-invoice-check',
                            'data-id': inv.id,
                            checked: !!inv._selected
                        })
                    )
                );

                $tr.append($('<td>', { text: reference }));
                $tr.append($('<td>', { text: formatDate(dueDate) }));
                $tr.append($('<td>', { class: 'invoice-title', text: desc }));
                $tr.append($('<td>', { class: 'text-end', text: remaining.toFixed(2) }));
                $tr.append(
                    $('<td>', { class: 'text-end' }).append(
                        $('<span>', { class: paymentStatusClass, text: paymentStatusText })
                    )
                );

                this.$unpaidInvoicesBody.append($tr);
            }

            this.$selectAllInvoicesBtn.prop('disabled', false);
            this.$clearInvoicesBtn.prop('disabled', false);
            this.renderSelectedInvoiceInputs();
        }

        loadCustomerDetails(customerId) {
            const self = this;
            this.setLoading(this.$customerLoading, true);

            return $.ajax({
                url: '/api/Customers/' + customerId,
                type: 'GET'
            }).done(function (payload) {
                if (!payload || payload.success !== true) return;
                const c = payload.data;
                self.$cusNameText.text((c && (c.name || c.Name)) ? (c.name || c.Name) : '');
                self.$cusPhoneText.text((c && (c.phone || c.Phone || c.mobile || c.Mobile)) ? (c.phone || c.Phone || c.mobile || c.Mobile) : '');
                self.$cusEmailText.text((c && (c.email || c.Email)) ? (c.email || c.Email) : '');
                self.$cusVATText.text((c && (c.vatNumber || c.VATNumber || c.taxNumber || c.TaxNumber)) ? (c.vatNumber || c.VATNumber || c.taxNumber || c.TaxNumber) : '');
            }).always(function () {
                self.setLoading(self.$customerLoading, false);
            });
        }

        loadUnpaidInvoices(customerId) {
            const self = this;
            this.setLoading(this.$invoicesLoading, true);

            return $.ajax({
                url: '/api/SalesInvoices/customer-invoices/' + customerId,
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(customerId)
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

        onCustomerChanged() {
            const customerId = this.$customerSelect.val();

            this.clearCustomerInfo();
            this.resetInvoicesUIToEmpty();

            if (!customerId) return;

            $.when(
                this.loadCustomerDetails(customerId),
                this.loadUnpaidInvoices(customerId)
            );
        }
    }

    $(function () {
        if (window.customerPaymentVoucherCreateConfig) {
            window.customerPaymentVoucherCreate = new CustomerPaymentVoucherCreate(window.customerPaymentVoucherCreateConfig);
        } else {
            window.customerPaymentVoucherCreate = new CustomerPaymentVoucherCreate({});
        }
    });
})();
