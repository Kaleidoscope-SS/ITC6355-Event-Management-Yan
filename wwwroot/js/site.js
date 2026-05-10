// Minimal vanilla JS helpers used across the app.

(function () {
    'use strict';

    // Auto-dismiss the status banner after 4 seconds.
    document.addEventListener('DOMContentLoaded', function () {
        var banner = document.querySelector('.alert-info');
        if (banner) {
            setTimeout(function () {
                banner.classList.remove('show');
                setTimeout(function () { banner.remove(); }, 300);
            }, 4000);
        }
    });
})();
