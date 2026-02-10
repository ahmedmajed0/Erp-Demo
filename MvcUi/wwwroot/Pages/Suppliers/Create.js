// SupplierForm.js
class SupplierForm {
    constructor(config) {
        this.resources = config.resources;
        this.contactIndex = config.initialContactCount || 0;
        this.addressIndex = config.initialAddressCount || 0;
        this.bankAccountIndex = config.initialBankAccountCount || 0;
        this.init();
    }

    init() {
        this.setupEventListeners();
    }

    setupEventListeners() {
        const self = this;

        // Add Contact button
        $('#addContactBtn').click(function () {
            self.addContact();
        });

        // Remove Contact button
        $(document).on('click', '.remove-contact-btn', function () {
            self.removeContact($(this));
        });

        // Add Address button
        $('#addAddressBtn').click(function () {
            self.addAddress();
        });

        // Remove Address button
        $(document).on('click', '.remove-address-btn', function () {
            self.removeAddress($(this));
        });

        // Add Bank Account button
        $('#addBankAccountBtn').click(function () {
            self.addBankAccount();
        });

        // Remove Bank Account button
        $(document).on('click', '.remove-bank-account-btn', function () {
            self.removeBankAccount($(this));
        });

        // Form submission
        $('#supplierForm').submit(function (e) {
            return self.validateForm(e);
        });

        // Remove invalid class on input
        $('input, select, textarea').on('input change', function () {
            $(this).removeClass('is-invalid');
        });
    }

    addContact() {
        const template = $('#contactTemplate').clone();
        template.attr('id', '');
        template.show();
        template.attr('data-index', this.contactIndex);

        template.find('input, select').each((index, element) => {
            const $element = $(element);
            const templateName = $element.data('name') || $element.attr('name');
            if (templateName) {
                $element.attr('name', templateName.replace('INDEX', this.contactIndex));
            }
        });

        $('#contactsContainer').append(template);
        this.contactIndex++;
    }

    removeContact($button) {
        const row = $button.closest('.field-row');
        const self = this;

        if (typeof alert !== 'undefined' && alert.DeleteConfirmation) {
            alert.DeleteConfirmation(function (result) {
                if (result) {
                    row.remove();
                    self.reindexContacts();
                }
            });
        } else {
            if (confirm('Are you sure you want to delete this contact?')) {
                row.remove();
                self.reindexContacts();
            }

        }
    }

    reindexContacts() {
        $('#contactsContainer .field-row').not('.field-header').each(function (index) {
            $(this).attr('data-index', index);
            $(this).find('input, select').each(function () {
                const $element = $(this);
                const name = $element.attr('name');
                if (name && name.includes('Contacts[')) {
                    const newName = name.replace(/Contacts\[\d+\]/, 'Contacts[' + index + ']');
                    $element.attr('name', newName);
                }
            });
        });
        this.contactIndex = $('#contactsContainer .field-row').not('.field-header').length;
    }

    addAddress() {
        const template = $('#addressTemplate').clone();
        template.attr('id', '');
        template.show();
        template.attr('data-index', this.addressIndex);

        template.find('input, select').each((index, element) => {
            const $element = $(element);
            const templateName = $element.data('name') || $element.attr('name');
            if (templateName) {
                $element.attr('name', templateName.replace('INDEX', this.addressIndex));
            }
        });

        $('#addressesContainer').append(template);
        this.addressIndex++;
    }

    removeAddress($button) {
        const row = $button.closest('.field-row');
        const self = this;

        if (typeof alert !== 'undefined' && alert.DeleteConfirmation) {
            alert.DeleteConfirmation(function (result) {
                if (result) {
                    row.remove();
                    self.reindexAddresses();
                }
            });
        } else {
            if (confirm('Are you sure you want to delete this address?')) {
                row.remove();
                self.reindexAddresses();
            }

        }
    }

    reindexAddresses() {
        $('#addressesContainer .field-row').not('.field-header').each(function (index) {
            $(this).attr('data-index', index);
            $(this).find('input, select').each(function () {
                const $element = $(this);
                const name = $element.attr('name');
                if (name && name.includes('Addreses[')) {
                    const newName = name.replace(/Addreses\[\d+\]/, 'Addreses[' + index + ']');
                    $element.attr('name', newName);
                }
            });
        });
        this.addressIndex = $('#addressesContainer .field-row').not('.field-header').length;
    }

    addBankAccount() {
        const template = $('#bankAccountTemplate').clone();
        template.attr('id', '');
        template.show();
        template.attr('data-index', this.bankAccountIndex);

        template.find('input, select').each((index, element) => {
            const $element = $(element);
            const templateName = $element.data('name') || $element.attr('name');
            if (templateName) {
                $element.attr('name', templateName.replace('INDEX', this.bankAccountIndex));
            }
        });

        $('#bankAccountsContainer').append(template);
        this.bankAccountIndex++;
    }

    removeBankAccount($button) {
        const row = $button.closest('.field-row');
        const self = this;

        if (typeof alert !== 'undefined' && alert.DeleteConfirmation) {
            alert.DeleteConfirmation(function (result) {
                if (result) {
                    row.remove();
                    self.reindexBankAccounts();
                    self.ensureNoBankAccountsPlaceholders();
                }
            });
        } else {
            if (confirm('Are you sure you want to delete this bank account?')) {
                row.remove();
                self.reindexBankAccounts();
                self.ensureNoBankAccountsPlaceholders();
            }
        }
    }

    reindexBankAccounts() {
        $('#bankAccountsContainer .field-row').not('.field-header').each(function (index) {
            $(this).attr('data-index', index);
            $(this).find('input, select').each(function () {
                const $element = $(this);
                const name = $element.attr('name');
                if (name && name.includes('BankAccounts[')) {
                    const newName = name.replace(/BankAccounts\[\d+\]/, 'BankAccounts[' + index + ']');
                    $element.attr('name', newName);
                }
            });
        });
        this.bankAccountIndex = $('#bankAccountsContainer .field-row').not('.field-header').length;
    }

    ensureNoBankAccountsPlaceholders() {
        const rowsCount = $('#bankAccountsContainer .field-row').length;
        if (rowsCount === 0) {
            $('[name^="BankAccounts["]').remove();
        }
    }

    validateForm(e) {
        let isValid = true;

        $('.is-invalid').removeClass('is-invalid');
        $('.alert-danger').remove();

        this.cleanEmptyBankAccounts();
        this.ensureNoBankAccountsPlaceholders();

        // Validate Supplier Name (required)
        const supplierName = $('#Supplier_Name');
        if (!supplierName.val() || supplierName.val().trim() === '') {
            supplierName.addClass('is-invalid');
            isValid = false;
        }

        // Validate Contacts - Value is required if contact exists
        $('#contactsContainer .field-row').not('.field-header').each(function () {
            const valueInput = $(this).find('input[name$=".Value"]');
            if (valueInput.length && (!valueInput.val() || valueInput.val().trim() === '')) {
                valueInput.addClass('is-invalid');
                isValid = false;
            }
        });

        // Validate Addresses - StreetName and City are required if address exists
        $('#addressesContainer .field-row').not('.field-header').each(function () {
            const streetNameInput = $(this).find('input[name$=".StreetName"]');
            const cityInput = $(this).find('input[name$=".City"]');

            if (streetNameInput.length && (!streetNameInput.val() || streetNameInput.val().trim() === '')) {
                streetNameInput.addClass('is-invalid');
                isValid = false;
            }

            if (cityInput.length && (!cityInput.val() || cityInput.val().trim() === '')) {
                cityInput.addClass('is-invalid');
                isValid = false;
            }
        });

        // Validate Bank Accounts - BankName, AccountName, AccountNumber, IBAN are required if bank account exists
        $('#bankAccountsContainer .field-row').not('.field-header').each(function () {
            const bankNameInput = $(this).find('input[name$=".BankName"]');
            const accountNameInput = $(this).find('input[name$=".AccountName"]');
            const accountNumberInput = $(this).find('input[name$=".AccountNumber"]');
            const ibanInput = $(this).find('input[name$=".IBAN"]');

            if (bankNameInput.length && (!bankNameInput.val() || bankNameInput.val().trim() === '')) {
                bankNameInput.addClass('is-invalid');
                isValid = false;
            }

            if (accountNameInput.length && (!accountNameInput.val() || accountNameInput.val().trim() === '')) {
                accountNameInput.addClass('is-invalid');
                isValid = false;
            }

            if (accountNumberInput.length && (!accountNumberInput.val() || accountNumberInput.val().trim() === '')) {
                accountNumberInput.addClass('is-invalid');
                isValid = false;
            }

            if (ibanInput.length && (!ibanInput.val() || ibanInput.val().trim() === '')) {
                ibanInput.addClass('is-invalid');
                isValid = false;
            }
        });

        if (!isValid) {
            e.preventDefault();

            const errorDiv = $(`<div class="alert alert-danger" role="alert"><i class="fas fa-exclamation-triangle"></i> ${this.resources.completeRequiredFields}</div>`);
            $('#supplierForm').prepend(errorDiv);

            const firstInvalid = $('.is-invalid').first();
            if (firstInvalid.length > 0) {
                $('html, body').animate({
                    scrollTop: firstInvalid.offset().top - 100
                }, 500);
                firstInvalid.focus();
            }

            setTimeout(function () {
                $('.alert-danger').fadeOut();
            }, 10000);
        }

        return isValid;
    }

    cleanEmptyBankAccounts() {
        const self = this;
        $('#bankAccountsContainer .field-row').each(function () {
            const $row = $(this);
            const textInputs = $row.find('input[type="text"], input[type="url"], input[type="email"], input:not([type])');
            const hasAnyValue = textInputs.filter(function () {
                const v = ($(this).val() || '').toString().trim();
                return v.length > 0;
            }).length > 0;
            const anyChecked = $row.find('input[type="checkbox"]:checked').length > 0;
            if (!hasAnyValue && !anyChecked) {
                $row.remove();
            }
        });
        self.reindexBankAccounts();
    }
}

// Auto-initialize when DOM is ready
$(document).ready(function () {
    // Check if config exists (set by Razor page)
    if (typeof supplierConfig !== 'undefined') {
        window.supplierForm = new SupplierForm(supplierConfig);
    }
});


