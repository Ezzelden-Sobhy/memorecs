import WaveSurfer from '/lib/wavesurfer/dist/wavesurfer.esm.js'
import RecordPlugin from '/lib/wavesurfer/dist/plugins/record.esm.js'

let wavesurfer
let recordPlugin
let recordedBlob = null
let isRecording = false
let isPlaying = false
let stopTimer = null

const recordBtn = document.getElementById('record')
const resetBtn = document.getElementById('reset')
const playBtn = document.getElementById('play')
const saveBtn = document.getElementById('save')
const deleteBtn = document.getElementById('delete')
const micContainer = document.getElementById('mic')
const masterResetBtn = document.getElementById('master_reset_btn')

const recordLimitField = document.getElementById('Record_Limit')
const tokenField = document.getElementById('Id')
const langField = document.getElementById('Lang')

// ---------- Helpers ----------
// Browser capability check (v7 does not expose RecordPlugin.isRecordingSupported)
const isRecordingSupported = () => !!(window.MediaRecorder && navigator.mediaDevices && navigator.mediaDevices.getUserMedia)

const formatTime = (ms) => {
    const mm = Math.floor((ms % 3600000) / 60000)
    const ss = Math.floor((ms % 60000) / 1000)
    return `${mm.toString().padStart(2, '0')}:${ss.toString().padStart(2, '0')}`
}

const updateProgress = (ms) => {
    const el = document.getElementById('progress')
    if (el) el.textContent = formatTime(ms)
}

const pickSupportedMimeType = () => {
    // Order matters: try high quality + broadly supported first
    const candidates = [
        'audio/webm;codecs=opus',
        'audio/ogg;codecs=opus',
        'audio/mp4', // Safari often records AAC into MP4
        'audio/wav'  // Plugin can encode WAV if needed
    ]
    if (!window.MediaRecorder) return 'audio/wav'
    for (const type of candidates) {
        try {
            if (MediaRecorder.isTypeSupported(type)) return type
        } catch (_) {
        }
    }
    return '' // Let the browser decide
}

const setControlsForIdle = () => {
    if (recordBtn != null) {
        deleteBtn.style.display = 'none'
        resetBtn.style.display = 'none'
        playBtn.style.display = 'none'
        saveBtn.style.display = 'none'
        recordBtn.innerHTML = `
    <div class="btn btn-primary d-flex align-items-center gap-10">
      <span>Start Recording</span>
      <span class="icon"><img src="/images/arrow-right.svg" alt="arrow" width="10"/></span>
    </div>`
        const p = document.getElementById('progress')
        if (p) p.textContent = '00:00'
    }

}

const setControlsWhileRecording = () => {
    if (recordBtn != null) {

        recordBtn.innerHTML = `
    <div class="btn btn-primary d-flex align-items-center gap-10">
      <span>Pause</span>
      <span class="icon"><img src="/images/pause.svg" alt="pause" width="20"/></span>
    </div>`
        resetBtn.style.display = 'none'
        deleteBtn.style.display = 'none'
        playBtn.style.display = 'none'
        saveBtn.style.display = 'none'
    }

}

const setControlsAfterRecord = () => {
    if (recordBtn != null) {

        recordBtn.innerHTML = `
    <div class="btn__record">
      <span class="icon"><img src="/images/record-btn.svg" alt="record" width="26"/></span>
    </div>`
        resetBtn.style.display = 'flex'
        deleteBtn.style.display = 'flex'
        playBtn.style.display = 'flex'
        saveBtn.style.display = 'flex'
    }

}

// ---------- WaveSurfer setup ----------

const createWaveSurfer = () => {
    if (wavesurfer) wavesurfer.destroy();

    wavesurfer = WaveSurfer.create({
        container: '#mic',
        height: 80,
        waveColor: '#41beff',
        progressColor: '#094260',
        interact: false,
        autoScroll: true,
        minPxPerSec: 70,        // balanced scroll speed
        barWidth: 2,            // built-in bars are cheapest to draw
        barGap: 1,
        barAlign: 'bottom',
    });

    recordPlugin = wavesurfer.registerPlugin(RecordPlugin.create({
        continuousWaveform: true,
        continuousWaveformDuration: 45, // keep the moving window small
        // audioBitsPerSecond: 96000,    // optional: lighter encoder load
    }));

    // Throttle progress text to ~4 FPS
    let last = 0;
    recordPlugin.on('record-progress', (ms) => {
        if (ms - last > 250) {
            updateProgress(ms);
            last = ms;
        }
    });

    recordPlugin.on('record-end', (blob) => {
        recordedBlob = blob;
        wavesurfer.loadBlob(blob);  // render full take after stop
        setControlsAfterRecord();
    });

    setControlsForIdle();
};


// ---------- Recording flow ----------
const startRecording = async () => {
    // Ensure feature support
    if (!isRecordingSupported()) {
        alert('Recording is not supported in this browser. Try Chrome, Edge, Firefox, or Safari 14.1+.')
        return
    }

    // Start microphone with reasonable constraints for mobile
    await recordPlugin.startMic({
        // You can pass either deviceId or constraints here; these work well on most devices
        constraints: {
            audio: {
                echoCancellation: true,
                noiseSuppression: true,
                autoGainControl: true,
                channelCount: 1 // mono = less work
            },
        },
    })

    const mimeType = pickSupportedMimeType()
    await recordPlugin.startRecording({mimeType})
    isRecording = true;
    micContainer.style.display = "block";

    setControlsWhileRecording()

    // Auto-stop after optional limit (seconds)
    const limitStr = recordLimitField ? recordLimitField.value : ''
    const limitMs = Number(limitStr) > 0 ? Number(limitStr) * 1000 : 0
    if (limitMs > 0) {
        stopTimer = setTimeout(() => stopRecording().catch(console.error), limitMs)
    }
}

const stopRecording = async () => {
    if (!isRecording) return
    try {
        clearTimeout(stopTimer)
        await recordPlugin.stopRecording() // Triggers 'record-end' with blob
        await recordPlugin.stopMic() // Releases the input device
    } finally {
        isRecording = false
    }
}

// ---------- Playback ----------
const play = () => {
    if (!recordedBlob || isPlaying) return
    isPlaying = true
    wavesurfer.play()
    wavesurfer.once('finish', () => {
        isPlaying = false
        playBtn.removeAttribute('disabled')
    })
    if (isPlaying) playBtn.setAttribute('disabled', 'true')
}

// ---------- Upload ----------
const uploadVoice = async () => {
    if (!recordedBlob) return

    const formData = new FormData()
    const token = tokenField ? tokenField.value : ''
    const lang = langField ? langField.value : ''

    // Use a filename extension that matches the actual blob type
    const ext = (() => {
        const t = (recordedBlob.type || '').split('/')[1] || 'webm'
        return t.includes('mp4') ? 'm4a' : t // Safari records audio/mp4 -> .m4a is conventional
    })()

    formData.append('file', recordedBlob, `audio.${ext}`)
    formData.append('token', token)

    const saveSpinner = saveBtn.querySelector('span')
    if (saveSpinner) saveSpinner.classList.remove('d-none')
    saveBtn.setAttribute('disabled', 'true')

    try {
        const res = await fetch(`/${lang}/Voice/UploadRecord`, {method: 'POST', body: formData})
        const data = await res.json()

        if (data.status === 'success') {
            document.querySelector('.listen__save')?.classList.add('d-none')
            document.querySelector('.voice__btn--actions')?.classList.add('d-none')
            document.querySelector('.btn__listen')?.classList.remove('d-none')
            document.querySelector('.btn__listen')?.classList.remove('d-none')
            const resetVoiceBtn = document.getElementById('reset_voice')
            if (resetVoiceBtn != null) {
                resetVoiceBtn.classList.remove('d-none')
            }
            const listenBtn = document.getElementById('listen')
            if (listenBtn) {
                listenBtn.onclick = () => {
                    if (!isPlaying && recordedBlob) play()
                }
            }
        }
    } catch (e) {
        console.error(e)
    } finally {
        if (saveSpinner) saveSpinner.classList.add('d-none')
        saveBtn.removeAttribute('disabled')
    }
}

// ---------- UI Handlers ----------
if (recordBtn != null) {
    recordBtn.onclick = async () => {
        if (!isRecording) {
            await startRecording()
        } else {
            await stopRecording()
        }
    }
}

if (resetBtn != null) {
    resetBtn.onclick = () => {
        recordedBlob = null
        isPlaying = false
        setControlsForIdle()
        createWaveSurfer()
    }
}

if (playBtn != null) {
    playBtn.onclick = () => play()

}

if (saveBtn != null) {
    saveBtn.onclick = () => uploadVoice()

}

if (deleteBtn != null) {
    deleteBtn.onclick = () => window.location.reload()

}


if (masterResetBtn) {
    masterResetBtn.onclick = async function () {
        try {
            wavesurfer.pause()
            document.getElementById('pause')?.classList.add('d-none')
            const listen = document.getElementById('listen')
            if (listen) listen.style.display = 'flex'
            isPlaying = false

            this.querySelector('span')?.classList.remove('d-none')
            this.querySelector('img')?.classList.add('d-none')
            this.setAttribute('disabled', 'true')

            const token = tokenField ? tokenField.value : ''
            const lang = langField ? langField.value : ''
            const fd = new FormData()
            fd.append('token', token)
            const res = await fetch(`/${lang}/Voice/DeleteRecord`, {method: 'POST', body: fd})
            const data = await res.json()
            if (data.status === 'success') window.location.reload()
        } catch (e) {
            console.error(e)
        } finally {
            this.querySelector('span')?.classList.add('d-none')
            this.querySelector('img')?.classList.remove('d-none')
            this.removeAttribute('disabled')
        }
    }
}

// ---------- Boot ----------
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