// Enhanced toggle functionality with smooth animations
function toggleChildren(button, accountId) {
    const children = document.querySelectorAll(`tr[data-parent-id="${accountId}"]`);
    const isExpanded = button.classList.contains('expanded');

    children.forEach(row => {
        if (isExpanded) {
            row.style.opacity = '1';
            setTimeout(() => {
                // Only hide if not matched by search
                if (row.style.display !== 'none') {
                    row.classList.remove('visible');
                }
                row.style.opacity = '';
            }, 150);
        } else {
            // Only show if not filtered out by search
            if (row.style.display !== 'none') {
                row.classList.add('visible');
                row.style.opacity = '0';
                setTimeout(() => {
                    row.style.opacity = '1';
                }, 10);
            }
        }
    });

    if (isExpanded) {
        button.classList.remove('expanded');
    } else {
        button.classList.add('expanded');
    }
}

function expandAll() {
    const buttons = document.querySelectorAll('.toggle-children');
    buttons.forEach(btn => {
        if (!btn.classList.contains('expanded')) {
            btn.classList.add('expanded');
        }
    });

    const rows = document.querySelectorAll('.child-row');
    rows.forEach((row, index) => {
        // Only show if not filtered out by search
        if (row.style.display !== 'none') {
            setTimeout(() => {
                row.classList.add('visible');
                row.style.opacity = '0';
                setTimeout(() => {
                    row.style.opacity = '1';
                }, 50);
            }, index * 50);
        }
    });
}

function collapseAll() {
    const buttons = document.querySelectorAll('.toggle-children');
    buttons.forEach(btn => {
        btn.classList.remove('expanded');
    });

    const rows = document.querySelectorAll('.child-row');
    rows.forEach(row => {
        // Only hide if not filtered out by search
        if (row.style.display !== 'none') {
            row.style.opacity = '1';
            setTimeout(() => {
                row.classList.remove('visible');
                row.style.opacity = '';
            }, 100);
        }
    });
}

// Delete/Archive functionality
function handleDelete(accountId) {
    if (!accountId) {
        alert.Error2('Invalid account ID');
        return;
    }

    alert.DeleteConfirmation(function (result) {
        if (result) {
            // Show loading state
            const deleteBtn = document.querySelector(`button.delete-account[data-account-id="${accountId}"]`);
            if (!deleteBtn) {
                console.error('Delete button not found for account:', accountId);
                return;
            }

            const originalBtnText = deleteBtn.innerHTML;
            deleteBtn.disabled = true;
            deleteBtn.innerHTML = '<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>';

            // Call archive API
            fetch('/api/ChartOfAccounts/archieve', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'X-Requested-With': 'XMLHttpRequest'
                },
                body: JSON.stringify(accountId)
            })
                .then(response => {
                    if (!response.ok) {
                        return response.json().then(err => Promise.reject(err));
                    }
                    return response.json();
                })
                .then(data => {
                    if (data.success) {
                        alert.Success2(data.message);
                        // Remove the row with animation
                        removeAccountRow(accountId);
                    } else {
                        alert.Error2(data.message || 'Failed to archive account');
                    }
                })
                .catch(error => {
                    let errorMessage = 'Failed to archive account';
                    if (error && error.message) {
                        errorMessage = error.message;
                    } else if (typeof error === 'string') {
                        errorMessage = error;
                    }
                    alert.Error2(errorMessage);
                    console.error('Archive error:', error);
                })
                .finally(() => {
                    deleteBtn.disabled = false;
                    deleteBtn.innerHTML = originalBtnText;
                });
        }
    });
}

// Remove account row with animation
function removeAccountRow(accountId) {
    const accountRow = document.querySelector(`tr[data-account-id="${accountId}"]`);
    if (!accountRow) return;

    // Also remove all child rows
    const childRows = document.querySelectorAll(`tr[data-parent-id="${accountId}"]`);
    const allRowsToRemove = [accountRow, ...childRows];

    // Animate removal
    allRowsToRemove.forEach((row, index) => {
        setTimeout(() => {
            row.style.transition = 'opacity 0.3s ease, transform 0.3s ease';
            row.style.opacity = '0';
            row.style.transform = 'translateX(-20px)';

            setTimeout(() => {
                if (row.parentNode) {
                    row.parentNode.removeChild(row);
                }
            }, 300);
        }, index * 50);
    });

    // Check if table is empty after removal
    setTimeout(() => {
        checkEmptyTable();
    }, 500);
}

// Check if table is empty and show empty state
function checkEmptyTable() {
    const tableBody = document.querySelector('.accounts-table tbody');
    const remainingRows = tableBody.querySelectorAll('tr');

    if (remainingRows.length === 0) {
        // Show empty state
        const chartContent = document.querySelector('.chart-content');
        chartContent.innerHTML = `
            <div class="empty-state">
                <i class="fas fa-sitemap"></i>
                <h3>No Accounts Found</h3>
                <p>All accounts have been archived or removed.</p>
                <a href="/ChartOfAccounts/Details" class="btn btn-primary">
                    <i class="fas fa-plus"></i> Create First Account
                </a>
            </div>
        `;
    }
}

// Alternative PDF export using jsPDF library (more reliable)
function exportToPDF() {
    const exportBtn = document.querySelector('#exportPdfBtn');  // ✅ fixed selector
    const originalText = exportBtn.innerHTML;
    exportBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Generating PDF...';
    exportBtn.disabled = true;

    try {
        if (!window.jspdf || !window.jspdf.jsPDF) {
            throw new Error('jsPDF not loaded');
        }

        const { jsPDF } = window.jspdf;
        const doc = new jsPDF('p', 'mm', 'a4');

        // Title
        doc.setFontSize(18);
        doc.text('Chart of Accounts Report', 105, 20, { align: 'center' });

        // Date
        doc.setFontSize(10);
        const currentDate = new Date().toLocaleDateString('en-US', {
            year: 'numeric', month: 'long', day: 'numeric'
        });
        doc.text(`Generated on ${currentDate}`, 105, 30, { align: 'center' });

        // Table
        const table = document.querySelector('.accounts-table');
        const tableData = extractTableData(table);

        doc.autoTable({
            head: [tableData.headers],
            body: tableData.rows,
            startY: 40,
            styles: { fontSize: 9, cellPadding: 3 },
            headStyles: { fillColor: [37, 99, 235], textColor: 255 },
            alternateRowStyles: { fillColor: [249, 250, 251] },
            margin: { left: 10, right: 10 }
        });

        // Save
        const filename = `Chart_of_Accounts_${new Date().toISOString().split('T')[0]}.pdf`;
        doc.save(filename);

    } catch (err) {
        console.error('PDF export failed:', err);
        fallbackToPrintPDF();
    } finally {
        exportBtn.innerHTML = originalText;
        exportBtn.disabled = false;
    }
}

// Fallback PDF method - opens print dialog with PDF-optimized view
function fallbackToPrintPDF() {
    const exportBtn = document.querySelector('#exportDropdown');
    exportBtn.innerHTML = '<i class="fas fa-download me-1"></i> Export';
    exportBtn.disabled = false;

    alert('PDF library not available. Opening print dialog - you can save as PDF from there.');

    // Use the existing print function but with a message
    setTimeout(() => {
        printTable();
    }, 100);
}

// Extract table data for PDF generation
function extractTableData(table) {
    const headers = [];
    const rows = [];

    // Get headers (exclude Actions column)
    const headerCells = table.querySelectorAll('thead th');
    headerCells.forEach((th, index) => {
        if (index < headerCells.length - 1) { // Skip last column (Actions)
            headers.push(th.textContent.trim());
        }
    });

    // Get all visible rows
    const tableRows = table.querySelectorAll('tbody tr');
    tableRows.forEach(row => {
        if (row.style.display !== 'none' && (!row.classList.contains('child-row') || row.classList.contains('visible'))) {
            const rowData = [];
            const cells = row.querySelectorAll('td');

            cells.forEach((td, index) => {
                if (index < cells.length - 1) { // Skip last column (Actions)
                    let text = td.textContent.trim();

                    // Clean up the text (remove extra spaces and line breaks)
                    text = text.replace(/\s+/g, ' ').trim();

                    rowData.push(text);
                }
            });

            if (rowData.length > 0) {
                rows.push(rowData);
            }
        }
    });

    return { headers, rows };
}

// Get indentation level for a row
function getIndentLevel(rowIndex) {
    const tableRows = document.querySelectorAll('.accounts-table tbody tr');
    const row = tableRows[rowIndex];

    if (row) {
        const indentElement = row.querySelector('.account-indent');
        if (indentElement) {
            const marginLeft = indentElement.style.marginLeft || '0px';
            const pixels = parseInt(marginLeft.replace('px', '')) || 0;
            return Math.floor(pixels / 24); // Assuming 24px per indent level
        }
    }

    return 0;
}

function exportToExcel() {
    const exportBtn = document.querySelector('#exportExcelBtn');
    const originalText = exportBtn.innerHTML;
    exportBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Generating Excel...';
    exportBtn.disabled = true;

    try {
        // Call your API endpoint
        fetch('/api/ChartOfAccounts/export', {
            method: 'GET',
            headers: {
                'Accept': 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
            }
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error('Network response was not ok');
                }
                return response.blob();
            })
            .then(blob => {
                // Create a download link
                const url = window.URL.createObjectURL(blob);
                const a = document.createElement('a');
                a.href = url;
                a.download = `Chart_of_Accounts_${new Date().toISOString().split('T')[0]}.xlsx`;
                document.body.appendChild(a);
                a.click();
                window.URL.revokeObjectURL(url);
                document.body.removeChild(a);
            })
            .catch(error => {
                console.error('Error exporting to Excel:', error);
                alert('Failed to export to Excel: ' + error.message);
            })
            .finally(() => {
                exportBtn.innerHTML = originalText;
                exportBtn.disabled = false;
            });
    } catch (err) {
        console.error('Excel export failed:', err);
        exportBtn.innerHTML = originalText;
        exportBtn.disabled = false;
        alert('Failed to export to Excel: ' + err.message);
    }
}

// Enhanced print function that only prints the table
function printTable() {
    // Expand all rows before printing
    expandAll();

    setTimeout(() => {
        // Create print content
        const originalTable = document.querySelector('.accounts-table');
        const tableClone = originalTable.cloneNode(true);

        // Remove action buttons and toggle buttons
        const actionCells = tableClone.querySelectorAll('td:last-child, th:last-child');
        actionCells.forEach(cell => cell.remove());

        const toggleButtons = tableClone.querySelectorAll('.toggle-children');
        toggleButtons.forEach(btn => btn.remove());

        // Show all rows for printing
        const hiddenRows = tableClone.querySelectorAll('.child-row');
        hiddenRows.forEach(row => {
            row.style.display = 'table-row';
            row.classList.add('visible');
        });

        // Create print window
        const printWindow = window.open('', '_blank');
        printWindow.document.write(`
            <!DOCTYPE html>
            <html>
            <head>
                <title>Chart of Accounts</title>
                <style>
                    @media print {
                        @page {
                            margin: 0.5in;
                            size: A4;
                        }
                    }
                    
                    body {
                        font-family: Arial, sans-serif;
                        margin: 0;
                        padding: 20px;
                        background: white;
                    }
                    
                    .print-header {
                        text-align: center;
                        margin-bottom: 30px;
                        border-bottom: 2px solid #2563eb;
                        padding-bottom: 20px;
                    }
                    
                    .print-header h1 {
                        color: #2563eb;
                        margin: 0 0 10px 0;
                        font-size: 24px;
                    }
                    
                    .print-header p {
                        color: #6b7280;
                        margin: 0;
                        font-size: 14px;
                    }
                    
                    table {
                        width: 100%;
                        border-collapse: collapse;
                        margin-top: 20px;
                        font-size: 11px;
                    }
                    
                    th {
                        background-color: #f3f4f6;
                        padding: 10px 8px;
                        border: 1px solid #d1d5db;
                        font-weight: bold;
                        text-align: left;
                        font-size: 10px;
                        text-transform: uppercase;
                    }
                    
                    td {
                        padding: 8px;
                        border: 1px solid #e5e7eb;
                        vertical-align: top;
                    }
                    
                    tr:nth-child(even) {
                        background-color: #f9fafb;
                    }
                    
                    .account-indent {
                        display: inline-block;
                    }
                    
                    .account-type {
                        padding: 2px 6px;
                        border-radius: 3px;
                        font-size: 9px;
                        font-weight: bold;
                        text-transform: uppercase;
                    }
                    
                    .account-type-asset {
                        background: #dbeafe;
                        color: #1e40af;
                    }
                    
                    .account-type-liability {
                        background: #fee2e2;
                        color: #991b1b;
                    }
                    
                    .account-type-equity {
                        background: #dcfce7;
                        color: #166534;
                    }
                    
                    .account-type-income {
                        background: #fef3c7;
                        color: #92400e;
                    }
                    
                    .account-type-expense {
                        background: #f3e8ff;
                        color: #7c3aed;
                    }
                </style>
            </head>
            <body>
                <div class="print-header">
                    <h1>Chart of Accounts</h1>
                    <p>Generated on ${new Date().toLocaleDateString('en-US', {
            year: 'numeric',
            month: 'long',
            day: 'numeric',
            hour: '2-digit',
            minute: '2-digit'
        })}</p>
                </div>
                ${tableClone.outerHTML}
            </body>
            </html>
        `);

        printWindow.document.close();
        printWindow.focus();

        // Wait for content to load then print
        setTimeout(() => {
            printWindow.print();
            printWindow.close();
        }, 250);

    }, 300);
}

// Search functionality
function performSearch() {
    const nameQuery = document.getElementById('searchName').value.toLowerCase();
    const codeQuery = document.getElementById('searchCode').value.toLowerCase();
    //const categoryQuery = document.getElementById('searchCategory').value;
    const natureQuery = document.getElementById('searchNature').value;

    const rows = document.querySelectorAll('.accounts-table tbody tr');

    rows.forEach(row => {
        const nameText = row.querySelector('td:first-child').textContent.toLowerCase();
        const codeText = nameText.split(' - ')[0].toLowerCase(); // Extract code from first part
        //const categoryText = row.querySelector('td:nth-child(2)').textContent;
        const natureText = row.querySelector('td:nth-child(3)').textContent;

        const nameMatch = !nameQuery || nameText.includes(nameQuery);
        const codeMatch = !codeQuery || codeText.includes(codeQuery);
        //const categoryMatch = !categoryQuery || categoryText === categoryQuery;
        const natureMatch = !natureQuery || natureText === natureQuery;

        if (nameMatch && codeMatch && categoryMatch && natureMatch) {
            row.style.display = '';

            // Make sure parent rows are visible
            let parentId = row.dataset.parentId;
            while (parentId) {
                const parentRow = document.querySelector(`tr[data-account-id="${parentId}"]`);
                if (parentRow) {
                    parentRow.style.display = '';
                    // Expand parent if it has a toggle button
                    const toggleBtn = parentRow.querySelector('.toggle-children');
                    if (toggleBtn && !toggleBtn.classList.contains('expanded')) {
                        toggleBtn.classList.add('expanded');
                    }
                    parentId = parentRow.dataset.parentId;
                } else {
                    parentId = null;
                }
            }
        } else {
            row.style.display = 'none';
        }
    });

    // After filtering, expand all to show matching children
    expandAll();
}

function resetSearch() {
    // Clear all search inputs
    document.getElementById('searchName').value = '';
    document.getElementById('searchCode').value = '';
    //document.getElementById('searchCategory').value = '';
    document.getElementById('searchNature').value = '';

    // Reset select pickers if they're using a library
    if (typeof $ !== 'undefined' && $.fn.selectpicker) {
        $('#searchCategory').selectpicker('val', '');
        $('#searchNature').selectpicker('val', '');
        //$('#searchCategory').selectpicker('refresh');
        //$('#searchNature').selectpicker('refresh');
    }

    // Show all rows
    const rows = document.querySelectorAll('.accounts-table tbody tr');
    rows.forEach(row => {
        row.style.display = '';
    });

    // Collapse all after reset
    expandAll();
}

// Add event listeners for Enter key in search fields
document.addEventListener('DOMContentLoaded', function () {
    const searchInputs = document.querySelectorAll('#searchName, #searchCode');
    searchInputs.forEach(input => {
        input.addEventListener('keypress', function (e) {
            if (e.key === 'Enter') {
                performSearch();
            }
        });
    });
});

// Enhanced initialization with fade-in effect
document.addEventListener("DOMContentLoaded", () => {
    // Check if jsPDF is available for PDF functionality
    if (typeof window.jsPDF === 'undefined') {
        console.warn('jsPDF library not found. PDF export will not work. Please include the jsPDF libraries.');

        // Hide PDF export option if library not available
        const pdfExportItem = document.querySelector('a[onclick*="exportToPDF"]');
        if (pdfExportItem) {
            pdfExportItem.style.display = 'none';
        }
    }

    // Fade in the main container
    const container = document.querySelector('.container-fluid');
    if (container) {
        container.style.opacity = '0';
        setTimeout(() => {
            container.style.transition = 'opacity 0.5s ease';
            container.style.opacity = '1';
        }, 100);
    }

    // Initialize expanded state
    setTimeout(() => {
        expandAll();
    }, 300);

    // Add tooltips to action buttons
    const actionButtons = document.querySelectorAll('.btn-action');
    actionButtons.forEach(btn => {
        btn.addEventListener('mouseenter', function () {
            this.style.transform = 'scale(1.1)';
        });
        btn.addEventListener('mouseleave', function () {
            this.style.transform = 'scale(1)';
        });
    });

    // Override the print button click
    const printButton = document.querySelector('a[onclick*="printTable"]');
    if (printButton) {
        printButton.onclick = function (e) {
            e.preventDefault();
            printTable();
            return false;
        };
    }

    // Add event listeners for delete buttons
    document.addEventListener('click', function (e) {
        if (e.target.classList.contains('delete-account') ||
            (e.target.tagName === 'I' && e.target.closest('.delete-account'))) {
            e.preventDefault();
            const button = e.target.classList.contains('delete-account') ?
                e.target : e.target.closest('.delete-account');
            const accountId = button.getAttribute('data-account-id');
            if (accountId) {
                handleDelete(accountId);
            }
        }
    });
});

// Add keyboard navigation
document.addEventListener('keydown', function (e) {
    if (e.ctrlKey) {
        switch (e.key) {
            case 'e':
                e.preventDefault();
                expandAll();
                break;
            case 'c':
                e.preventDefault();
                collapseAll();
                break;
            case 'p':
                e.preventDefault();
                printTable();
                break;
        }
    }
});