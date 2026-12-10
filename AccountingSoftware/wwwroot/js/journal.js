// Journal entry form: add/remove lines, show totals and save with AJAX.
(function () {
    var app = document.getElementById("journalApp");
    if (!app) {
        return;
    }

    var saveUrl = app.dataset.saveUrl;
    var reference = app.dataset.reference || null;   // empty for a new entry
    var initialLines = JSON.parse(app.dataset.lines || "[]");

    var tbody = document.querySelector("#linesTable tbody");
    var accountOptions = document.getElementById("accountTemplate").innerHTML;
    var typeSelect = document.getElementById("entryType");
    var dateInput = document.getElementById("entryDate");
    var saveButton = document.getElementById("saveButton");
    var errorBox = document.getElementById("formError");

    // ---------- Lines ----------

    function addLine(line) {
        var row = document.createElement("tr");
        row.innerHTML =
            '<td><select class="form-select line-account">' + accountOptions + "</select></td>" +
            '<td><input type="text" class="form-control line-narration" maxlength="255" placeholder="Narration"></td>' +
            '<td><input type="number" class="form-control num line-debit" min="0" step="0.01" placeholder="0.00"></td>' +
            '<td><input type="number" class="form-control num line-credit" min="0" step="0.01" placeholder="0.00"></td>' +
            '<td class="text-center"><button type="button" class="btn btn-sm btn-outline-danger remove-line" title="Remove line">&times;</button></td>';
        tbody.appendChild(row);

        if (line) {
            row.querySelector(".line-account").value = line.accountCode || "";
            row.querySelector(".line-narration").value = line.narration || "";
            if (line.debit > 0) row.querySelector(".line-debit").value = line.debit;
            if (line.credit > 0) row.querySelector(".line-credit").value = line.credit;
        }
    }

    function toNumber(value) {
        var number = parseFloat(value);
        return isNaN(number) ? 0 : number;
    }

    function formatMoney(cents) {
        return (cents / 100).toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }

    // ---------- Totals ----------

    function updateTotals() {
        var debitCents = 0;
        var creditCents = 0;

        tbody.querySelectorAll("tr").forEach(function (row) {
            // Work in cents to avoid decimal rounding problems (0.1 + 0.2)
            debitCents += Math.round(toNumber(row.querySelector(".line-debit").value) * 100);
            creditCents += Math.round(toNumber(row.querySelector(".line-credit").value) * 100);
        });

        var difference = debitCents - creditCents;
        var differenceElement = document.getElementById("totalDifference");

        document.getElementById("totalDebit").textContent = formatMoney(debitCents);
        document.getElementById("totalCredit").textContent = formatMoney(creditCents);
        differenceElement.textContent = formatMoney(Math.abs(difference));
        differenceElement.className = difference === 0 ? "balance-ok" : "balance-bad";
        document.getElementById("balanceMessage").textContent =
            difference === 0 ? "Balanced" : "Out of balance";
        document.getElementById("balanceMessage").className = difference === 0 ? "balance-ok" : "balance-bad";
    }

    // ---------- Events ----------

    document.getElementById("addLineButton").addEventListener("click", function () {
        addLine(null);
    });

    tbody.addEventListener("click", function (event) {
        if (event.target.classList.contains("remove-line")) {
            event.target.closest("tr").remove();
            updateTotals();
        }
    });

    tbody.addEventListener("input", function (event) {
        var row = event.target.closest("tr");

        // A line is either a debit or a credit. Typing in one clears the other.
        if (event.target.classList.contains("line-debit") && toNumber(event.target.value) > 0) {
            row.querySelector(".line-credit").value = "";
        }
        if (event.target.classList.contains("line-credit") && toNumber(event.target.value) > 0) {
            row.querySelector(".line-debit").value = "";
        }
        updateTotals();
    });

    saveButton.addEventListener("click", save);

    // ---------- Save ----------

    function showError(message) {
        errorBox.textContent = message;
        errorBox.classList.remove("d-none");
        errorBox.scrollIntoView({ behavior: "smooth", block: "center" });
    }

    async function save() {
        errorBox.classList.add("d-none");

        if (!dateInput.value) {
            showError("Please select a date.");
            return;
        }

        var lines = [];
        tbody.querySelectorAll("tr").forEach(function (row) {
            var accountCode = row.querySelector(".line-account").value;
            var narration = row.querySelector(".line-narration").value.trim();
            var debit = toNumber(row.querySelector(".line-debit").value);
            var credit = toNumber(row.querySelector(".line-credit").value);

            // Ignore lines the user left completely empty
            if (!accountCode && !narration && debit === 0 && credit === 0) {
                return;
            }
            lines.push({ accountCode: accountCode, narration: narration, debit: debit, credit: credit });
        });

        var entry = {
            type: typeSelect.value,
            reference: reference,
            date: dateInput.value,
            lines: lines
        };

        var token = document.querySelector('input[name="__RequestVerificationToken"]').value;
        saveButton.disabled = true;

        try {
            var response = await fetch(saveUrl, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": token
                },
                body: JSON.stringify(entry)
            });
            var result = await response.json();

            if (result.success) {
                window.location.href = result.redirectUrl;
                return;
            }
            showError(result.message || "The entry could not be saved.");
        } catch (error) {
            showError("Could not save the entry. Please try again.");
        }
        saveButton.disabled = false;
    }

    // ---------- Start ----------

    initialLines.forEach(addLine);
    updateTotals();
})();
