class JournalEntryForm {
    constructor(config) {
        this.initialLineCount = config.initialLineCount || 0;
        this.accounts = (config && Array.isArray(config.accounts)) ? config.accounts : [];
        this.lineIndex = this.initialLineCount;
        this.init();
    }

    init() {
        try {
            this.setupEventListeners();
            this.initExistingRows();
            this.ensureMinimumRows();
            this.updateBalances();
        } catch (error) {
            console.error('Init error:', error);
        }
    }

    setupEventListeners() {
        const self = this;

        $('#addJeLineBtn').on('click', function () {
            if (!self.canAddNewRow()) return;
            self.addLineRow();
        });

        $(document).on('click', '.remove-line-btn', function () {
            self.removeLineRow($(this));
        });

        $(document).on('input change', '.debit-input, .credit-input', function () {
            const $row = $(this).closest('.erp-line-row');
            self.handleDebitCreditInput($row, $(this));
            self.updateBalances();
        });

        $(document).on('change', '.account-select', function () {
            const $row = $(this).closest('.erp-line-row');
            self.updateAccountOptionsVisibility();
            self.updateBalances();
        });

        // Prevent posting if not balanced
        $('#postBtn').on('click', function (e) {
            if (!self.isBalanced()) {
                e.preventDefault();
                if (typeof toastr !== 'undefined') {
                    toastr.error(window.journalEntryConfig?.resources?.entryNotBalanced || 'Entry must be balanced to post');
                } else {
                    alert('Entry must be balanced to post');
                }
                return false;
            }
        });
    }

    canAddNewRow() {
        const $rows = $('#jeItemsContainer .erp-line-row');
        if ($rows.length === 0) return true;

        const $lastRow = $rows.last();

        if (window.JournalEntryLineValidation && typeof window.JournalEntryLineValidation.validateRow === 'function') {
            const ok = window.JournalEntryLineValidation.validateRow($lastRow, true);
            if (!ok) {
                if (typeof toastr !== 'undefined') toastr.warning('Please complete the current line before adding a new one');
            }
            return ok;
        }

        const accountId = $lastRow.find('select[name$=".AccountId"]').val();
        const debit = this.parseNum($lastRow.find('.debit-input').val());
        const credit = this.parseNum($lastRow.find('.credit-input').val());

        const hasAccount = !!accountId && String(accountId) !== '00000000-0000-0000-0000-000000000000';
        const hasAmount = debit > 0 || credit > 0;
        const ok = hasAccount && hasAmount;

        if (!ok) {
            if (typeof toastr !== 'undefined') {
                toastr.warning('Please complete the current line before adding a new one');
            } else {
                alert('Please complete the current line before adding a new one');
            }
        }

        return ok;
    }

    initExistingRows() {
        const self = this;
        try {
            const $rows = $('#jeItemsContainer .erp-line-row');
            if ($rows.length === 0) {
                console.log('No existing rows found');
                return;
            }

            $rows.each(function () {
                const $row = $(this);
                try {
                    self.populateAccountSelect($row.find('.account-select'));
                } catch (error) {
                    console.error('Error populating account select:', error);
                }
            });

            self.updateDeleteButtonVisibility();
            self.syncLinesIndexInputs();
        } catch (error) {
            console.error('Error in initExistingRows:', error);
        }
    }

    addLineRow() {
        const template = $('#jeLineTemplate').clone();
        template.attr('id', '').show();
        template.attr('data-index', this.lineIndex);

        template.find('.select2-container').remove();
        template.find('select.account-select')
            .removeClass('select2-hidden-accessible')
            .removeAttr('data-select2-id')
            .removeAttr('tabindex')
            .removeAttr('aria-hidden');

        template.find('input, select').each((idx, el) => {
            const $el = $(el);
            const name = $el.attr('name');
            if (name) $el.attr('name', name.replace(/INDEX/g, this.lineIndex));
            const dataIndex = $el.attr('data-index');
            if (dataIndex === 'INDEX') $el.attr('data-index', this.lineIndex);
        });

        $('#jeItemsContainer').append(template);
        this.lineIndex++;

        const $select = template.find('.account-select');
        this.populateAccountSelect($select);

        this.updateBalances();
        this.updateDeleteButtonVisibility();
        this.syncLinesIndexInputs();
    }

    removeLineRow($btn) {
        const $rows = $('#jeItemsContainer .erp-line-row');
        if ($rows.length <= 2) {
            if (typeof toastr !== 'undefined') {
                toastr.warning('You must have at least 2 lines in a journal entry');
            }
            this.updateDeleteButtonVisibility();
            return;
        }

        $btn.closest('.erp-line-row').remove();
        this.reindexRows();
        this.updateBalances();
        this.updateDeleteButtonVisibility();
    }

    reindexRows() {
        $('#jeItemsContainer .erp-line-row').each((i, row) => {
            const $row = $(row);
            $row.attr('data-index', i);
            $row.find('input, select').each(function () {
                const $el = $(this);
                const name = $el.attr('name');
                if (name && name.includes('JournalEntry.EntryLines[')) {
                    const newName = name.replace(/JournalEntry\.EntryLines\[\d+\]/, 'JournalEntry.EntryLines[' + i + ']');
                    $el.attr('name', newName);
                }
                const dataIndex = $el.attr('data-index');
                if (dataIndex && !isNaN(dataIndex)) $el.attr('data-index', i);
            });
        });
        this.lineIndex = $('#jeItemsContainer .erp-line-row').length;
        this.syncLinesIndexInputs();
    }

    syncLinesIndexInputs() {
        const $form = $('#journalEntryForm');
        if ($form.length === 0) return;

        $form.find('input[name="JournalEntry.EntryLines.index"]').remove();

        $('#jeItemsContainer .erp-line-row').each((i) => {
            $('<input>', {
                type: 'hidden',
                name: 'JournalEntry.EntryLines.index',
                value: i
            }).appendTo($form);
        });
    }

    populateAccountSelect($select) {
        try {
            if (!$select || $select.length === 0) {
                console.warn('Select element not found');
                return;
            }

            const placeholderText = $select.data('placeholder') || $select.find('option:first').text() || 'Select Account';
            let currentValue = $select.data('selected-account-id') || $select.val();

            // Destroy select2 if already initialized
            if ($select.hasClass('select2-hidden-accessible')) {
                try {
                    currentValue = $select.select2('val') || currentValue || $select.val();
                    $select.select2('destroy');
                } catch (e) {
                    console.warn('Select2 destroy error:', e);
                }
            }

            $select.empty();
            $select.append($('<option>', { value: '', text: placeholderText }));

            if (!Array.isArray(this.accounts)) {
                console.warn('Accounts is not an array');
                return;
            }

            this.accounts.forEach(a => {
                try {
                    const aid = a.accountId || a.AccountId || a.id || a.Id;
                    const code = a.code || a.Code || '';
                    const name = a.name || a.Name || a.nameAr || a.NameAr || '';
                    const nature = a.accountNature != null ? a.accountNature : a.AccountNature;

                    if (!aid) return;

                    const displayText = code ? `${code} - ${name}` : name;
                    const $opt = $('<option>', { value: aid, text: displayText });

                    if (nature != null) $opt.attr('data-account-nature', nature);

                    $select.append($opt);
                } catch (error) {
                    console.error('Error adding account option:', error);
                }
            });

            // Initialize select2
            try {
                if (typeof $.fn.select2 !== 'undefined') {
                    $select.select2({
                        width: '100%',
                        allowClear: true,
                        placeholder: placeholderText
                    });
                }
            } catch (error) {
                console.warn('Select2 init error:', error);
            }

            if (currentValue) {
                $select.val(String(currentValue)).trigger('change');
            } else {
                $select.val('').trigger('change');
            }
            $select.removeData('selected-account-id');
        } catch (error) {
            console.error('Error in populateAccountSelect:', error);
        }
    }

    refreshAllAccountSelects() {
        const self = this;
        $('#jeItemsContainer .account-select').each(function () {
            self.populateAccountSelect($(this));
        });
    }

    handleDebitCreditInput($row, $input) {
        const isDebit = $input.hasClass('debit-input');
        const value = this.parseNum($input.val());

        if (value > 0) {
            const $otherInput = isDebit ? $row.find('.credit-input') : $row.find('.debit-input');
            $otherInput.val('0');
        }
    }

    parseNum(v) {
        const n = parseFloat(v);
        return isNaN(n) ? 0 : n;
    }

    updateBalances() {
        let totalDebit = 0;
        let totalCredit = 0;

        $('#jeItemsContainer .erp-line-row').each((i, row) => {
            const $row = $(row);
            totalDebit += this.parseNum($row.find('.debit-input').val());
            totalCredit += this.parseNum($row.find('.credit-input').val());
        });

        const difference = Math.abs(totalDebit - totalCredit);
        const isBalanced = difference < 0.01; // Allow for small rounding differences

        $('#totalDebitText').text(totalDebit.toFixed(2));
        $('#totalCreditText').text(totalCredit.toFixed(2));
        $('#differenceText').text(difference.toFixed(2));

        const $status = $('#balanceStatus');
        if (isBalanced) {
            $status.removeClass('unbalanced').addClass('balanced');
            $status.html('<i class="fas fa-check-circle"></i> Balanced');
            $('#differenceText').removeClass('difference').addClass('balanced');
        } else {
            $status.removeClass('balanced').addClass('unbalanced');
            $status.html('<i class="fas fa-exclamation-circle"></i> Not Balanced');
            $('#differenceText').removeClass('balanced').addClass('difference');
        }
    }

    isBalanced() {
        let totalDebit = 0;
        let totalCredit = 0;

        $('#jeItemsContainer .erp-line-row').each((i, row) => {
            const $row = $(row);
            totalDebit += this.parseNum($row.find('.debit-input').val());
            totalCredit += this.parseNum($row.find('.credit-input').val());
        });

        const difference = Math.abs(totalDebit - totalCredit);
        return difference < 0.01;
    }

    updateAccountOptionsVisibility() {
        const selectedIds = [];
        $('#jeItemsContainer .account-select').each(function () {
            const v = $(this).val();
            if (v) selectedIds.push(String(v));
        });

        $('#jeItemsContainer .account-select').each(function () {
            const $select = $(this);
            const currentVal = $select.val();
            $select.find('option').each(function () {
                const $opt = $(this);
                const val = $opt.val();
                if (!val) return;
                if (val !== currentVal && selectedIds.includes(String(val))) {
                    $opt.prop('disabled', true).hide();
                } else {
                    $opt.prop('disabled', false).show();
                }
            });
        });
    }

    updateDeleteButtonVisibility() {
        const $rows = $('#jeItemsContainer .erp-line-row');
        $rows.toggleClass('hide-delete', $rows.length <= 2);
        const canDelete = $rows.length > 2;
        $('#jeItemsContainer .remove-line-btn').toggle(canDelete);
    }

    ensureMinimumRows() {
        try {
            const $rows = $('#jeItemsContainer .erp-line-row');
            const rowCount = $rows.length;

            console.log('Current row count:', rowCount);

            if (rowCount < 2) {
                const rowsNeeded = 2 - rowCount;
                console.log('Adding', rowsNeeded, 'rows');
                for (let i = 0; i < rowsNeeded; i++) {
                    this.addLineRow();
                }
            }
        } catch (error) {
            console.error('Error in ensureMinimumRows:', error);
        }
    }
}

// ============================================
// Client-Side Validation for Journal Entry Lines
// ============================================
(function () {
    'use strict';

    const resources = (window.journalEntryConfig && window.journalEntryConfig.resources)
        ? window.journalEntryConfig.resources
        : {};

    const ValidationHelper = {
        showError: function ($element, message) {
            $element.addClass('input-validation-error');

            let $span = $element.closest('td').find('.field-validation-error, .field-validation-valid');
            if ($span.length === 0) {
                $span = $('<span class="text-danger small d-block field-validation-error"></span>');
                $element.closest('td').append($span);
            }

            $span.removeClass('field-validation-valid')
                .addClass('field-validation-error')
                .text(message)
                .show();
        },

        clearError: function ($element) {
            $element.removeClass('input-validation-error');

            let $span = $element.closest('td').find('.field-validation-error');
            $span.removeClass('field-validation-error')
                .addClass('field-validation-valid')
                .text('')
                .hide();
        },

        isEmptyGuid: function (value) {
            if (!value) return true;
            const emptyGuid = '00000000-0000-0000-0000-000000000000';
            return String(value).toLowerCase() === emptyGuid.toLowerCase();
        }
    };

    const LineValidation = {
        validateAccount: function ($row, force) {
            const $accountSelect = $row.find('select[name$=".AccountId"]');
            const value = $accountSelect.val();

            const isEmpty = (!value || ValidationHelper.isEmptyGuid(value));
            if (isEmpty) {
                if (force) {
                    ValidationHelper.showError($accountSelect, resources.accountRequired || 'Account is required');
                    return false;
                }
                ValidationHelper.clearError($accountSelect);
                return true;
            }

            ValidationHelper.clearError($accountSelect);
            return true;
        },

        validateDebitCredit: function ($row, force) {
            const $debitInput = $row.find('.debit-input');
            const $creditInput = $row.find('.credit-input');

            const debit = parseFloat($debitInput.val()) || 0;
            const credit = parseFloat($creditInput.val()) || 0;

            // Both cannot be empty
            if (debit === 0 && credit === 0) {
                if (force) {
                    ValidationHelper.showError($debitInput, resources.debitOrCreditRequired || 'Either debit or credit must be entered');
                    return false;
                }
                ValidationHelper.clearError($debitInput);
                ValidationHelper.clearError($creditInput);
                return true;
            }

            // Both cannot have values
            if (debit > 0 && credit > 0) {
                ValidationHelper.showError($debitInput, resources.bothDebitCreditNotAllowed || 'Cannot have both debit and credit');
                ValidationHelper.showError($creditInput, resources.bothDebitCreditNotAllowed || 'Cannot have both debit and credit');
                return false;
            }

            ValidationHelper.clearError($debitInput);
            ValidationHelper.clearError($creditInput);
            return true;
        },

        validateRow: function ($row, force) {
            let isValid = true;

            isValid = this.validateAccount($row, force) && isValid;
            isValid = this.validateDebitCredit($row, force) && isValid;

            return isValid;
        },

        validateAllRows: function () {
            let isValid = true;
            const $rows = $('#jeItemsContainer .erp-line-row');
            let hasValidLine = false;

            $rows.each(function () {
                const $row = $(this);
                const accountId = $row.find('select[name$=".AccountId"]').val();

                if (accountId && accountId !== '' && accountId !== '00000000-0000-0000-0000-000000000000') {
                    hasValidLine = true;
                    if (!LineValidation.validateRow($row, true)) {
                        isValid = false;
                    }
                }
            });

            if (!hasValidLine) {
                if (typeof toastr !== 'undefined') {
                    toastr.warning('Please add at least 2 lines with accounts selected');
                } else {
                    alert('Please add at least 2 lines with accounts selected');
                }
                return false;
            }

            // Check if entry is balanced
            let totalDebit = 0;
            let totalCredit = 0;
            $rows.each(function () {
                const $row = $(this);
                totalDebit += parseFloat($row.find('.debit-input').val()) || 0;
                totalCredit += parseFloat($row.find('.credit-input').val()) || 0;
            });

            const difference = Math.abs(totalDebit - totalCredit);
            if (difference >= 0.01) {
                if (typeof toastr !== 'undefined') {
                    toastr.error(resources.entryNotBalanced || 'Entry must be balanced. Difference: ' + difference.toFixed(2));
                } else {
                    alert('Entry must be balanced. Difference: ' + difference.toFixed(2));
                }
                return false;
            }

            return isValid;
        }
    };

    window.JournalEntryLineValidation = LineValidation;

    $(document).on('blur', '#jeItemsContainer select[name$=".AccountId"]', function () {
        try {
            LineValidation.validateAccount($(this).closest('.erp-line-row'), false);
        } catch (error) {
            console.error('Validation error:', error);
        }
    });

    $(document).on('blur', '#jeItemsContainer .debit-input, #jeItemsContainer .credit-input', function () {
        try {
            LineValidation.validateDebitCredit($(this).closest('.erp-line-row'), false);
        } catch (error) {
            console.error('Validation error:', error);
        }
    });

    $(document).on('change', '#jeItemsContainer select[name$=".AccountId"]', function () {
        try {
            LineValidation.validateAccount($(this).closest('.erp-line-row'), false);
        } catch (error) {
            console.error('Validation error:', error);
        }
    });

    const form = document.getElementById('journalEntryForm');
    if (form) {
        form.addEventListener('submit', function (e) {
            if (!LineValidation.validateAllRows()) {
                e.preventDefault();
                e.stopPropagation();
                return false;
            }
            return true;
        });
    }
})();

let journalEntryForm;
$(document).ready(() => {
    console.log('Document ready');
    try {
        const cfg = window.journalEntryConfig || {};
        console.log('Config:', cfg);
        console.log('Accounts count:', cfg.accounts ? cfg.accounts.length : 0);

        journalEntryForm = new JournalEntryForm(cfg);
        console.log('JournalEntryForm initialized successfully');
    } catch (error) {
        console.error('Error initializing JournalEntryForm:', error);
        alert('Error initializing form. Please check console for details.');
    }
});