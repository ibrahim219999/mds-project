// Behaviour for the Access and Collaboration pages: confirm prompts, double-submit protection,
// the comment character counter and the print button.
(function () {
    'use strict';

    document.querySelectorAll('form[data-collab-form]').forEach(function (form) {
        form.addEventListener('submit', function (event) {
            var message = form.getAttribute('data-confirm');
            if (message && !window.confirm(message)) {
                event.preventDefault();
                return;
            }

            if (form.dataset.submitted === 'true') {
                event.preventDefault();
                return;
            }

            form.dataset.submitted = 'true';

            // Other handlers (client-side validation) may cancel the submit; only lock the form if it goes ahead.
            setTimeout(function () {
                if (event.defaultPrevented) {
                    form.dataset.submitted = 'false';
                    return;
                }

                form.querySelectorAll('button[type="submit"]').forEach(function (button) {
                    button.disabled = true;
                });
            }, 0);
        });
    });

    document.querySelectorAll('textarea[data-char-counter]').forEach(function (textarea) {
        var counter = document.querySelector(textarea.getAttribute('data-char-counter'));
        if (!counter) {
            return;
        }

        var update = function () {
            counter.textContent = textarea.value.length + ' / ' + textarea.maxLength;
        };
        textarea.addEventListener('input', update);
        update();
    });

    document.querySelectorAll('[data-print]').forEach(function (button) {
        button.addEventListener('click', function () {
            window.print();
        });
    });
})();
