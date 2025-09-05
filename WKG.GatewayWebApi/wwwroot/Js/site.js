$(document).ready(function () {
    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/hub/notificationhub', { accessTokenFactory: () => "QUxB}2&-=8tY9,kJ" })
        .withAutomaticReconnect({
            nextRetryDelayInMilliseconds: retryContext => {
                return Math.random() * 10000;
            }
        })
        .build();

    connection.on("ReceiveMessage", (user, message) => {
        $('.message_list').append(`<li>${user}: ${message}</li>`);
    })

    async function start() {
   

        try {
            await connection.start();
            console.log("SignalR Connected.");
        } catch (err) {
            console.log(err);
            setTimeout(start, 5000);
        }
    };

    connection.onclose(async () => {
        await start();
    });

    // Start the connection.
    start();

    function init() {

        $('.btn_send').on('click', async () => {
            try {
                var nameCntrl = $('.name');
                let name = nameCntrl.val();
                if ($.trim(name).length == 0) {
                    alert('Please enter name');
                    return;
                }

                var cntrl = $('.message');
                await connection.invoke("SendMessage", name, cntrl.val());
                //await connection.invoke("SendMessage", "Ssmid", "hai");
                cntrl.val('');
            } catch (err) {
                console.error(err);
            }
        });
    }
    init();

});
