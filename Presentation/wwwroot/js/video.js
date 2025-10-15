$(function () {
    reloadIsReady();
});

var language = document.getElementById("Lang").value;
var token = document.getElementById("Id").value;
var videoCount = document.getElementById("VideoCount").value;

function reloadIsReady() {
    // Fetch videos from GetVideos action

    fetch(`/${language}/Record/GetVideos/${token}`)
        .then((response) => response.json())
        .then((res) => {
            var isPublished = res["published"];
            var videos = res["data"];

            // Get or create the videos container
            let videosContainer = document.getElementById("videosContainer");
            if (!videosContainer) {
                videosContainer = document.createElement("div");
                videosContainer.id = "videosContainer";
                videosContainer.className = "videos-grid mt-30";
                document
                    .querySelector(".uploader__container")
                    .parentNode.appendChild(videosContainer);
            }

            // Clear existing content
            videosContainer.innerHTML = "";

            videos.forEach((video, index) => {
                const videoDiv = document.createElement("div");
                videoDiv.className = "video-item";
                videoDiv.draggable = true;
                videoDiv.dataset.videoId = video.Id;
                videoDiv.dataset.index = index;

                // Build the HTML5 video JSON that lightGallery expects
                const videoJSON = {
                    source: [
                        {
                            // replace with your per-item URL if you have one (e.g., video.Url)
                            src: video.CompressedVideo,
                            type: "video/mp4"
                        }
                    ],
                    attributes: {
                        preload: "metadata",
                        playsinline: true,
                        controls: true,
                        autoplay: true,
                    }
                };
                const videoJSONStr = JSON.stringify(videoJSON);
                var deleteBTN ="";
                // !isPublished ? "<button id=\"deletevideo_" + video.Id + "\" class=\"btn btn-sm btn-danger mt-2\" onclick=\"deletevideo(" + video.Id + ")\">" +
                //     "<i class=\"fa-solid fa-trash \"></i>" +
                //     "<i class=\"fa-solid fa-refresh fa-spin fa-fw d-none\"></i>" +
                //     "</button>" : "";
                var dragHolder = !isPublished ? `<div class="drag-handle">⋮⋮</div>` : "";
                videoDiv.innerHTML = `
  ${dragHolder}
    <a class="selector-item"
       data-lg-size="1406-1390"
       data-video='${videoJSONStr}'
       data-poster='${video.Image}?w=200&h=200&mode=pad&scale=both'>
      <img src="${video.Image}?w=100&h=100&mode=pad&scale=both"
           alt="${video.Id}" class="img-fluid rounded" />
    </a>
    ${deleteBTN}
  `;
                console.log(isPublished)
                if (!isPublished) {
                    // drag events
                    videoDiv.addEventListener("dragstart", handleDragStart);
                    videoDiv.addEventListener("dragover", handleDragOver);
                    videoDiv.addEventListener("drop", handleDrop);
                    videoDiv.addEventListener("dragend", handleDragEnd);
                }


                videosContainer.appendChild(videoDiv);
            });

            if (videosContainer.lgInitialized) {
                videosContainer.lgDestroy();
            }

            lightGallery(videosContainer, {
                selector: ".selector-item",
                plugins: [lgVideo, lgThumbnail],
                speed: 400,
                download: false
            });

            // Hide the dropzone container
            const remainingvideos = document.querySelectorAll(".video-item");
            const dropzoneContainer = document.querySelector(".uploader__container");
            if (dropzoneContainer && remainingvideos.length >= videoCount) {
                dropzoneContainer.style.display = "none";
            }
        })
        .catch((error) => {
            console.error("Error fetching videos:", error);
        });
}

function deletevideo(videoId) {
    // Show confirmation dialog
    if (!confirm("Are you sure you want to delete this video?")) {
        return;
    }

    var deleteBTN = document.getElementById("deletevideo_" + videoId);

    $(deleteBTN).find(".fa-spin").removeClass("d-none");
    $(deleteBTN).find(".fa-trash").addClass("d-none");
    $(deleteBTN).attr("disabled", "true");

    // Send delete request to server
    fetch(`/${language}/Record/DeleteVideo/${token}?videoid=${videoId}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
    })
        .then((response) => response.json())
        .then((res) => {
            if (res.status === "success") {
                // Remove the video element from DOM
                const videoElement = document.querySelector(
                    `[data-video-id="${videoId}"]`
                );
                if (videoElement) {
                    videoElement.remove();
                }

                // Check if no videos left, show dropzone again
                const remainingVideos = document.querySelectorAll(".video-item");
                if (remainingVideos.length < videoCount) {
                    const dropzoneContainer = document.querySelector(
                        ".uploader__container"
                    );
                    if (dropzoneContainer) {
                        dropzoneContainer.style.display = "block";
                    }
                }

            } else {
                if (res.message) {
                    alert(res.message);

                } else {
                    alert("Failed to delete video. Please try again.");
                }
                $(deleteBTN).find(".fa-spin").addClass("d-none");
                $(deleteBTN).find(".fa-trash").removeClass("d-none");
                $(deleteBTN).removeAttr("disabled");

            }
        })
        .catch((error) => {
            alert("An error occurred while deleting the video.");
            $(deleteBTN).find(".fa-spin").addClass("d-none");
            $(deleteBTN).find(".fa-trash").removeClass("d-none");
            $(deleteBTN).removeAttr("disabled");

        });
}

let draggedElement = null;

function handleDragStart(e) {
    draggedElement = this;
    this.style.opacity = "0.5";
    e.dataTransfer.effectAllowed = "move";
}

function handleDragOver(e) {
    e.preventDefault();
    e.dataTransfer.dropEffect = "move";
    this.style.borderTop = "2px solid #007bff";
}

function handleDrop(e) {
    e.preventDefault();
    this.style.borderTop = "";

    if (draggedElement !== this) {
        const container = document.getElementById("videosContainer");
        const draggedIndex = parseInt(draggedElement.dataset.index);
        const targetIndex = parseInt(this.dataset.index);

        if (draggedIndex < targetIndex) {
            container.insertBefore(draggedElement, this.nextSibling);
        } else {
            container.insertBefore(draggedElement, this);
        }

        // Update indices and send reorder request
        updateVideoOrder();
    }
}

function handleDragEnd(e) {
    this.style.opacity = "";
    document.querySelectorAll(".video-item").forEach((item) => {
        item.style.borderTop = "";
    });
}

function updateVideoOrder() {
    const videoItems = document.querySelectorAll(".video-item");
    const newOrder = Array.from(videoItems).map((item, index) => ({
        id: item.dataset.videoId,
        order: index,
    }));

    // Send new order to server
    fetch(`/${language}/Record/UpdateVideoOrder/${token}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(newOrder),
    })
        .then((response) => response.json())
        .then((result) => {
            // if (!result) {
            //     console.error("Failed to update video order:", result.message);
            // } else {
            //     console.log("video order updated successfully");
            // }
        })
        .catch((error) => {
            console.error("Error updating video order:", error);
        });
}



$("#reset_videos").click(function (){
    var Lang = $("#Lang").val();

    var $this = this;
    $($this).find("img").addClass("d-none");
    $($this).find("i").removeClass("d-none");
    $($this).attr("disabled", true);

    $.ajax({
        url: `/${Lang}/Record/ResetVideos`,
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