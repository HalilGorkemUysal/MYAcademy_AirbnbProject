(function () {
    var $ = function (id) { return document.getElementById(id); };
    var form = $("cityForm");
    var nameIn = $("CityName"), countryIn = $("CountryName"), descIn = $("Description"),
        imgIn = $("ImageUrl"), activeIn = $("IsActive");
    var pvImg = $("pvImg"), pvWrap = $("pvImgWrap"), pvImgText = $("pvImgText");
    var saveBtn = $("saveBtn"), resetBtn = $("resetBtn");
    var textInputs = [nameIn, countryIn, descIn, imgIn];

    // Sayfa açıldığındaki (veritabanındaki) değerler
    var original = {};
    textInputs.forEach(function (el) { original[el.id] = el.value; });
    original.IsActive = activeIn.checked;

    // --- Önizleme ---
    function setText(input, target, fallback) {
        var v = input.value.trim();
        target.textContent = v || fallback;
        target.classList.toggle("is-placeholder", !v);
    }

    var imgTimer;
    function syncImg() {
        var url = imgIn.value.trim();
        if (!/^https?:\/\//i.test(url)) {
            pvWrap.classList.remove("has-img");
            pvImg.removeAttribute("src");
            pvImgText.textContent = url ? "Geçerli bir http(s) adresi girin" : "Görsel URL'si girildiğinde burada görünür";
            return;
        }
        pvImgText.textContent = "Yükleniyor…";
        pvImg.src = url;
    }
    pvImg.addEventListener("load", function () { pvWrap.classList.add("has-img"); });
    pvImg.addEventListener("error", function () {
        pvWrap.classList.remove("has-img");
        pvImgText.textContent = "Görsel yüklenemedi, adresi kontrol edin";
    });

    function syncPreview() {
        setText(nameIn, $("pvName"), "Şehir adı");
        setText(countryIn, $("pvCountry"), "Ülke");
        setText(descIn, $("pvDesc"), "Açıklama burada görünecek.");
        $("descCount").textContent = descIn.value.length;
        $("pvStatus").innerHTML = activeIn.checked
            ? '<span class="badge b-ok">Aktif</span>'
            : '<span class="badge b-done">Pasif</span>';
    }

    // --- Değişiklik takibi ---
    var dirty = false;
    function checkDirty() {
        dirty = false;
        textInputs.forEach(function (el) {
            var changed = el.value !== original[el.id];
            el.classList.toggle("is-changed", changed);
            if (changed) dirty = true;
        });
        if (activeIn.checked !== original.IsActive) dirty = true;
        form.classList.toggle("is-dirty", dirty);
        saveBtn.disabled = !dirty;
        resetBtn.disabled = !dirty;
    }

    function onChange() { syncPreview(); checkDirty(); }
    textInputs.forEach(function (el) { el.addEventListener("input", onChange); });
    activeIn.addEventListener("change", onChange);
    imgIn.addEventListener("input", function () { clearTimeout(imgTimer); imgTimer = setTimeout(syncImg, 400); });

    // Geri Al: alanları ilk hâline döndür
    resetBtn.addEventListener("click", function () {
        textInputs.forEach(function (el) { el.value = original[el.id]; });
        activeIn.checked = original.IsActive;
        syncImg();
        onChange();
    });

    // Kaydedilmemiş değişiklik varken sayfadan çıkılırsa uyar
    var submitting = false;
    form.addEventListener("submit", function () { submitting = true; });
    window.addEventListener("beforeunload", function (e) {
        if (dirty && !submitting) { e.preventDefault(); e.returnValue = ""; }
    });

    // Sil: onay iste
    document.querySelectorAll("[data-confirm]").forEach(function (a) {
        a.addEventListener("click", function (e) {
            var name = a.getAttribute("data-confirm");
            if (!confirm('"' + name + '" şehri silinecek. Bu işlem geri alınamaz. Devam edilsin mi?')) { e.preventDefault(); return; }
            submitting = true; // silmeye gidilirken "kaydedilmemiş" uyarısı çıkmasın
        });
    });

    syncImg();
    syncPreview();
    checkDirty();
})();