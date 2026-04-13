const shapeSelect = document.getElementById("shapeSelect");
const inputArea = document.getElementById("inputArea");
const calculateBtn = document.getElementById("calculateBtn");
const resultBox = document.getElementById("resultBox");

shapeSelect.addEventListener("change", renderInputs);
calculateBtn.addEventListener("click", calculateArea);

function renderInputs() {
    const shape = shapeSelect.value;
    inputArea.innerHTML = "";

    if (shape === "circle") {
        inputArea.innerHTML = `
            <label for="value1">Yarıçap:</label>
            <input type="number" id="value1" min="0" step="any" />
        `;
    } else if (shape === "square") {
        inputArea.innerHTML = `
            <label for="value1">Kenar Uzunluğu:</label>
            <input type="number" id="value1" min="0" step="any" />
        `;
    } else if (shape === "triangle") {
        inputArea.innerHTML = `
            <label for="value1">Taban:</label>
            <input type="number" id="value1" min="0" step="any" />

            <label for="value2">Yükseklik:</label>
            <input type="number" id="value2" min="0" step="any" />
        `;
    }
}

async function calculateArea() {
    const shapeType = shapeSelect.value;

    if (!shapeType) {
        resultBox.innerHTML = "Lütfen bir şekil seçin.";
        return;
    }

    const value1Input = document.getElementById("value1");
    const value2Input = document.getElementById("value2");

    const value1 = value1Input ? parseFloat(value1Input.value) : NaN;
    const value2 = value2Input ? parseFloat(value2Input.value) : null;

    if (isNaN(value1) || value1 <= 0) {
        resultBox.innerHTML = "Lütfen geçerli bir ilk değer girin.";
        return;
    }

    if (shapeType === "triangle" && (value2 === null || isNaN(value2) || value2 <= 0)) {
        resultBox.innerHTML = "Lütfen geçerli bir yükseklik girin.";
        return;
    }

    const requestData = {
        shapeType: shapeType,
        value1: value1,
        value2: value2
    };

    try {
        const response = await fetch("/api/shapes/area", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(requestData)
        });

        const data = await response.json();

        if (!response.ok) {
            resultBox.innerHTML = `Hata: ${data.message}`;
            return;
        }

        resultBox.innerHTML = `
            <strong>Şekil:</strong> ${data.shapeType}<br>
            <strong>Alan:</strong> ${data.area.toFixed(2)}<br>
            <strong>Mesaj:</strong> ${data.message}
        `;
    } catch (error) {
        resultBox.innerHTML = "Sunucuya bağlanırken bir hata oluştu.";
    }
}
