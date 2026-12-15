window.qrScanner = {
    scanner: null,

    start: async function (elementId, dotNetHelper) {
        this.scanner = new Html5Qrcode(elementId);
        const config = { fps: 10, qrbox: { width: 250, height: 250 } };

        await this.scanner.start(
            { facingMode: "environment" },
            config,
            (decodedText) => {
                dotNetHelper.invokeMethodAsync("OnQrCodeScanned", decodedText);
            },
            (errorMessage) => { }
        );
    },

    stop: async function () {
        if (this.scanner) {
            await this.scanner.stop();
            this.scanner.clear();
            this.scanner = null;
        }
    }
};
