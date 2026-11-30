// Formularios con data-proteger: Enter no envía el formulario y se avisa al salir con cambios sin guardar.
(function ($) {
    var MENSAJE = 'Tienes cambios sin guardar, ¿deseas salir?';
    var sucio = false;

    window.FormularioProtegido = {
        marcar: function () { sucio = true; },
        limpiar: function () { sucio = false; }
    };

    $(function () {
        var $formularios = $('form[data-proteger]');
        if (!$formularios.length) return;

        $formularios.on('input change', ':input', function (e) {
            if (e.originalEvent && e.originalEvent.isTrusted !== false) sucio = true;
        });
        $formularios.on('click', 'button:not([type=submit]), a[href^="javascript:"], a[href="#"]', function () {
            sucio = true;
        });

        $formularios.on('keydown', 'input, select', function (e) {
            if (e.key !== 'Enter' || e.isDefaultPrevented() || $(this).is('[data-enter-propio]')) return;
            if (this.type === 'submit' || this.type === 'button') return;
            e.preventDefault();
        });

        $formularios.each(function () {
            var form = this;
            var enviarNativo = HTMLFormElement.prototype.submit;
            form.submit = function () {
                sucio = false;
                enviarNativo.call(form);
            };
        });
        document.addEventListener('submit', function (e) {
            if (!e.defaultPrevented && $(e.target).is('form[data-proteger]')) sucio = false;
        });

        window.addEventListener('beforeunload', function (e) {
            if (!sucio) return;
            e.preventDefault();
            e.returnValue = MENSAJE;
            return MENSAJE;
        });

        $(document).on('click', 'a[href]', function (e) {
            if (!sucio || e.isDefaultPrevented() || e.ctrlKey || e.metaKey || e.shiftKey) return;
            var enlace = this;
            var href = enlace.getAttribute('href') || '';
            if (href === '' || href.charAt(0) === '#' || /^javascript:/i.test(href) ||
                enlace.target === '_blank' || enlace.hasAttribute('data-bs-toggle')) return;

            e.preventDefault();
            var salir = function () {
                sucio = false;
                window.location.href = enlace.href;
            };
            if (window.Swal) {
                Swal.fire({
                    title: 'Cambios sin guardar',
                    text: MENSAJE,
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonText: 'Sí, salir',
                    cancelButtonText: 'Quedarme',
                    confirmButtonColor: '#dc3545',
                    cancelButtonColor: '#6c757d',
                    reverseButtons: true
                }).then(function (r) { if (r.isConfirmed) salir(); });
            } else if (window.confirm(MENSAJE)) {
                salir();
            }
        });
    });
})(jQuery);
