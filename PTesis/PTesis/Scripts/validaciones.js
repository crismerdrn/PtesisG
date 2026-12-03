// Validaciones de entrada comunes: teléfono solo números; NIT y CI números con complemento; nombres solo letras; números sin "e" ni signos.
(function ($) {
    var FILTROS = {
        numeros: /[^0-9]/g,
        letras: /[^a-zA-ZáéíóúÁÉÍÓÚüÜñÑ\s'.-]/g,
        documento: /[^0-9A-Za-z -]/g
    };
    var AUTOMATICOS = [
        { selector: 'input[name="Telefono"], input[name="telefono"]', solo: 'numeros', max: 15 },
        { selector: 'input[name="NIT"]', solo: 'documento', max: 26 },
        { selector: 'input[name="CI"]', solo: 'documento', max: 18 }
    ];

    $(function () {
        AUTOMATICOS.forEach(function (a) {
            $(a.selector).each(function () {
                if (!this.hasAttribute('data-solo')) this.setAttribute('data-solo', a.solo);
                this.setAttribute('maxlength', a.max);
                if (a.solo === 'numeros') this.setAttribute('inputmode', 'numeric');
            });
        });
        $('input[type="date"][data-no-futuro]').attr('max', new Date().toISOString().split('T')[0]);
    });

    $(document).on('input', 'input[data-solo], textarea[data-solo]', function () {
        var filtro = FILTROS[this.getAttribute('data-solo')];
        if (!filtro) return;
        var valor = this.value;
        var limpio = valor.replace(filtro, '');
        if (limpio === valor) return;
        var pos = Math.max(0, (this.selectionStart || 0) - (valor.length - limpio.length));
        this.value = limpio;
        try { this.setSelectionRange(pos, pos); } catch (e) { }
    });

    $(document).on('keydown', 'input[type="number"]', function (e) {
        if (e.key === 'e' || e.key === 'E' || e.key === '+') {
            e.preventDefault();
            return;
        }
        if (e.key === '-') {
            var min = parseFloat(this.getAttribute('min'));
            if (isNaN(min) || min >= 0) e.preventDefault();
        }
    });

    $(document).on('blur', 'input[type="text"], input[type="email"], input[type="tel"], input:not([type]), textarea', function () {
        var recortado = $.trim(this.value);
        if (recortado !== this.value) this.value = recortado;
    });
})(jQuery);
