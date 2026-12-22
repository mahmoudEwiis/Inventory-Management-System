// Product table on Products/Index: DataTables + AJAX, like bookList.js in BookListRazor.
//  - Loads rows from GET api/product.
//  - Search box, status tabs, sorting and paging all run in the browser.
//  - Delete: our confirm popup → DELETE api/product/{id} → Toastr message → reload.
(function () {
    'use strict';

    // Every value that goes into HTML passes through here, so a product named
    // <script> is shown as text. (DataTables inserts render output as HTML.)
    function escapeHtml(value) {
        return String(value ?? '')
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    // Plain-text column: escaped for display, raw for sorting and searching.
    function textColumn(data, type) {
        return type === 'display' ? escapeHtml(data) : data;
    }

    function productCell(row) {
        var tile = row.imageUrl
            ? '<img src="' + escapeHtml(row.imageUrl) + '" alt="" />'
            : escapeHtml(row.initials);
        var sku = row.sku
            ? '<div class="product-sku">' + escapeHtml(t('SKU: {0}', row.sku)) + '</div>'
            : '';
        return '<div class="product-cell">' +
            '<div class="product-tile ' + row.statusCss + '">' + tile + '</div>' +
            '<div><div class="product-name">' + escapeHtml(row.name) + '</div>' + sku + '</div>' +
            '</div>';
    }

    function stockCell(row) {
        return '<div class="stock-line">' +
            '<span class="stock-qty">' + escapeHtml(t('{0} units', row.quantity)) + '</span>' +
            '<span class="stock-min">' + escapeHtml(t('Min: {0}', row.minStock)) + '</span>' +
            '</div>' +
            '<div class="stock-bar"><div class="stock-bar-fill" style="width: ' + row.stockBarPercent + '%"></div></div>';
    }

    function actionCell(row) {
        var name = escapeHtml(row.name);
        // t() is given the raw name; the whole label is escaped once.
        var editLabel = escapeHtml(t('Edit {0}', row.name));
        var deleteLabel = escapeHtml(t('Delete {0}', row.name));
        var stockLabel = escapeHtml(t('Adjust stock for {0}', row.name));
        return '<a class="icon-btn" href="/Stock/Adjust/' + row.id + '" aria-label="' + stockLabel + '" title="' + escapeHtml(t('Adjust stock')) + '">' +
            '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M7 20V4M3 8l4-4 4 4M17 4v16M13 16l4 4 4-4" /></svg>' +
            '</a> ' +
            '<a class="icon-btn" href="/Products/Upsert/' + row.id + '" aria-label="' + editLabel + '" title="' + escapeHtml(t('Edit')) + '">' +
            '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" aria-hidden="true"><path d="M12 20h9M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z" /></svg>' +
            '</a> ' +
            '<button type="button" class="icon-btn icon-btn-danger js-delete" data-id="' + row.id + '" data-name="' + name + '" aria-label="' + deleteLabel + '" title="' + escapeHtml(t('Delete')) + '">' +
            '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" aria-hidden="true"><path d="M3 6h18M8 6V4h8v2M19 6l-1 14H6L5 6" /></svg>' +
            '</button>';
    }

    // ----- Status tabs -----
    var tabButtons = document.querySelectorAll('.tab-link[data-status]');
    var knownStatuses = Array.prototype.map.call(tabButtons, function (b) { return b.dataset.status; });
    var currentStatus = new URLSearchParams(location.search).get('status') || '';
    if (knownStatuses.indexOf(currentStatus) === -1) {
        currentStatus = ''; // unknown ?status= value: show all
    }

    // Custom filter: DataTables keeps only rows of the selected status.
    DataTable.ext.search.push(function (settings, searchData, index, row) {
        return settings.nTable.id !== 'product-table' || !currentStatus || row.status === currentStatus;
    });

    function showTab(status) {
        currentStatus = status;
        tabButtons.forEach(function (button) {
            var active = button.dataset.status === status;
            button.classList.toggle('active', active);
            button.setAttribute('aria-pressed', active ? 'true' : 'false');
        });

        // Keep ?status= in the address so a refresh or a shared link opens the same tab.
        var url = new URL(location.href);
        if (status) {
            url.searchParams.set('status', status);
        } else {
            url.searchParams.delete('status');
        }
        history.replaceState(null, '', url);
    }

    // ----- Cards and tab counts -----
    function updateCounts(products) {
        var counts = {
            total: products.length,
            InStock: 0,
            LowStock: 0,
            OutOfStock: 0
            // The Categories card comes from the Categories table (rendered by the page),
            // and deleting a product never changes it.
        };
        products.forEach(function (p) { counts[p.status]++; });

        document.querySelectorAll('[data-count]').forEach(function (element) {
            if (element.dataset.count in counts) {
                element.textContent = counts[element.dataset.count];
            }
        });
    }

    // ----- The table -----
    showTab(currentStatus);

    // A failed load is shown by the xhr handler below, not by DataTables' own alert().
    DataTable.ext.errMode = 'none';

    var table = new DataTable('#product-table', {
        ajax: '/api/product',
        order: [[0, 'asc']],
        pageLength: 10,
        autoWidth: false,
        columns: [
            // Search on the name AND the SKU; show the full product cell.
            { data: 'name', width: '20%', render: function (data, type, row) { return type === 'display' ? productCell(row) : data + ' ' + (row.sku || ''); } },
            { data: 'category', width: '12%', render: textColumn, className: 'muted-cell' },
            // Sort by quantity; show units, minimum and the bar.
            { data: 'quantity', width: '18%', render: function (data, type, row) { return type === 'display' ? stockCell(row) : data; } },
            // Sort by the number; show "$2.99/kg".
            { data: 'price', width: '12%', className: 'price', render: function (data, type, row) { return type === 'display' ? escapeHtml(row.priceText) : data; } },
            { data: 'supplier', width: '14%', render: textColumn, className: 'muted-cell' },
            { data: 'statusLabel', width: '12%', render: function (data, type) { return type === 'display' ? '<span class="chip">' + escapeHtml(data) + '</span>' : data; } },
            { data: null, width: '12%', orderable: false, searchable: false, className: 'action-cell', render: function (data, type, row) { return actionCell(row); } }
        ],
        // The row's status class colours its tile, bar and chip (see site.css).
        createdRow: function (tr, row) {
            tr.classList.add(row.statusCss);
        },
        // Hide DataTables' own search box and page-size menu: the design has its own search.
        layout: {
            topStart: null,
            topEnd: null,
            bottomStart: 'info',
            bottomEnd: { paging: { firstLast: false } }
        },
        language: {
            info: t('Showing _START_–_END_ of _TOTAL_ products'),
            infoEmpty: t('Showing 0 products'),
            infoFiltered: t('(filtered from _MAX_)'),
            emptyTable: t('No products yet.'),
            zeroRecords: t('No products match this filter.'),
            loadingRecords: t('Loading products…'),
            paginate: { previous: t('Previous'), next: t('Next') },
            aria: { paginate: { previous: t('Previous page'), next: t('Next page') } }
        }
    });

    // Every (re)load from the API refreshes the cards and tab counts.
    table.on('xhr', function (e, settings, json, xhr) {
        if (json && json.data) {
            updateCounts(json.data);
            return;
        }

        // Signed out in the meantime: sign in and come back here.
        if (xhr && xhr.status === 401) {
            location.href = '/Account/Login?ReturnUrl=' + encodeURIComponent(location.pathname + location.search);
            return;
        }

        var message = t('Could not load the products. Please try again.');
        toastr.error(message);
        var loadingCell = document.querySelector('#product-table tbody td.dt-empty');
        if (loadingCell) {
            loadingCell.textContent = message;
        }
    });

    // ----- Export -----
    // The file holds what the table shows: same tab, search and sort. The server
    // applies them the same way (Exports/ProductTableFilter.cs).
    var exportLink = document.getElementById('export-link');
    var sortKeys = ['name', 'category', 'quantity', 'price', 'supplier', 'status']; // by column index

    function updateExportLink() {
        var params = new URLSearchParams();
        if (currentStatus) {
            params.set('status', currentStatus);
        }
        if (table.search()) {
            params.set('search', table.search());
        }
        var order = table.order()[0];
        if (order && sortKeys[order[0]]) {
            params.set('sort', sortKeys[order[0]]);
            params.set('dir', order[1] === 'desc' ? 'desc' : 'asc');
        }
        var query = params.toString();
        exportLink.href = '/api/product/export' + (query ? '?' + query : '');
    }

    table.on('draw', updateExportLink);

    document.getElementById('product-search').addEventListener('input', function (event) {
        table.search(event.target.value).draw();
    });

    tabButtons.forEach(function (button) {
        button.addEventListener('click', function () {
            showTab(button.dataset.status);
            table.draw();
        });
    });

    // ----- Delete -----
    document.getElementById('product-table').addEventListener('click', function (event) {
        var button = event.target.closest('.js-delete');
        if (!button) {
            return;
        }

        // dataset.name is the decoded text, and confirmDialog shows it as text.
        window.confirmDialog({
            title: t('Delete product?'),
            message: t('"{0}" will be removed from the inventory. This can\'t be undone. Its stock history stays.', button.dataset.name),
            button: t('Delete')
        }).then(function (ok) {
            if (!ok) {
                return;
            }

            $.ajax({ url: '/api/product/' + button.dataset.id, type: 'DELETE' })
                .done(function (response) {
                    toastr.success(response.message);
                })
                .fail(function (xhr) {
                    var message = xhr.responseJSON && xhr.responseJSON.message;
                    toastr.error(message || t('Could not delete the product. Please try again.'));
                })
                .always(function () {
                    // false = stay on the current page of the table.
                    table.ajax.reload(null, false);
                });
        });
    });
})();
