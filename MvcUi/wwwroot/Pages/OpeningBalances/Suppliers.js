class SuppliersOpeningBalancesForm {
    constructor() {
        this.lineIndex = this.getInitialLineCount();
        this.init();
    }

    init() {
        this.initSelect2($('#supplierOpeningBalancesForm'));
        this.setupEventListeners();
        this.syncIndexInputs();
        this.updateDisabledSuppliers();
        this.updateAddButtonVisibility();
    }

    setupEventListeners() {
        const self = this;

        $('#addOpeningBalanceLineBtn').on('click', function () {
            if (!self.validateLastRow()) return;
            self.addLineRow();
        });

        $(document).on('click', '.remove-ob-line-btn', function () {
            self.removeLineRow($(this));
        });

        $(document).on('change', '#obItemsContainer select[name*="OpeningBalancesRequest.Items"][name$=".SupplierId"]', function () {
            self.clearSelectValidation($(this));
            self.updateDisabledSuppliers();
        });

        $(document).on('input', '#obItemsContainer input[name*="OpeningBalancesRequest.Items"][name$=".Amount"]', function () {
            self.clearInputValidation($(this));
        });
    }

    getInitialLineCount() {
        const $rows = $('#obItemsContainer .ob-line-row');
        return $rows.length;
    }

    addLineRow() {
        const template = $('#obLineTemplate').clone();
        template.attr('id', '').show();
        template.attr('data-index', this.lineIndex);

        template.find('span.select2').remove();
        template.find('select.select2-hidden-accessible')
            .removeClass('select2-hidden-accessible')
            .removeAttr('data-select2-id')
            .removeAttr('tabindex')
            .removeAttr('aria-hidden');
        template.find('option[data-select2-id]').removeAttr('data-select2-id');

        template.find('input, select').each((idx, el) => {
            const $el = $(el);
            const name = $el.attr('name');
            if (name) $el.attr('name', name.replace(/INDEX/g, this.lineIndex));
        });

        $('#obItemsContainer').append(template);
        this.lineIndex++;

        this.initSelect2(template);

        this.updateDisabledSuppliers();
        this.updateAddButtonVisibility();

        this.syncIndexInputs();
    }

    removeLineRow($btn) {
        const $rows = $('#obItemsContainer .ob-line-row');
        if ($rows.length <= 1) {
            return;
        }

        $btn.closest('.ob-line-row').remove();
        this.reindexRows();
        this.updateDisabledSuppliers();
        this.updateAddButtonVisibility();
        this.syncIndexInputs();
    }

    reindexRows() {
        $('#obItemsContainer .ob-line-row').each((i, row) => {
            const $row = $(row);
            $row.attr('data-index', i);

            $row.find('input, select').each(function () {
                const $el = $(this);
                const name = $el.attr('name');
                if (name && name.includes('OpeningBalancesRequest.Items[')) {
                    const newName = name.replace(/OpeningBalancesRequest\.Items\[\d+\]/, 'OpeningBalancesRequest.Items[' + i + ']');
                    $el.attr('name', newName);
                }
            });
        });

        this.lineIndex = $('#obItemsContainer .ob-line-row').length;
    }

    syncIndexInputs() {
        const $form = $('#supplierOpeningBalancesForm');
        if ($form.length === 0) return;

        $form.find('input[name="OpeningBalancesRequest.Items.index"]').remove();

        $('#obItemsContainer .ob-line-row').each((i) => {
            $('<input>', {
                type: 'hidden',
                name: 'OpeningBalancesRequest.Items.index',
                value: i
            }).appendTo($form);
        });
    }

    validateLastRow() {
        const $rows = $('#obItemsContainer .ob-line-row');
        if ($rows.length === 0) return true;

        const $lastRow = $rows.last();
        const $supplierSelect = $lastRow.find('select[name*="OpeningBalancesRequest.Items"][name$=".SupplierId"]');
        const $amountInput = $lastRow.find('input[name*="OpeningBalancesRequest.Items"][name$=".Amount"]');

        let isValid = true;

        const supplierVal = ($supplierSelect.val() || '').toString().trim();
        if (!supplierVal) {
            this.markSelectInvalid($supplierSelect);
            isValid = false;
        }

        const amountRaw = ($amountInput.val() || '').toString().trim();
        const amountVal = amountRaw === '' ? NaN : Number(amountRaw);
        if (!Number.isFinite(amountVal)) {
            this.markInputInvalid($amountInput);
            isValid = false;
        }

        if (!isValid) {
            const $firstInvalid = $lastRow.find('.input-validation-error').first();
            if ($firstInvalid.length) {
                $firstInvalid.trigger('focus');
            }
        }

        return isValid;
    }

    markInputInvalid($input) {
        if (!$input || $input.length === 0) return;
        $input.addClass('input-validation-error');
    }

    clearInputValidation($input) {
        if (!$input || $input.length === 0) return;
        $input.removeClass('input-validation-error');
    }

    markSelectInvalid($select) {
        if (!$select || $select.length === 0) return;
        $select.addClass('input-validation-error');

        const $selection = $select.next('.select2-container').find('.select2-selection');
        if ($selection.length) {
            $selection.addClass('input-validation-error');
        }
    }

    clearSelectValidation($select) {
        if (!$select || $select.length === 0) return;
        $select.removeClass('input-validation-error');

        const $selection = $select.next('.select2-container').find('.select2-selection');
        if ($selection.length) {
            $selection.removeClass('input-validation-error');
        }
    }

    updateDisabledSuppliers() {
        const $selects = $('#obItemsContainer select[name*="OpeningBalancesRequest.Items"][name$=".SupplierId"]');
        if ($selects.length === 0) return;

        const selected = [];
        $selects.each(function () {
            const val = ($(this).val() || '').toString();
            if (val) selected.push(val);
        });

        $selects.each(function () {
            const $s = $(this);
            const currentVal = ($s.val() || '').toString();

            $s.find('option').each(function () {
                const $opt = $(this);
                const optVal = ($opt.attr('value') || '').toString();
                if (!optVal) return;

                const shouldDisable = selected.includes(optVal) && optVal !== currentVal;
                $opt.prop('disabled', shouldDisable);
            });

            if ($s.hasClass('select2-hidden-accessible')) {
                $s.trigger('change.select2');
            }
        });

        this.updateAddButtonVisibility();
    }

    updateAddButtonVisibility() {
        const $btn = $('#addOpeningBalanceLineBtn');
        if ($btn.length === 0) return;

        const $selects = $('#obItemsContainer select[name*="OpeningBalancesRequest.Items"][name$=".SupplierId"]');
        if ($selects.length === 0) {
            $btn.removeClass('d-none').prop('disabled', false);
            return;
        }

        const $first = $selects.first();
        const totalSuppliers = $first.find('option').filter(function () {
            const v = ($(this).attr('value') || '').toString();
            return v !== '';
        }).length;

        const selectedSet = new Set();
        $selects.each(function () {
            const v = ($(this).val() || '').toString();
            if (v) selectedSet.add(v);
        });

        const allSelected = totalSuppliers > 0 && selectedSet.size >= totalSuppliers;
        if (allSelected) {
            $btn.addClass('d-none').prop('disabled', true);
        } else {
            $btn.removeClass('d-none').prop('disabled', false);
        }
    }

    initSelect2($root) {
        if (!$root || $root.length === 0) return;
        if (typeof $.fn.select2 !== 'function') return;

        const $selects = $root.find('select.select2').filter(function () {
            return $(this).closest('#obLineTemplate').length === 0;
        });
        if ($selects.length === 0) return;

        $selects.each(function () {
            const $s = $(this);
            const placeholder = $s.data('placeholder') || $s.find('option:first').text() || '';

            try {
                if ($s.hasClass('select2-hidden-accessible')) {
                    $s.select2('destroy');
                }
            } catch (e) {
                // ignore
            }

            $s.select2({
                placeholder: placeholder,
                width: '100%'
            });
        });
    }
}

$(document).ready(function () {
    new SuppliersOpeningBalancesForm();
});
