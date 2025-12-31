/**
 * Add Payment Offcanvas
 */

'use strict';

document.addEventListener('DOMContentLoaded', function (e) {
  // Invoice amount
  const paymentAmount = document.querySelector('.invoice-amount');

  if (paymentAmount) {
    // NOTE:
    // - formatNumeral adds thousand separators (e.g. 1000 -> 1,000)
    // - <input type="number"> doesn't allow commas, which can make it look like it only accepts 3 digits.
    // So we only apply formatting when the input is a text input.
    if ((paymentAmount.getAttribute('type') || '').toLowerCase() !== 'number') {
      paymentAmount.addEventListener('input', event => {
        paymentAmount.value = formatNumeral(event.target.value, {
          numeralThousandsGroupStyle: 'thousand'
        });
      });
    }
  }
  // Datepicker
  const date = new Date(),
    invoiceDateList = document.querySelectorAll('.invoice-date');

  if (invoiceDateList) {
    invoiceDateList.forEach(function (invoiceDateEl) {
      invoiceDateEl.flatpickr({
        monthSelectorType: 'static',
        defaultDate: date,
        static: true
      });
    });
  }
});
