document.querySelectorAll("[data-confirm]").forEach(function (a) {
    a.addEventListener("click", function (e) {
        var name = a.getAttribute("data-confirm");
        if (!confirm('"' + name + '" şehri silinecek. Bu işlem geri alınamaz. Devam edilsin mi?')) e.preventDefault();
    });
});

// Arama: şehir adı veya ülkeye göre satırları filtrele (Türkçe karakter duyarlı)
(function () {
    var input = document.getElementById("citySearch");
    if (!input) return;
    var rows = document.querySelectorAll("tr[data-search]");
    var noMatch = document.getElementById("noMatchRow");
    var norm = function (s) { return (s || "").toLocaleLowerCase("tr-TR").trim(); };

    input.addEventListener("input", function () {
        var q = norm(input.value), visible = 0;
        rows.forEach(function (tr) {
            var show = !q || norm(tr.getAttribute("data-search")).indexOf(q) !== -1;
            tr.hidden = !show;
            if (show) visible++;
        });
        noMatch.hidden = visible !== 0;
    });
})();