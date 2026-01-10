class SalesReturnForm {
    constructor(config) {
        this.itemsCount = (config && config.itemsCount) ? parseInt(config.itemsCount, 10) : 0;
        this.removedRows = new Map();
        this.init();
    }

    init() {
        this.bindEvents();
        this.moveHiddenRemovedRowsToRemovedSection();
        this.recalcAll();
    }

    moveHiddenRemovedRowsToRemovedSection() {
        const self = this;
        $('#returnItemsBody tr[data-removed="true"]').each(function () {
            const $row = $(this);
            self.removeRow($row, true);
        });
        self.closeAddItemDropdown();
    }

    recalcAll() {
        $('.return-item-row').each((_, el) => {
            const $row = $(el);
            this.recalcRow($row);
        });
        this.recalcTotals();
    }

    bindEvents() {
        const self = this;

        $(document).on('input change', '.returned-qty', function () {
            const $row = $(this).closest('.return-item-row');
            self.recalcRow($row);
            self.recalcTotals();
        });

        $(document).on('click', '.remove-return-item', function (e) {
            e.preventDefault();
            const $row = $(this).closest('.return-item-row');
            self.removeRow($row);
        });

        $(document).on('click', '.restore-return-item', function (e) {
            e.preventDefault();
            const key = $(this).data('key');
            self.restoreRow(key);
        });

        $(document).on('click', '#showAddItemDropdown', function () {
            self.populateAddItemDropdown();
            $('#addItemDropdown').show();
            $(this).hide();
        });

        $(document).on('change', '#itemToAddSelect', function () {
            const key = $(this).val();
            if (key) {
                self.restoreRow(key);
                self.closeAddItemDropdown();
            }
        });

        $('#salesReturnForm').on('submit', function (e) {
            const ok = self.validateForm();
            if (!ok) {
                e.preventDefault();
                e.stopImmediatePropagation();
                return;
            }
            self.prepareFormForSubmit();
        });

        $('#salesReturnForm').on('click', 'button[type="submit"], input[type="submit"]', function (e) {
            const ok = self.validateForm();
            if (!ok) {
                e.preventDefault();
                e.stopImmediatePropagation();
                self.restoreTemporarilyRemovedRows();
            }
        });
    }

    parseNum(val) {
        const n = parseFloat(val);
        return isNaN(n) ? 0 : n;
    }

    formatMoney(val) {
        const n = this.parseNum(val);
        return n.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }

    recalcRow($row) {
        const qty = parseInt($row.find('.returned-qty').val(), 10) || 0;
        const available = parseInt($row.find('.available-qty').data('available'), 10) || 0;

        let clamped = qty;
        if (clamped < 0) clamped = 0;
        if (clamped > available) clamped = available;
        if (clamped !== qty) {
            $row.find('.returned-qty').val(clamped);
        }

        const unitPrice = this.parseNum($row.find('.unit-price').val());
        const taxRate = this.parseNum($row.find('.tax-rate').val());
        const discountRate = this.parseNum($row.find('.discount-rate').val());
        const discountType = parseInt($row.find('.discount-type').val(), 10) || 0;
        const isTaxIncludedRaw = $row.find('.is-tax-included').val();
        const isTaxIncluded = (String(isTaxIncludedRaw).toLowerCase() === 'true' || String(isTaxIncludedRaw) === '1');

        let subTotal = 0;
        let taxAmount = 0;

        if (isTaxIncluded) {
            const gross = unitPrice * clamped;
            const rate = taxRate / 100.0;
            subTotal = rate > 0 ? (gross / (1 + rate)) : gross;
            taxAmount = gross - subTotal;
        } else {
            subTotal = unitPrice * clamped;
            taxAmount = subTotal * (taxRate / 100.0);
        }

        subTotal = Math.round(subTotal * 100) / 100;
        taxAmount = Math.round(taxAmount * 100) / 100;

        let discountAmount = 0;
        if (discountType === 0) {
            discountAmount = subTotal * (discountRate / 100.0);
        } else {
            discountAmount = discountRate;
        }

        discountAmount = Math.round(discountAmount * 100) / 100;

        const total = Math.round((subTotal + taxAmount - discountAmount) * 100) / 100;

        $row.find('.line-subtotal').val(subTotal);
        $row.find('.line-tax').val(taxAmount);
        $row.find('.line-discount').val(discountAmount);
        $row.find('.line-total').val(total);

        $row.find('.line-subtotal-text').text(this.formatMoney(subTotal));
        $row.find('.line-tax-text').text(this.formatMoney(taxAmount));
        $row.find('.line-discount-text').text(this.formatMoney(discountAmount));
        $row.find('.line-total-text').text(this.formatMoney(total));

        const $err = $row.find('.qty-error');
        if (clamped > available) {
            $err.text('Quantity exceeds available').show();
        } else {
            $err.text('').hide();
        }
    }

    recalcTotals() {
        let subTotal = 0;
        let tax = 0;
        let discount = 0;
        let net = 0;

        $('.return-item-row').each(function () {
            const $row = $(this);
            if ($row.data('removed') === true) return;
            const qty = parseInt($row.find('.returned-qty').val(), 10) || 0;
            if (qty <= 0) return;

            subTotal += parseFloat($row.find('.line-subtotal').val()) || 0;
            tax += parseFloat($row.find('.line-tax').val()) || 0;
            discount += parseFloat($row.find('.line-discount').val()) || 0;
            net += parseFloat($row.find('.line-total').val()) || 0;
        });

        subTotal = Math.round(subTotal * 100) / 100;
        tax = Math.round(tax * 100) / 100;
        discount = Math.round(discount * 100) / 100;
        net = Math.round(net * 100) / 100;

        $('#piSubTotalText').text(this.formatMoney(subTotal));
        $('#piTotalTaxText').text(this.formatMoney(tax));
        $('#piTotalDiscountText').text(this.formatMoney(discount));
        $('#piNetTotalText').text(this.formatMoney(net));

        $('#piSubTotal').val(subTotal);
        $('#piTotalTax').val(tax);
        $('#piTotalDiscount').val(discount);
        $('#piNetTotal').val(net);
    }

    validateForm() {
        let anySelected = false;
        let hasInvalid = false;

        $('.return-item-row').each(function () {
            const $row = $(this);
            if ($row.data('removed') === true) return;
            const qty = parseInt($row.find('.returned-qty').val(), 10) || 0;
            const available = parseInt($row.find('.available-qty').data('available'), 10) || 0;

            if (qty > 0) anySelected = true;
            if (qty < 0 || qty > available) hasInvalid = true;
        });

        if (hasInvalid) {
            if (typeof toastr !== 'undefined') {
                toastr.error('Please fix invalid returned quantities');
            } else {
                alert('Please fix invalid returned quantities');
            }
            return false;
        }

        if (!anySelected) {
            if (typeof toastr !== 'undefined') {
                toastr.warning('Please enter Returned Quantity for at least one item');
            } else {
                alert('Please enter Returned Quantity for at least one item');
            }
            return false;
        }

        return true;
    }

    disableRowInputs($row) {
        $row.find('input, select, textarea').each(function () {
            const $el = $(this);
            if ($el.attr('type') === 'hidden') return;
            $el.prop('disabled', true);
        });
    }

    enableRowInputs($row) {
        $row.find('input, select, textarea').each(function () {
            const $el = $(this);
            if ($el.attr('type') === 'hidden') return;
            $el.prop('disabled', false);
        });
    }

    getRowKey($row) {
        const $idInput = $row.find('input[name*="OriginalInvoiceItemId"]');
        return $idInput.val() || String($row.data('index'));
    }

    removeRow($row, skipDetach = false) {
        const key = this.getRowKey($row);
        if (!key) return;

        if (this.removedRows.has(key)) return;

        $row.data('removed', true);
        $row.find('.returned-qty').val(0);
        this.recalcRow($row);
        this.disableRowInputs($row);

        if (!skipDetach) {
            this.removedRows.set(key, $row.detach());
        } else {
            $row.hide();
            this.removedRows.set(key, $row);
        }

        this.updateRemovedItemsSummary();

        $('#removedItemsSection').show();
        this.recalcTotals();
        this.renumberMainRows();
    }

    restoreRow(key) {
        if (!key) return;
        const $row = this.removedRows.get(String(key));
        if (!$row) return;

        $row.data('removed', false);
        this.enableRowInputs($row);
        $row.show();
        $('#returnItemsBody').append($row);
        this.removedRows.delete(String(key));

        if (this.removedRows.size === 0) {
            $('#removedItemsSection').hide();
        } else {
            this.updateRemovedItemsSummary();
        }

        this.recalcRow($row);
        this.recalcTotals();
        this.renumberMainRows();
    }

    renumberMainRows() {
        $('#returnItemsBody .return-item-row').each(function (i) {
            $(this).find('td').first().text(i + 1);
        });
    }

    prepareFormForSubmit() {
        this.temporarilyRemovedRows = [];
        $('#returnItemsBody .return-item-row').each(function () {
            const $row = $(this);
            const qty = parseInt($row.find('.returned-qty').val(), 10) || 0;
            const isRemoved = $row.data('removed') === true;
            if (qty === 0 || isRemoved) {
                $row.detach();
                SalesReturnForm.temporarilyRemovedRows.push($row);
            }
        });
    }

    restoreTemporarilyRemovedRows() {
        if (SalesReturnForm.temporarilyRemovedRows && SalesReturnForm.temporarilyRemovedRows.length) {
            SalesReturnForm.temporarilyRemovedRows.forEach($row => {
                $('#returnItemsBody').append($row);
            });
            SalesReturnForm.temporarilyRemovedRows = [];
        }
    }

    updateRemovedItemsSummary() {
        const count = this.removedRows.size;
        const $summary = $('#removedItemsSummary');
        if (count === 0) {
            $summary.text('');
        } else {
            const items = Array.from(this.removedRows.values()).map($row => {
                const name = $row.find('.fw-semibold').first().text();
                const unit = $row.find('.available-qty').parent().text().trim();
                return `${name} (${unit})`;
            });
            $summary.html(`<strong>Removed items (${count}):</strong> ${items.join(', ')}`);
        }
    }

    populateAddItemDropdown() {
        const $select = $('#itemToAddSelect');
        $select.empty().append('<option value="">Select an item...</option>');
        this.removedRows.forEach(($row, key) => {
            const name = $row.find('.fw-semibold').first().text();
            const unit = $row.find('.available-qty').parent().text().trim();
            $select.append(`<option value="${key}">${name} (${unit})</option>`);
        });
    }

    closeAddItemDropdown() {
        $('#addItemDropdown').hide();
        $('#showAddItemDropdown').show();
        $('#itemToAddSelect').val('');
    }
}

let salesReturnForm;
$(document).ready(function () {
    salesReturnForm = new SalesReturnForm(window.SalesReturnConfig || {});
});
