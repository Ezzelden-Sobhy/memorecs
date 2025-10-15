function validateAndSave($this) {
    var form = document.getElementById("voice_link_form");
    if ($(form).valid()) {
        saveLink($this);
    }
}

function saveLink($this) {
    $($this).attr("disabled", true);
    $($this).find("span").removeClass("d-none");
    var linkURL = $("#LinkURL").val();
    var token = $("#Id").val();
    var url = "/en/Voice/SaveLink";
    $.ajax({
        url: url,
        type: "POST",
        data: {
            linkURL,
            token,
            __RequestVerificationToken: document.querySelector('[name="__RequestVerificationToken"]').value
        },
        success: function (data) {
            if (data.status === "success") {
                $('#confirmLink').modal('hide');
                $('#confirmLink').on('hidden.bs.modal', function () {
                $('#voice_link_form').fadeOut();

                    location.reload();
                });
            } else {
                alert("Save link failed, Please try again!");
            }
        },
        error: function (data) {
        }
    });
}

function showModel() {
    var form = document.getElementById("voice_link_form");
    if ($(form).valid()) {
        $('#confirmLink').modal('show');
        $('#selected_link_record small').html($("#LinkURL").val());
    }
}




$("#reset_link").click(function (){
    var Lang = $("#Lang").val();

    var $this = this;
    $($this).find("img").addClass("d-none");
    $($this).find("i").removeClass("d-none");
    $($this).attr("disabled", true);

    $.ajax({
        url: `/${Lang}/Record/ResetLink`,
        type: "POST",
        data:$("#reset_record_form").serialize(),
        success: function (res) {
            if (res.status === "success") {
                location.reload()
            } else {
                alert("Error: " + res.message);
            }

            $($this).find("img").removeClass("d-none");
            $($this).find("i").addClass("d-none");
            $($this).removeAttr("disabled");
        }
    })
})