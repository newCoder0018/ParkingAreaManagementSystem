function filterTable(inputId, tableId) {
    const filter = document.getElementById(inputId).value.toLocaleUpperCase("tr-TR");
    const rows = document.getElementById(tableId).getElementsByTagName("tr");

    for (let i = 1; i < rows.length; i++) {
        const rowText = rows[i].textContent || rows[i].innerText;
        rows[i].style.display = rowText.toLocaleUpperCase("tr-TR").indexOf(filter) > -1 ? "" : "none";
    }
}

function confirmDelete(itemName) {
    return confirm(itemName + " silmek istediğinize emin misiniz? Bu işlem geri alınamaz.");
}

function calculateParkingFee() {
    const entryVal = document.getElementById("entryTime")?.value;
    const exitVal = document.getElementById("exitTime")?.value;
    const isSubscriber = document.getElementById("hasSubscription")?.checked;
    const feeOutput = document.getElementById("calculatedFee");
    const durationOutput = document.getElementById("calculatedDuration");

    if (!entryVal || !exitVal || !feeOutput) return;

    const entryDate = new Date(entryVal);
    const exitDate = new Date(exitVal);
    const diffMs = exitDate - entryDate;

    if (diffMs <= 0) {
        feeOutput.value = "0.00";
        if (durationOutput) durationOutput.innerText = "Geçersiz tarih aralığı";
        return;
    }

    const hours = Math.ceil(diffMs / (1000 * 60 * 60));
    const hourlyRate = 50;
    const totalFee = isSubscriber ? 0 : hours * hourlyRate;

    if (durationOutput) durationOutput.innerText = hours + " Saat";
    feeOutput.value = totalFee.toFixed(2);
}