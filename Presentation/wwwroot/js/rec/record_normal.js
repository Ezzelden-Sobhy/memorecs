// import WaveSurfer from '/lib/wavesurfer/dist/wavesurfer.esm.js'
//
// const wavesurfer = WaveSurfer.create({
//   container: "#mic",
//   waveColor: "rgb(65, 190, 255)",
//   progressColor: "rgb(9, 66, 96)",
//   renderFunction: (channels, ctx) => {
//     const { width, height } = ctx.canvas;
//     const scale = channels[0].length / width;
//     const step = 10;
//
//     ctx.translate(0, height / 2);
//     ctx.strokeStyle = ctx.fillStyle;
//     ctx.beginPath();
//     ctx.lineWidth = 3;
//
//     for (let i = 0; i < width; i += step * 2) {
//       const index = Math.floor(i * scale);
//       const value = Math.abs(channels[0][index]);
//       let x = i;
//       let y = value * height;
//
//       ctx.moveTo(x, 0);
//       ctx.lineTo(x, y);
//       ctx.arc(x + step / 2, y, step / 2, Math.PI, 0, true);
//       ctx.lineTo(x + step, 0);
//
//       x = x + step;
//       y = -y;
//       ctx.moveTo(x, 0);
//       ctx.lineTo(x, y);
//       ctx.arc(x + step / 2, y, step / 2, Math.PI, 0, false);
//       ctx.lineTo(x + step, 0);
//     }
//
//     ctx.stroke();
//     ctx.closePath();
//   },
// });
//
// const listenRecord = document.getElementById("listen");
// const pauseRecord = document.getElementById("pause");
// const masterResetBtn = document.getElementById("master_reset_btn");
//
// let isPlaying = false; // Flag to track the playback status
//
// var link_record = $("#link_record").val();
// wavesurfer.load(link_record);
//
// listenRecord.onclick = () => {
//   if (!isPlaying) {
//     wavesurfer.play();
//
//     $("#listen").fadeOut(() => {
//       $("#pause").css({
//         display: "flex",
//       });
//     });
//
//     isPlaying = true;
//   } else {
//     wavesurfer.pause();
//
//     $("#pause").fadeOut(() => {
//       $("#listen").css({
//         display: "flex",
//       });
//     });
//
//     isPlaying = false;
//   }
// };
//
// pauseRecord.onclick = () => {
//   wavesurfer.pause();
//
//   $("#pause").fadeOut(() => {
//     $("#listen").css({
//       display: "flex",
//     });
//   });
//
//   isPlaying = false;
// };
//
//
// masterResetBtn.onclick = () => {
//   wavesurfer.pause();
//   $("#pause").fadeOut(() => {
//     $("#listen").css({
//       display: "flex",
//     });
//   });
//   isPlaying = false;
//
//   $(this).find("span").removeClass("d-none");
//   $(this).find("img").addClass("d-none");
//   $(this).attr("disabled", true);
//   let record_token = $("#Id").val();
//   var lang = $("#Lang").val();
//   const formData = new FormData();
//   formData.append("token", record_token);
//   fetch(`/${lang}/Voice/DeleteRecord`, {
//     method: "POST",
//     body: formData,
//   })
//       .then((response) => response.json())
//       .then((data) => {
//         if (data.status === "success") {
//           window.location.reload();
//         }
//         $(this).find("span").addClass("d-none");
//         $(this).find("img").removeClass("d-none");
//         $(this).removeAttr("disabled");
//       })
//       .catch((error) => {
//         $(this).find("span").addClass("d-none");
//         $(this).find("img").removeClass("d-none");
//         $(this).removeAttr("disabled");
//         // Handle upload errors (e.g., display error message)
//       });
//
// };
// wavesurfer.on("finish", function () {
//   $("#pause").fadeOut(() => {
//     $("#listen").css({
//       display: "flex",
//     });
//   });
//
//   if (!isPlaying) {
//     wavesurfer.play();
//     wavesurfer.seekTo(0);
//
//     $("#listen").fadeOut(() => {
//       $("#pause").css({
//         display: "flex",
//       });
//     });
//
//     isPlaying = true;
//   } else {
//     wavesurfer.pause();
//
//     $("#pause").fadeOut(() => {
//       $("#listen").css({
//         display: "flex",
//       });
//     });
//
//     isPlaying = false;
//   }
// });


import WaveSurfer from '/lib/wavesurfer/dist/wavesurfer.esm.js'


let wavesurfer
const listenBtn = document.getElementById('listen')
const pauseBtn = document.getElementById('pause')
const masterResetBtn = document.getElementById('master_reset_btn')

let isPlaying = false

// Audio source URL (hidden input or any element with that value)
const linkRecord = (document.getElementById('link_record')?.value) ?? (window.$ ? $('#link_record').val() : '')

const createWaveSurfer = () => {
    if (wavesurfer) wavesurfer.destroy()

    wavesurfer = WaveSurfer.create({
        container: '#mic',
        height: 80,                   // modest height -> fewer pixels to draw
        waveColor: 'rgb(65, 190, 255)',
        progressColor: 'rgb(9, 66, 96)',
        interact: true,               // allow seeking
        barWidth: 2,                  // built-in bar renderer (fast)
        barGap: 1,
        // normalize: true,           // optional: uniform amplitude display
        // splitChannels: false,      // default false; keep mono display for speed
    })

    // Ready after decoding or peaks set
    wavesurfer.on('ready', () => {
        listenBtn?.removeAttribute('disabled')
    })

    // Keep UI in sync
    wavesurfer.on('play', () => { isPlaying = true })
    wavesurfer.on('pause', () => { isPlaying = false })
    wavesurfer.on('finish', () => {
        isPlaying = false
        if (window.$) {
            $('#pause').fadeOut(() => $('#listen').css({ display: 'flex' }))
        } else {
            pauseBtn?.classList.add('d-none')
            listenBtn?.classList.remove('d-none')
        }
        // Optionally reset to start:
        // wavesurfer.seekTo(0)
    })

    wavesurfer.on('error', (e) => console.error('[WaveSurfer error]', e))

    if (linkRecord) {
        // If you have precomputed peaks (Array|TypedArray), pass as 2nd arg:
        // wavesurfer.load(linkRecord, peaksArray)
        wavesurfer.load(linkRecord)
    } else {
        console.warn('No audio URL found in #link_record')
    }
}

// --- UI handlers ---

if (listenBtn) {
    listenBtn.onclick = () => {
        if (!isPlaying) {
            wavesurfer.play()
            if (window.$) {
                $('#listen').fadeOut(() => $('#pause').css({ display: 'flex' }))
            } else {
                listenBtn.classList.add('d-none')
                pauseBtn?.classList.remove('d-none')
            }
        } else {
            wavesurfer.pause()
            if (window.$) {
                $('#pause').fadeOut(() => $('#listen').css({ display: 'flex' }))
            } else {
                pauseBtn?.classList.add('d-none')
                listenBtn.classList.remove('d-none')
            }
        }
    }
}

if (pauseBtn) {
    pauseBtn.onclick = () => {
        wavesurfer.pause()
        if (window.$) {
            $('#pause').fadeOut(() => $('#listen').css({ display: 'flex' }))
        } else {
            pauseBtn.classList.add('d-none')
            listenBtn?.classList.remove('d-none')
        }
    }
}

// Use function() to get the correct 'this' element
if (masterResetBtn) {
    masterResetBtn.onclick = function () {
        try {
            wavesurfer.pause()
            if (window.$) {
                $('#pause').fadeOut(() => $('#listen').css({ display: 'flex' }))
            } else {
                pauseBtn?.classList.add('d-none')
                listenBtn?.classList.remove('d-none')
            }
            isPlaying = false

            // Show spinner state on the button
            this.querySelector('span')?.classList.remove('d-none')
            this.querySelector('img')?.classList.add('d-none')
            this.setAttribute('disabled', 'true')

            const recordToken = (document.getElementById('Id')?.value) ?? (window.$ ? $('#Id').val() : '')
            const lang = (document.getElementById('Lang')?.value) ?? (window.$ ? $('#Lang').val() : '')
            const fd = new FormData()
            fd.append('token', recordToken)

            fetch(`/${lang}/Voice/DeleteRecord`, { method: 'POST', body: fd })
                .then(r => r.json())
                .then(data => {
                    if (data.status === 'success') window.location.reload()
                })
                .catch(console.error)
                .finally(() => {
                    this.querySelector('span')?.classList.add('d-none')
                    this.querySelector('img')?.classList.remove('d-none')
                    this.removeAttribute('disabled')
                })
        } catch (e) {
            console.error(e)
        }
    }
}

// Initialize
createWaveSurfer()

$("#reset_voice").click(function (){
    var Lang = $("#Lang").val();

    var $this = this;
    $($this).find("img").addClass("d-none");
    $($this).find("i").removeClass("d-none");
    $($this).attr("disabled", true);

    $.ajax({
        url: `/${Lang}/Record/ResetVoice`,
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