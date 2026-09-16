// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/messageHub")
    .withAutomaticReconnect()
    .build();

connection.on("ReceiveMessageNotification", function (senderUserName, subject, messageId) {

    console.log(
        "Yeni mesaj geldi:",
        senderUserName,
        subject
    );

    const unreadCountElement =
        document.getElementById("unreadMessageCount");

    if (unreadCountElement) {
        const currentCount =
            parseInt(unreadCountElement.innerText) || 0;

        unreadCountElement.innerText =
            currentCount + 1;
    }

    const toastSender =
        document.getElementById("toastSender");

    const toastSubject =
        document.getElementById("toastSubject");

    const messageToastElement =
        document.getElementById("messageToast");

    if (toastSender) {
        toastSender.innerText = senderUserName;
    }

    if (toastSubject) {
        toastSubject.innerText = subject;
    }

    if (messageToastElement) {

        messageToastElement.style.cursor = "pointer";

        messageToastElement.onclick = function () {
            window.location.href = "/Message/Detail/" + messageId;
        };

        const toast =
            new bootstrap.Toast(messageToastElement);

        toast.show();
    }
});
async function startSignalRConnection() {
    try {
        await connection.start();

        console.log("SignalR bağlantısı kuruldu.");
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

startSignalRConnection();