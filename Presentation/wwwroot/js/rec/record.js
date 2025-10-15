// import WaveSurfer from "https://unpkg.com/wavesurfer.js@7/dist/wavesurfer.esm.js";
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
//
//   fetch(`/${lang}/Voice/DeleteRecord`, {
//     method: "POST",
//     body: {token:record_token},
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
//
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
