function renderQrCode() {
    const dataElement = document.getElementById("qrCodeData");
    const qrCodeElement = document.getElementById("qrCode");

    if (!dataElement || !qrCodeElement || qrCodeElement.dataset.qrRendered === "true") {
        return;
    }

    const uri = dataElement.getAttribute("data-url");
    if (!uri) {
        return;
    }

    qrCodeElement.dataset.qrRendered = "true";
    new QRCode(qrCodeElement, {
        text: uri,
        width: 150,
        height: 150
    });
}

renderQrCode();
new MutationObserver(renderQrCode).observe(document.body, {
    childList: true,
    subtree: true
});