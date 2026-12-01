
    (function () {
        var $ = function (id) { return document.getElementById(id); };
    var nameIn = $("CityName"), countryIn = $("CountryName"), descIn = $("Description"),
    imgIn = $("ImageUrl"), activeIn = $("IsActive");
    var pvImg = $("pvImg"), pvWrap = $("pvImgWrap"), pvImgText = $("pvImgText");

    // Boşsa gri yer tutucu metni göster
    function bindText(input, target, fallback) {
        function sync() {
            var v = input.value.trim();
            target.textContent = v || fallback;
            target.classList.toggle("is-placeholder", !v);
        }
            input.addEventListener("input", sync);
    sync();
        }
    bindText(nameIn, $("pvName"), "Şehir adı");
    bindText(countryIn, $("pvCountry"), "Ülke");
    bindText(descIn, $("pvDesc"), "Açıklama burada görünecek.");

    // Açıklama karakter sayacı
    function countDesc() {$("descCount").textContent = descIn.value.length; }
    descIn.addEventListener("input", countDesc);
    countDesc();

    // Görsel önizleme (yazmayı bitirince yükle)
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
    pvImg.addEventListener("load", function () {pvWrap.classList.add("has-img"); });
    pvImg.addEventListener("error", function () {
        pvWrap.classList.remove("has-img");
    pvImgText.textContent = "Görsel yüklenemedi, adresi kontrol edin";
        });
    imgIn.addEventListener("input", function () {clearTimeout(imgTimer); imgTimer = setTimeout(syncImg, 400); });
    syncImg();

    // Aktif/Pasif rozeti
    function syncStatus() {
        $("pvStatus").innerHTML = activeIn.checked
            ? '<span class="badge b-ok">Aktif</span>'
            : '<span class="badge b-done">Pasif</span>';
        }
    activeIn.addEventListener("change", syncStatus);
    syncStatus();
    })();