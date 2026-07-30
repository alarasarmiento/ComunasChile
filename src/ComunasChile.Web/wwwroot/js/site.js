// Comunas de Chile - site.js
(function () {
    'use strict';

    // Buscador simple para la tabla de comunas.
    var input = document.querySelector('[data-search]');
    if (input) {
        var target = document.querySelector(input.getAttribute('data-search'));
        input.addEventListener('input', function () {
            var q = input.value.trim().toLowerCase();
            target.querySelectorAll('tbody tr').forEach(function (tr) {
                var text = (tr.textContent || '').toLowerCase();
                tr.style.display = text.indexOf(q) === -1 ? 'none' : '';
            });
        });
    }

    // Cierra alerts al hacer click en la X.
    document.querySelectorAll('[data-close]').forEach(function (b) {
        b.addEventListener('click', function () {
            var a = b.closest('.alert'); if (a) a.remove();
        });
    });
})();
