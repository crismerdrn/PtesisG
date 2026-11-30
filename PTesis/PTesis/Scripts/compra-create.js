console.log("--> INICIANDO SCRIPT DE COMPRA <--");

let detalles = [];
let filtroTipo = 'TODOS';
let resultadosActuales = [];

$(document).ready(function () {
    console.log("Script cargado sin errores de sintaxis.");

    if (!$('#FechaCompra').val()) {
        $('#FechaCompra').val(new Date().toISOString().split('T')[0]);
    }

    // Quitar borde rojo y advertencia al seleccionar proveedor
    $('#ProveedorSelect').on('change', function () {
        if ($(this).val()) {
            $(this).removeClass('is-invalid'); $(this).siblings('.invalid-feedback, .text-danger').hide();
        }
        actualizarTipoProveedor();
    });
    actualizarTipoProveedor();

    // Filtro de tipo
    $('.dropdown-item[data-tipo]').click(function (e) {
        e.preventDefault();
        filtroTipo = $(this).data('tipo'); $('#btnFiltroTipo').html('<i class="fas fa-filter"></i> ' + $(this).text()); $(this).closest('.dropdown-menu').find('.dropdown-item').removeClass('active');
        $(this).addClass('active'); $('#buscadorItem').focus();
    });

    // Evento de búsqueda
    // Enter en el buscador agrega el primer resultado
    $('#buscadorItem').on('keydown', function (e) {
        if (e.key !== 'Enter') return;
        e.preventDefault();
        if ($('#resultadosBusqueda').is(':visible') && resultadosActuales.length) {
            seleccionarResultado(0);
        }
    });

    $('#buscadorItem').on('input', function () {
        const termino = $(this).val().trim();
        if (termino.length >= 2) {
            buscarItems(termino);
        } else {
            $('#resultadosBusqueda').hide().empty();
        }
    });

    $(document).on('click', function (e) {
        if (!$(e.target).closest('#buscadorItem, #resultadosBusqueda').length) {
            $('#resultadosBusqueda').hide();
        }
    });
});

let busquedaActual = 0;

function buscarItems(termino) {
    const busqueda = ++busquedaActual;
    $.post(COMPRA_CONFIG.urlBuscarProductos, { term: termino }, function (productos) {
        $.post(COMPRA_CONFIG.urlBuscarInsumos, { term: termino }, function (insumos) {
            if (busqueda !== busquedaActual) return;
            let resultados = [];

            if (filtroTipo === 'TODOS' || filtroTipo === 'PRODUCTO') {
                resultados = resultados.concat(productos || []);
            }
            if (filtroTipo === 'TODOS' || filtroTipo === 'INSUMO') {
                resultados = resultados.concat(insumos || []);
            }

            mostrarResultados(resultados);
        });
    });
}

function mostrarResultados(items) {
    resultadosActuales = items || [];
    const $contenedor = $('#resultadosBusqueda');
    $contenedor.empty();

    if (resultadosActuales.length === 0) {
        $contenedor.append('<div class="list-group-item text-muted p-2"><i class="fas fa-search me-2"></i>No se encontraron resultados</div>');
    } else {
        resultadosActuales.forEach(function (item, index) {
            const badgeColor = item.tipo === 'PRODUCTO' ? 'bg-info' : 'bg-warning text-dark';

            $contenedor.append(`
                <a href="javascript:void(0)" class="list-group-item list-group-item-action p-2" onclick="seleccionarResultado(${index})">
                    <div class="d-flex justify-content-between align-items-center">
                        <div>
                            <span class="badge ${badgeColor} me-2">${item.tipo}</span>
                            <strong>${item.nombre}</strong>
                        </div>
                        <div class="text-end">
                            <small class="text-muted">${item.medida}</small>
                        </div>
                    </div>
                    <small class="text-muted d-block mt-1">${item.descripcion || 'Sin descripción'}</small>
                </a>
            `);
        });
    }

    $contenedor.show();
}

function seleccionarResultado(index) {
    const item = resultadosActuales[index];
    if (!item) return;

    const existe = detalles.some(d => d.IdItemSeleccionado === item.id && d.TipoItem === item.tipo);
    if (existe) {
        mostrarError('Este ítem ya está agregado a la compra.');
        return;
    }

    $('#sinDetalles').hide();

    const detalle = {
        IdItemSeleccionado: item.id,
        TipoItem: item.tipo,
        nombre: item.nombre,
        descripcion: item.descripcion,
        medida: item.medida,
        abreviatura: item.abreviatura,
        IdPresentacion: null,
        cantidad: 1,
        precioUnitario: item.tipo === 'PRODUCTO' ? (item.precio || 0) : 0,
        subtotal: item.tipo === 'PRODUCTO' ? (item.precio || 0) : 0
    };

    detalles.push(detalle);
    agregarFilaDetalle(detalle, detalles.length - 1);
    actualizarTotal();

    $('#buscadorItem').val('');
    $('#resultadosBusqueda').hide().empty();
}

function agregarFilaDetalle(detalle, index) {
    const filaId = 'filaDetalle_' + index;
    const fila = `
        <tr id="${filaId}">
            <td>
                <strong>${detalle.nombre}</strong>
                <span class="badge ${detalle.TipoItem === 'PRODUCTO' ? 'bg-info' : 'bg-warning text-dark'} ms-1">${detalle.TipoItem}</span>
                <br />
                <small class="text-muted">${detalle.descripcion || 'Sin descripción'}</small>
            </td>
            <td>
                <input type="number" class="form-control form-control-sm cantidad sin-spinners"
                       min="0.0001" step="any" value="${detalle.cantidad}"
                       oninput="actualizarSubtotal(indiceDeFila(this))" onchange="actualizarSubtotal(indiceDeFila(this))">
            </td>
            <td>
                <input type="number" class="form-control form-control-sm precio sin-spinners"
                       min="0" step="0.01" value="${parseFloat(detalle.precioUnitario).toFixed(2)}"
                       oninput="actualizarSubtotal(indiceDeFila(this))" onchange="actualizarSubtotal(indiceDeFila(this))">
            </td>
            <td class="subtotal text-end fw-bold">
                Bs. <span class="subtotal-valor">${(parseFloat(detalle.subtotal) || 0).toFixed(2)}</span>
            </td>
            <td>
                <span class="badge bg-light text-dark">${detalle.medida}</span>
                <div class="presentacion-wrap"></div>
            </td>
            <td class="text-center">
                <button type="button" class="btn btn-danger btn-sm" onclick="solicitarEliminacionDetalle(indiceDeFila(this))">
                    <i class="fas fa-trash"></i>
                </button>
            </td>
        </tr>
    `;

    $('#cuerpoDetalles').append(fila);

    if (detalle.TipoItem === 'INSUMO') {
        if (detalle.presentaciones) {
            mostrarPresentaciones(detalle);
        } else {
            cargarPresentaciones(detalle);
        }
    }
}

// Vuelve a dibujar todas las filas para que índice, fila y datos siempre coincidan.
function renderizarDetalles() {
    $('#cuerpoDetalles tr:not(#sinDetalles)').remove();
    detalles.forEach((detalle, index) => agregarFilaDetalle(detalle, index));
    $('#sinDetalles').toggle(detalles.length === 0);
    actualizarTotal();
}

// Presentaciones de compra del insumo (ej. Quintal = 46 kg). La cantidad y el precio se ingresan
// por presentación; el servidor convierte a la unidad del insumo para el stock.
function cargarPresentaciones(detalle) {
    if (!COMPRA_CONFIG.urlObtenerPresentaciones) return;

    $.post(COMPRA_CONFIG.urlObtenerPresentaciones, { idInsumo: detalle.IdItemSeleccionado, idPresentacionActual: detalle.IdPresentacion || null }, function (lista) {
        detalle.presentaciones = lista || [];
        mostrarPresentaciones(detalle);
    });
}

function mostrarPresentaciones(detalle) {
    const index = detalles.indexOf(detalle);
    if (index < 0 || detalle.presentaciones.length === 0) return;

    const abrev = escaparHtml(detalle.abreviatura || '');
    let opciones = `<option value="">${abrev || escaparHtml(detalle.medida)}</option>`;
    detalle.presentaciones.forEach(function (p) {
        const sel = String(p.id) === String(detalle.IdPresentacion) ? 'selected' : '';
        opciones += `<option value="${parseInt(p.id, 10)}" ${sel}>${escaparHtml(p.nombre)} (${parseFloat(p.factor)} ${abrev})</option>`;
    });

    const $wrap = $('#filaDetalle_' + index + ' .presentacion-wrap');
    $wrap.html(`
        <select class="form-select form-select-sm mt-1 presentacion" onchange="cambiarPresentacion(this)">${opciones}</select>
        <small class="text-muted equivalencia"></small>
    `);
    actualizarEquivalencia(index);
}

function escaparHtml(texto) {
    return $('<div>').text(texto == null ? '' : String(texto)).html();
}

function indiceDeFila(elemento) {
    return parseInt($(elemento).closest('tr').attr('id').replace('filaDetalle_', ''), 10);
}

function cambiarPresentacion(select) {
    const index = indiceDeFila(select);
    detalles[index].IdPresentacion = select.value ? parseInt(select.value, 10) : null;
    actualizarEquivalencia(index);
}

function actualizarEquivalencia(index) {
    const detalle = detalles[index];
    const $eq = $('#filaDetalle_' + index + ' .equivalencia');
    const p = (detalle.presentaciones || []).find(x => String(x.id) === String(detalle.IdPresentacion));
    if (!p) {
        $eq.text('');
        return;
    }
    const cantidad = parseFloat(detalle.cantidad) || 0;
    const total = cantidad * parseFloat(p.factor);
    let texto = '= ' + parseFloat(total.toFixed(4)) + ' ' + detalle.abreviatura + ' de ' + detalle.nombre;
    if (p.componentes) {
        // "2 Ala, 2 Pierna" por presentación -> se multiplica por la cantidad comprada.
        const extras = p.componentes.split(', ').map(function (c) {
            const partes = c.split(' ');
            const factor = parseFloat(partes.shift()) || 0;
            return parseFloat((factor * cantidad).toFixed(4)) + ' ' + partes.join(' ');
        });
        texto += ' + ' + extras.join(', ');
    }
    $eq.text(texto + ' al stock');
}

function actualizarSubtotal(index) {
    const cantidad = parseFloat($('#filaDetalle_' + index + ' .cantidad').val()) || 0;
    const precio = parseFloat($('#filaDetalle_' + index + ' .precio').val()) || 0;
    const subtotal = cantidad * precio;

    detalles[index].cantidad = cantidad;
    detalles[index].precioUnitario = precio;
    detalles[index].subtotal = subtotal;

    $('#filaDetalle_' + index + ' .subtotal-valor').text(subtotal.toFixed(2));
    actualizarEquivalencia(index);
    actualizarTotal();
}

function solicitarEliminacionDetalle(index) {
    const item = detalles[index];
    const nombre = item ? item.nombre : 'este ítem';

    confirmarEliminacion(nombre, function () {
        detalles.splice(index, 1);
        renderizarDetalles();
    });
}

// Lo que se envía es exactamente lo que el usuario ve en cada fila (cantidad, precio y presentación).
function sincronizarDetallesConFilas() {
    detalles.forEach(function (detalle, index) {
        const $fila = $('#filaDetalle_' + index);
        if (!$fila.length) return;
        const cantidad = parseFloat($fila.find('.cantidad').val()) || 0;
        const precio = parseFloat($fila.find('.precio').val()) || 0;
        const $presentacion = $fila.find('.presentacion');
        detalle.cantidad = cantidad;
        detalle.precioUnitario = precio;
        detalle.subtotal = cantidad * precio;
        if ($presentacion.length) {
            detalle.IdPresentacion = $presentacion.val() ? parseInt($presentacion.val(), 10) : null;
        }
    });
    actualizarTotal();
}

function actualizarTotal() {
    const total = detalles.reduce((sum, d) => sum + d.subtotal, 0);
    $('#totalCompra').text('Bs. ' + total.toFixed(2));
    $('#MontoTotal').val(total.toFixed(2));
}

function limpiarFormulario() {
    Swal.fire({
        title: '¿Cancelar compra?',
        text: 'Se perderán todos los datos ingresados en el formulario.',
        icon: 'question',
        showCancelButton: true,
        confirmButtonText: 'Sí, cancelar',
        cancelButtonText: 'No, continuar',
        confirmButtonColor: '#dc3545',
        cancelButtonColor: '#6c757d',
        reverseButtons: true
    }).then((result) => {
        if (result.isConfirmed) {
            detalles = [];
            $('#cuerpoDetalles tr:not(#sinDetalles)').remove();
            $('#sinDetalles').show();
            $('#totalCompra').text('Bs. 0.00');
            $('#MontoTotal').val('0.00');
            $('#formCompra')[0].reset();
            $('#FechaCompra').val(new Date().toISOString().split('T')[0]);
            $('#IdPolleria').val(COMPRA_CONFIG.idPolleria);
            $('#ProveedorSelect').removeClass('is-invalid');
            $('#ProveedorSelect').siblings('.invalid-feedback, .text-danger').hide();
        }
    });
}

// Empresa: factura habilitada y la compra queda PENDIENTE hasta confirmar la recepción.
// Persona: sin factura y el stock se suma al guardar.
function proveedorEsEmpresa() {
    const id = parseInt($('#ProveedorSelect').val(), 10);
    const empresas = (typeof COMPRA_CONFIG !== 'undefined' && COMPRA_CONFIG.proveedoresEmpresa) || [];
    return !isNaN(id) && empresas.indexOf(id) !== -1;
}

function estadoSegunProveedor() {
    if (!$('#ProveedorSelect').val()) return '';
    return proveedorEsEmpresa() ? 'PENDIENTE' : 'COMPLETADA';
}

function actualizarTipoProveedor() {
    const $referencia = $('#Referencia');
    const hayProveedor = !!$('#ProveedorSelect').val();
    const esEmpresa = proveedorEsEmpresa();
    $referencia.prop('disabled', !esEmpresa);
    if (!esEmpresa) $referencia.val('');
    $referencia.attr('placeholder', esEmpresa ? 'N° Factura / Nota' : 'Solo para proveedor empresa');

    const $estado = $('#EstadoInfo');
    if (!hayProveedor) {
        $estado.val('Seleccione un proveedor');
    } else if (esEmpresa) {
        $estado.val('PENDIENTE - se confirma al recibir');
    } else {
        $estado.val('COMPLETADA - suma stock al guardar');
    }
}

// Envío del formulario
$('#formCompra').submit(function (e) {
    e.preventDefault();
    const form = this;

    // VALIDACIÓN DE PROVEEDOR: Solo texto rojo y borde de error, sin SweetAlert
    const $proveedor = $('#ProveedorSelect');
    if (!$proveedor.val()) {
        $proveedor.addClass('is-invalid').focus(); $proveedor.siblings('.invalid-feedback, .text-danger').show();
        return false;
    } else {
        $proveedor.removeClass('is-invalid');
    }

    const idPolleria = parseInt($('#IdPolleria').val(), 10) || 0;
    if (idPolleria === 0) {
        mostrarError('Error: No se ha configurado la pollería de almacenamiento');
        return false;
    }

    if (detalles.length === 0) {
        mostrarError('Debe agregar al menos un ítem a la compra');
        return false;
    }

    let errores = [];
    detalles.forEach((detalle, index) => {
        if (detalle.cantidad <= 0) {
            errores.push('• Ítem ' + (index + 1) + ' (' + detalle.nombre + '): Cantidad mayor a 0.');
        }
        if (!(detalle.precioUnitario > 0)) {
            errores.push('• Ítem ' + (index + 1) + ' (' + detalle.nombre + '): El precio debe ser mayor a 0.');
        }
    });

    if (errores.length > 0) {
        Swal.fire({
            icon: 'warning',
            title: 'Verifique los valores',
            html: '<div class="text-start">' + errores.join('<br>') + '</div>',
            confirmButtonColor: '#ffc107'
        });
        return false;
    }

    const estado = estadoSegunProveedor();
    const total = $('#MontoTotal').val();

    Swal.fire({
        title: '¿Confirmar registro de compra?',
        html: `
            <div class="text-start small">
                <p class="mb-1"><strong>Estado:</strong> ${estado}</p>
                <p class="mb-1"><strong>Monto Total:</strong> Bs. ${total}</p>
                <p class="mb-0 text-muted">${estado === 'COMPLETADA' ? '⚠️ Se aumentará el inventario en almacén automáticamente.' : 'ℹ️ El stock se sumará cuando un Administrador o Supervisor confirme la recepción.'}</p>
            </div>
        `,
        icon: 'question',
        showCancelButton: true,
        confirmButtonText: 'Sí, registrar',
        cancelButtonText: 'Revisar',
        confirmButtonColor: '#198754',
        cancelButtonColor: '#6c757d',
        reverseButtons: true
    }).then((result) => {
        if (result.isConfirmed) {
            sincronizarDetallesConFilas();
            const detallesParaEnviar = detalles.map(d => ({
                IdItemSeleccionado: d.IdItemSeleccionado,
                TipoItem: d.TipoItem,
                IdPresentacion: d.IdPresentacion || null,
                cantidad: d.cantidad,
                precioUnitario: d.precioUnitario,
                subtotal: d.subtotal
            }));

            $('#detallesJson').val(JSON.stringify(detallesParaEnviar));
            form.submit();
        }
    });
});