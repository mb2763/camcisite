var _input;
window.AssignGotFocus = function () {

    [...document.querySelectorAll('.focus-value')].forEach(__input => {
        __input.addEventListener("focus", function (event) {
            setTimeout(function () { __input.select(); }, 0);
        });
    });
}

 function selectAll(inputId) {
    var myInput = document.querySelector("#" + inputId + " input");
    if (myInput.select)
        myInput.select();
}
function txtDblSelectAll(inputId) {
    var myInput = document.querySelector("#" + inputId + " input");
    if (myInput.select)
        myInput.select();
}
function txtSelectAll(inputId) {
    var myInput = document.querySelector("#" + inputId + " input");
    if (myInput.select)
        myInput.select();
}
function startBarcodeReader() {
    console.log('Start1');
}
function printKontrolRaporu() {
    var printArea = document.getElementById('kr-print-area');
    if (!printArea) { console.warn('Print area not found'); return; }

    // Input degerlerini text olarak al
    var clone = printArea.cloneNode(true);
    clone.querySelectorAll('input, textarea, select').forEach(function (el) {
        var val = el.value || '';
        var span = document.createElement('span');
        span.style.cssText = 'font-size:inherit;font-weight:inherit;color:#000;';
        span.textContent = val;
        el.parentNode.replaceChild(span, el);
    });

    var printStyles =
        'body { margin:10mm; font-family:Arial,sans-serif; }'
        + '.kr-t { width:100%; border-collapse:collapse; font-size:11pt; }'
        + '.kr-t td, .kr-t th { border:1px solid #333; padding:4px 6px; vertical-align:middle; }'
        + '.kr-logo { background:#c00; color:#fff; font-weight:900; font-size:14pt; padding:4px 20px; display:inline-block; letter-spacing:2px; -webkit-print-color-adjust:exact; print-color-adjust:exact; }'
        + '.kr-co { font-size:8pt; color:#555; margin-top:2px; }'
        + '.kr-l { font-weight:600; font-size:9pt; color:#333; font-style:italic; }'
        + '.kr-l small { color:#888; font-weight:400; }'
        + '.kr-v { padding:3px 5px; font-size:10pt; }'
        + '.kr-ct thead th { background:#f0f0f0; color:#c00; font-size:9pt; text-align:center; padding:4px; font-weight:700; -webkit-print-color-adjust:exact; print-color-adjust:exact; }'
        + '.kr-ct thead th small { color:#555; font-weight:400; }'
        + '.kr-ct tbody td { padding:4px; font-size:10pt; }'
        + '.kr-exp { border:1px solid #333; border-top:none; padding:8px 12px 10px; }'
        + '.kr-ml { display:flex; align-items:center; gap:10px; padding:5px 0; border-bottom:1px solid #ddd; font-size:10pt; }'
        + '.kr-ml:last-child { border-bottom:none; }'
        + '.d-flex { display:flex; } .gap-1 { gap:4px; } .mb-1 { margin-bottom:4px; }'
        + '.text-center { text-align:center; } .fw-bold { font-weight:700; } .text-muted { color:#888; }'
        + '@page { size:A4 portrait; margin:0; padding:10mm; }';

    var html = '<!DOCTYPE html><html><head><meta charset="utf-8"/>'
        + '<title>Kontrol Raporu</title>'
        + '<style>' + printStyles + '</style>'
        + '</head><body onload="document.title=\' \';">'
        + clone.innerHTML
        + '</body></html>';

    // Gizli iframe olustur
    var oldFrame = document.getElementById('kr-print-frame');
    if (oldFrame) oldFrame.remove();

    var iframe = document.createElement('iframe');
    iframe.id = 'kr-print-frame';
    iframe.style.cssText = 'position:fixed;right:0;bottom:0;width:0;height:0;border:none;';
    document.body.appendChild(iframe);

    var doc = iframe.contentWindow.document;
    doc.open();
    doc.write(html);
    doc.close();

    iframe.onload = function () {
        setTimeout(function () {
            try {
                iframe.contentWindow.focus();
                iframe.contentWindow.print();
            } catch (e) {
                console.warn('Print error:', e);
            }
        }, 400);
    };
}

function printCamSiparisFisi(printAreaId) {
    var printArea = document.getElementById(printAreaId);
    if (!printArea) { console.warn('Cam siparis print area not found:', printAreaId); return; }

    var clone = printArea.cloneNode(true);
    // Print area orijinalde display:none ile gizli; clone'un goruntuyu kaybetmemesi icin acik et.
    clone.style.display = 'block';
    clone.style.visibility = 'visible';
    clone.removeAttribute('hidden');
    clone.querySelectorAll('input, textarea, select').forEach(function (el) {
        var val = el.value || '';
        var span = document.createElement('span');
        span.style.cssText = 'font-size:inherit;font-weight:inherit;color:#000;';
        if (el.type === 'checkbox') {
            span.textContent = el.checked ? 'Ø' : '';
        } else {
            span.textContent = val;
        }
        el.parentNode.replaceChild(span, el);
    });

    var printStyles =
        'body { margin:0; font-family:Arial,sans-serif; color:#000; }'
        + '.cs-fis-page { width:210mm; min-height:297mm; margin:0 auto; padding:8mm 10mm; font-size:9pt; box-sizing:border-box; display:block !important; }'
        + '.cs-fis-header { text-align:center; margin-bottom:5mm; padding-bottom:3mm; position:relative; min-height:25mm; }'
        + '.cs-fis-logo { position:absolute; left:0; top:0; width:22mm; height:auto; object-fit:contain; }'
        + '.cs-fis-sirket { font-size:14pt; font-weight:bold; letter-spacing:.5px; line-height:1.25; }'
        + '.cs-fis-adres { font-size:9.5pt; color:#222; margin-top:1mm; line-height:1.3; }'
        + '.cs-fis-title { font-size:13pt; font-weight:bold; color:#1565c0; text-decoration:underline; margin-top:4mm; }'
        + '.cs-fis-info-box { border:1px solid #555; border-radius:14px; padding:3mm 5mm; margin-bottom:5mm; }'
        + '.cs-fis-info-tbl { width:100%; border-collapse:collapse; }'
        + '.cs-fis-info-tbl td { padding:1.2mm 2mm; vertical-align:top; }'
        + '.cs-fis-lbl { font-weight:bold; color:#c62828; width:28mm; font-size:9pt; }'
        + '.cs-fis-val { font-size:9.5pt; color:#000; }'
        + '.cs-fis-tbl { width:100%; border-collapse:collapse; margin-bottom:4mm; font-size:8pt; }'
        + '.cs-fis-tbl th { background:#f5f7fa; border:1px solid #555; padding:1.5mm 1mm; text-align:center; font-weight:bold; font-size:8pt; color:#c62828; -webkit-print-color-adjust:exact; print-color-adjust:exact; }'
        + '.cs-fis-tbl td { border:1px solid #bbb; padding:1.2mm 1.5mm; }'
        + '.cs-fis-tbl tbody tr:nth-child(even) td { background:#fafbfc; -webkit-print-color-adjust:exact; print-color-adjust:exact; }'
        + '.cs-col-stk { width:18mm; } .cs-col-ad { width:42mm; text-align:left !important; }'
        + '.cs-col-olcu { width:10mm; } .cs-col-num { width:10mm; } .cs-col-alan { width:13mm; } .cs-col-para { width:14mm; }'
        + '.cs-fis-toplam td { background:#f5f7fa !important; font-weight:bold; border-top:1.5px solid #333 !important; padding-top:2mm !important; color:#c62828; -webkit-print-color-adjust:exact; print-color-adjust:exact; }'
        + '.cs-fis-imza { display:flex; gap:20mm; justify-content:space-around; margin-top:18mm; }'
        + '.cs-fis-imza-box { text-align:center; min-width:55mm; }'
        + '.cs-fis-imza-line { border-bottom:1px solid #333; margin-bottom:2mm; height:14mm; }'
        + '.cs-fis-imza-lbl { font-size:8.5pt; color:#444; }'
        + '.text-end { text-align:right; } .text-center { text-align:center; }'
        + '@page { size:A4 portrait; margin:0; }';

    var html = '<!DOCTYPE html><html><head><meta charset="utf-8"/>'
        + '<title>Cam Sipariş Fişi</title>'
        + '<style>' + printStyles + '</style>'
        + '</head><body onload="setTimeout(function(){window.print();},300);">'
        + clone.outerHTML
        + '</body></html>';

    var oldFrame = document.getElementById('cs-print-frame');
    if (oldFrame) oldFrame.remove();

    var iframe = document.createElement('iframe');
    iframe.id = 'cs-print-frame';
    iframe.style.cssText = 'position:fixed;right:0;bottom:0;width:0;height:0;border:none;';
    document.body.appendChild(iframe);

    var doc = iframe.contentWindow.document;
    doc.open();
    doc.write(html);
    doc.close();
}

function onBarcodeReaded(barcode) {
    const input = document.getElementById("txtBarcode");
    if (!input) return;
    // 1. Değeri yaz
    input.value = barcode;
    const event = new CustomEvent('barkod', {
        bubbles: true,
        detail: barcode
    });
    document.getElementById('txtBarcode').dispatchEvent(event);


}

// === FORM NAVIGATION: Sipariş popup gibi alanlarda focus → tüm metni seç,
// Enter → bir sonraki tab elementine geç. Kapsam: .cs-popup-overlay ve [data-form-nav].
(function () {
    if (window.__byFormNavInit) return;
    window.__byFormNavInit = true;

    function inFormScope(el) {
        return el && el.closest && el.closest('.cs-popup-overlay, [data-form-nav]');
    }

    var SELECT_TYPES = ['text', 'number', 'search', 'tel', 'url', 'email', 'password', 'date', 'time', 'datetime-local'];

    document.addEventListener('focusin', function (e) {
        var t = e.target;
        if (!t || !inFormScope(t)) return;
        var tag = (t.tagName || '').toUpperCase();
        if (tag === 'TEXTAREA') {
            try { t.select(); } catch (_) { }
            return;
        }
        if (tag !== 'INPUT') return;
        var type = (t.type || 'text').toLowerCase();
        if (SELECT_TYPES.indexOf(type) === -1) return;
        // setTimeout: Blazor bind/setter sonrası seçim sıfırlanmasın
        setTimeout(function () {
            try { t.select(); } catch (_) { }
        }, 0);
    });

    function isTabbable(el) {
        if (!el || el.disabled || el.readOnly) return false;
        if (el.offsetParent === null && el.type !== 'hidden') return false; // gizli
        var tag = (el.tagName || '').toUpperCase();
        if (tag === 'INPUT') {
            var t = (el.type || 'text').toLowerCase();
            return t !== 'hidden';
        }
        return tag === 'SELECT' || tag === 'TEXTAREA' || tag === 'BUTTON';
    }

    document.addEventListener('keydown', function (e) {
        if (e.key !== 'Enter') return;
        var t = e.target;
        if (!t || !inFormScope(t)) return;
        var tag = (t.tagName || '').toUpperCase();
        // textarea'da Enter satır kırma — dokunma
        if (tag === 'TEXTAREA') return;
        // butonlar: kendi tıklaması işlesin
        if (tag === 'BUTTON') return;

        var scope = t.closest('.cs-popup-overlay, [data-form-nav]') || document;
        var fields = Array.prototype.slice.call(
            scope.querySelectorAll('input, select, textarea, button')
        ).filter(isTabbable);
        var idx = fields.indexOf(t);
        if (idx === -1) return;

        // Enter form submit'i / hareketli butonu tetiklemesin
        e.preventDefault();
        var next = fields[idx + 1];
        if (!next) return;
        try {
            next.focus();
            // type input ise select tetiklensin (focusin handler zaten yapacak ama emin olalım)
        } catch (_) { }
    });
})();