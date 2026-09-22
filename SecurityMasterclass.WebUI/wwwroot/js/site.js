// =========================================================
// SIGNALR - MESSAGE NOTIFICATIONS
// =========================================================

const connection =
    new signalR.HubConnectionBuilder()
        .withUrl("/messageHub")
        .withAutomaticReconnect()
        .build();


// =========================================================
// RECEIVE MESSAGE NOTIFICATION
// =========================================================

connection.on(
    "ReceiveMessageNotification",
    function (
        senderUserName,
        subject,
        messageId
    ) {

        console.log(
            "Yeni mesaj geldi:",
            senderUserName,
            subject
        );


        // =================================================
        // UNREAD MESSAGE COUNT
        // =================================================

        const unreadCountElement =
            document.getElementById(
                "unreadMessageCount"
            );


        if (unreadCountElement) {

            const currentCount =
                Number.parseInt(
                    unreadCountElement.textContent ?? "0",
                    10
                ) || 0;


            unreadCountElement.textContent =
                (currentCount + 1).toString();
        }


        // =================================================
        // TOAST ELEMENTS
        // =================================================

        const toastSender =
            document.getElementById(
                "toastSender"
            );


        const toastSubject =
            document.getElementById(
                "toastSubject"
            );


        const messageToastElement =
            document.getElementById(
                "messageToast"
            );


        // =================================================
        // TOAST CONTENT
        // =================================================

        if (toastSender) {

            toastSender.textContent =
                senderUserName ?? "";

        }


        if (toastSubject) {

            toastSubject.textContent =
                subject ?? "";

        }


        // =================================================
        // SHOW TOAST
        // =================================================

        if (
            messageToastElement &&
            typeof bootstrap !== "undefined"
        ) {

            // Eski click listener varsa temizleyebilmek için
            // hedef URL'yi dataset üzerinde tutuyoruz.
            messageToastElement.dataset.messageId =
                messageId;


            const toast =
                bootstrap.Toast.getOrCreateInstance(
                    messageToastElement
                );


            toast.show();
        }
    }
);


// =========================================================
// TOAST CLICK
// =========================================================

const messageToastElement =
    document.getElementById(
        "messageToast"
    );


if (messageToastElement) {

    messageToastElement.addEventListener(
        "click",
        function (event) {

            // Toast kapatma butonuna basıldıysa
            // mesaj detayına gitme.
            const closeButton =
                event.target.closest(
                    "[data-bs-dismiss='toast']"
                );


            if (closeButton) {
                return;
            }


            const messageId =
                messageToastElement.dataset.messageId;


            if (!messageId) {
                return;
            }


            window.location.href =
                "/Message/Detail/" +
                encodeURIComponent(messageId);
        }
    );
}


// =========================================================
// SIGNALR CONNECTION
// =========================================================

async function startSignalRConnection() {

    try {

        await connection.start();


        console.log(
            "SignalR bağlantısı kuruldu."
        );

    }
    catch (error) {

        console.error(
            "SignalR bağlantı hatası:",
            error
        );


        setTimeout(
            startSignalRConnection,
            5000
        );
    }
}


// =========================================================
// START
// =========================================================

startSignalRConnection();