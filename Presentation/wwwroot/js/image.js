$(function () {
    reloadIsReady();
});
var imageCount = document.getElementById("ImageCount").value;

var language = document.getElementById("Lang").value;
var token = document.getElementById("Id").value;

function reloadIsReady() {
    // Fetch images from GetImages action
    fetch(`/${language}/Record/GetImages/${token}`)
        .then((response) => response.json())
        .then((res) => {
            var isPublished = res["published"];
            var images = res["data"];
            // Get or create the images container
            let imagesContainer = document.getElementById("imagesContainer");
            if (!imagesContainer) {
                imagesContainer = document.createElement("div");
                imagesContainer.id = "imagesContainer";
                imagesContainer.className = "images-grid mt-30";
                document
                    .querySelector(".uploader__container")
                    .parentNode.appendChild(imagesContainer);
            }

            // Clear existing content
            imagesContainer.innerHTML = "";
            
            

            // Display images with drag-and-drop functionality
            images.forEach((image, index) => {
                const imageDiv = document.createElement("div");
                imageDiv.className = "image-item";
                imageDiv.draggable = true;
                imageDiv.dataset.imageId = image.Id;
                imageDiv.dataset.index = index;

                var deleteBTN = "";
                    // !isPublished ? "<button id=\"deleteImage_"+image.Id+"\" class=\"btn btn-sm btn-danger mt-2\" onclick=\"deleteImage("+image.Id+")\">" +
                    // "<i class=\"fa-solid fa-trash \"></i>" +
                    // "<i class=\"fa-solid fa-refresh fa-spin fa-fw d-none\"></i>" +
                    // "</button>" : "";

                var dragHolder = !isPublished ? `<div class="drag-handle">⋮⋮</div>` :"";
                imageDiv.innerHTML = `
        ${dragHolder}
        <a href="${image.Image}" class="selector-item" data-lg-size="1406-1390">
            <img src="${image.Image}?w=100&h=100&mode=pad&scale=both" alt="${image.Id}" class="img-fluid rounded" />
        </a>
        ${deleteBTN}
    `;
              

                if (!isPublished)
                {
                    // Drag events
                    imageDiv.addEventListener("dragstart", handleDragStart);
                    imageDiv.addEventListener("dragover", handleDragOver);
                    imageDiv.addEventListener("drop", handleDrop);
                    imageDiv.addEventListener("dragend", handleDragEnd);
                }
               

                imagesContainer.appendChild(imageDiv);
            });

            if (imagesContainer.lgInitialized) {
                imagesContainer.lgDestroy();
            }

            lightGallery(imagesContainer, {
                selector: ".selector-item",
                plugins: [lgZoom, lgThumbnail],
                speed: 500,
            });

            // Hide the dropzone container
            const remainingImages = document.querySelectorAll(".image-item");
            const dropzoneContainer = document.querySelector(".uploader__container");
            if (dropzoneContainer && remainingImages.length >= imageCount) {
                dropzoneContainer.style.display = "none";
            }
        })
        .catch((error) => {
            console.error("Error fetching images:", error);
        });
}

function deleteImage(imageId) {
    // Show confirmation dialog
    if (!confirm("Are you sure you want to delete this image?")) {
        return;
    }

    var deleteBTN = document.getElementById("deleteImage_"+imageId);

    $(deleteBTN).find(".fa-spin").removeClass("d-none");
    $(deleteBTN).find(".fa-trash").addClass("d-none");
    $(deleteBTN).attr("disabled", "true");
    
    // Send delete request to server
    fetch(`/${language}/Record/DeleteImage/${token}?imageid=${imageId}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
    })
        .then((response) => response.json())
        .then((res) => {
            if (res.status === "success") {
                // Remove the image element from DOM
                const imageElement = document.querySelector(
                    `[data-image-id="${imageId}"]`
                );
                if (imageElement) {
                    imageElement.remove();
                }

                // Check if no images left, show dropzone again
                const remainingImages = document.querySelectorAll(".image-item");
                if (remainingImages.length < imageCount) {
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
                    alert("Failed to delete image. Please try again.");
                }

                $(deleteBTN).find(".fa-spin").addClass("d-none");
                $(deleteBTN).find(".fa-trash").removeClass("d-none");
                $(deleteBTN).removeAttr("disabled");
            }
        })
        .catch((error) => {
            alert("An error occurred while deleting the image.");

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
        const container = document.getElementById("imagesContainer");
        const draggedIndex = parseInt(draggedElement.dataset.index);
        const targetIndex = parseInt(this.dataset.index);

        if (draggedIndex < targetIndex) {
            container.insertBefore(draggedElement, this.nextSibling);
        } else {
            container.insertBefore(draggedElement, this);
        }

        // Update indices and send reorder request
        updateImageOrder();
    }
}

function handleDragEnd(e) {
    this.style.opacity = "";
    document.querySelectorAll(".image-item").forEach((item) => {
        item.style.borderTop = "";
    });
}

function updateImageOrder() {
    const imageItems = document.querySelectorAll(".image-item");
    const newOrder = Array.from(imageItems).map((item, index) => ({
        id: item.dataset.imageId,
        order: index,
    }));

    // Send new order to server
    fetch(`/${language}/Record/UpdateImageOrder/${token}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(newOrder),
    })
        .then((response) => response.json())
        .then((result) => {
            // if (!result) {
            //     console.error("Failed to update image order:", result.message);
            // } else {
            //     console.log("Image order updated successfully");
            // }
        })
        .catch((error) => {
            console.error("Error updating image order:", error);
        });
}




$("#reset_images").click(function (){
    var Lang = $("#Lang").val();

    var $this = this;
    $($this).find("img").addClass("d-none");
    $($this).find("i").removeClass("d-none");
    $($this).attr("disabled", true);

    $.ajax({
        url: `/${Lang}/Record/ResetImages`,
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