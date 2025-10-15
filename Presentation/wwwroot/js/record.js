(function () {
    function centerActive(smooth) {
        const bar = document.querySelector('.record__tabs');
        if (!bar) return;
        const active = bar.querySelector('.record__item.active') || bar.querySelector('.record__item');
        if (!active) return;

        // Compute how much to move so the active item is centered in the bar
        const barRect = bar.getBoundingClientRect();
        const elRect  = active.getBoundingClientRect();
        const delta   = (elRect.left + elRect.width/2) - (barRect.left + barRect.width/2);

        bar.scrollTo({
            left: bar.scrollLeft + delta,             // works for LTR & RTL
            behavior: smooth ? 'smooth' : 'auto'
        });
    }

    // On first paint (no animation), then refine smoothly
    document.addEventListener('DOMContentLoaded', () => {
        centerActive(false);
        setTimeout(() => centerActive(true), 50);
    });

    // Keep centered on resize/orientation change
    window.addEventListener('resize', () => centerActive(false));
})();


$(document).ready(function () {
    $(".nav-link").on("shown.bs.tab", function () {
        if ($(".nav-link.active").length) {
            $(".nav__pills--record").fadeOut();
        }
    });

    $(".btn__cancel--tabs").on("click", function (e) {
        e.preventDefault();

        $(".nav__pills--record").fadeIn();

        const $tabPane = $(this).closest(".tab-pane");
        $tabPane.removeClass("show active");

        const tabPaneId = $tabPane.attr("id");
        $(`.nav-link[data-bs-target="#${tabPaneId}"]`)
            .removeClass("active")
            .attr("aria-selected", "false");
    });
});

$("#lock_record").click(function (){
    
    if (!confirm("Are you sure you want to lock this record? This action cannot be undone.")) {
        return;
    }
    
    var Lang = $("#Lang").val();

    var $this = this;
    $($this).find("img").addClass("d-none");
    $($this).find("i").removeClass("d-none");
    $($this).attr("disabled", true);
    
    $.ajax({
        url: `/${Lang}/Record/Lock`,
        type: "POST",
        data:$("#lock_record_form").serialize(),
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

