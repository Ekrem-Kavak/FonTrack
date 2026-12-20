(() => {
    const form = document.querySelector("#trade");
    const prices = document.querySelector("#priceId");
    const confirm = document.querySelector("#confirm");
    const format = new Intl.NumberFormat("tr-TR", {minimumFractionDigits: 2, maximumFractionDigits: 8});
    const total = new Intl.NumberFormat("tr-TR", {minimumFractionDigits: 2, maximumFractionDigits: 2});
    function preview() {
        const text = $("#quantity").val().trim();
        const qty = Number(text.replace(",", "."));
        const unit = Number(prices.selectedOptions[0]?.dataset.price);
        const valid = /^\d{1,14}([.,]\d{1,6})?$/.test(text) && qty > 0 && unit > 0;
        confirm.disabled = !valid;
        confirm.textContent = $("#side").val() === "SELL" ? "Satışı kaydet" : "Alışı kaydet";
        $("#estimate").text(valid ? "İşlem tutarı " + total.format(qty * unit) + " ₺" : "İşlem tutarı —");
        $("#quantity")[0].setCustomValidity(text && !(/^\d{1,14}([.,]\d{1,6})?$/.test(text) && qty > 0)
            ? "0’dan büyük bir adet girin. En fazla 6 ondalık basamak kullanın." : "");
    }
    function placeholder(label) {
        prices.replaceChildren(new Option(label, ""));
        prices.disabled = true;
        preview();
    }
    $("#fund").on("change", function () {
        const fund = this.value;
        $("#held").text(fund ? "Mevcut pay · " + this.selectedOptions[0].dataset.held : "");
        if (!fund) return placeholder("Önce fon seçin");
        placeholder("Yükleniyor…");
        $.getJSON(form.dataset.prices, {fund}).done(rows => {
            if (fund !== this.value) return;
            if (!rows.length) return placeholder("Fiyat kaydı yok");
            prices.replaceChildren();
            for (const row of rows) {
                const option = new Option(row.date + " · " + format.format(row.price) + " ₺", row.id);
                option.dataset.price = row.price;
                prices.add(option);
            }
            prices.disabled = false;
            preview();
        }).fail(() => {
            if (fund === this.value) placeholder("Fiyat alınamadı");
        });
    });
    $("#quantity, #side, #priceId").on("input change", preview);
    form.addEventListener("submit", () => {confirm.disabled = true;});
    window.addEventListener("pageshow", () => $("#fund").trigger("change"));
})();
