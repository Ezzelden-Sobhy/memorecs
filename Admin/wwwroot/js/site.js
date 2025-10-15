$(() => {
  //SVG converter
  const svgConverter = function () {
    $("img.svg").each(function () {
      var $img = jQuery(this);
      var imgID = $img.attr("id");
      var imgClass = $img.attr("class");
      var imgURL = $img.attr("src");
      jQuery.get(
        imgURL,
        function (data) {
          var $svg = jQuery(data).find("svg");
          if (typeof imgID !== "undefined") {
            $svg = $svg.attr("id", imgID);
          }
          if (typeof imgClass !== "undefined") {
            $svg = $svg
              .attr("class", imgClass + " replaced-svg")
              .css("display", "inline-block");
          }
          $svg = $svg.removeAttr("xmlns:a");
          $img.replaceWith($svg);
        },
        "xml"
      );
    });
  };
  svgConverter();

  //$("img").on("error", function () {
  //  var resize = $(this).attr("src").split("?")[1];
  //  $(this).attr(
  //    "src",
  //    "/images/placeholder.jpg" +
  //      (resize != null ? "?" + resize : "?w=500&h=500&mode=crop&scale=both")
  //  );
  //  $(this).addClass("img-fluid");
  //});

 

  // start mop-cover-slider
});

// end mop-cover-slider

$(document).ready(function () {
  $(window).scroll(function () {
    var scroll = $(window).scrollTop();
    if (scroll > 10) {
      $(".main__nav").addClass("nav-active");
    } else {
      $(".main__nav").removeClass("nav-active");
    }
  });
});
///////////////////////////
// $(".main__nav").sticky({ topSpacing: 0 });

///////////////////////////
$(".toggle-password").click(function () {
  $(this).toggleClass("fa-eye fa-eye-slash");
  var input = $($(this).attr("toggle"));
  if (input.attr("type") == "password") {
    input.attr("type", "text");
  } else {
    input.attr("type", "password");
  }
});
var input = document.querySelector("#phone");
if (input) {
  window.intlTelInput(input, {
    // any initialisation options go here
    autoHideDialCode: false,
    initialCountry: "sa",
    preferredCountries: [],
    separateDialCode: true,
  });
}


 if ($("input.tag").length > 0) {
        $("input.tag").each(function (i, obj) {
            $(obj).selectize({
                plugins: ["remove_button"],
                persist: false,
                createOnBlur: true,
                create: true,
            });
        });
    }


function LockUserRow($url) {
  swal({
    title: "User Will Be Locked!",
    text: "Are you sure to proceed?",
    type: "success",
    buttons: true,
    showCancelButton: true,
    confirmButtonColor: "#DD6B55",
    confirmButtonText: "Lock User!",
    cancelButtonText: "I am not sure!",
    closeOnConfirm: false,
    closeOnCancel: false,
  }).then((isConfirm) => {
    if (isConfirm) {
      $.ajax({
        type: "POST",
        url: $url,
        success: function (data) {
          if (data == "Success") {
            swal(
                "User Locked!",
                "User are locked!",
                "success"
            );
            setTimeout(function () {
              location.reload();
            }, 500);
          } else {
            swal("Hurray", "User not locked!", "error");
          }
        },
      });
    } else {
      swal("Hurray", "User not locked!", "error");
    }
  });
}


function unLockUserRow($url) {
  swal({
    title: "User Will Be Un-Locked!",
    text: "Are you sure to proceed?",
    type: "success",
    buttons: true,
    showCancelButton: true,
    confirmButtonColor: "#DD6B55",
    confirmButtonText: "Un-Lock User!",
    cancelButtonText: "I am not sure!",
    closeOnConfirm: false,
    closeOnCancel: false,
  }).then((isConfirm) => {
    if (isConfirm) {
      $.ajax({
        type: "POST",
        url: $url,
        success: function (data) {
          if (data == "Success") {
            swal(
                "User Un-Locked!",
                "User are active now!",
                "success"
            );
            setTimeout(function () {
              location.reload();
            }, 500);
          } else {
            swal("Hurray", "User not active!", "error");
          }
        },
      });
    } else {
      swal("Hurray", "User not active!", "error");
    }
  });
}
