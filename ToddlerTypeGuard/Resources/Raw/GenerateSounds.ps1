# Function to create a simple WAV file with a tone
function New-WavFile {
    param([string]$Path, [int]$Frequency, [int]$DurationMs, [double]$Volume = 0.5)

    $sampleRate = 44100
    $samples = [int]($sampleRate * $DurationMs / 1000)
    $data = New-Object byte[] ($samples * 2)

    for ($i = 0; $i -lt $samples; $i++) {
        $t = $i / $sampleRate
        # Fade out envelope for nice sound
        $envelope = [Math]::Max(0, 1 - ($i / $samples) * 0.5)
        $value = [int]([Math]::Sin(2 * [Math]::PI * $Frequency * $t) * 32767 * $Volume * $envelope)
        $data[$i * 2] = $value -band 0xFF
        $data[$i * 2 + 1] = ($value -shr 8) -band 0xFF
    }

    $fs = [System.IO.File]::Create($Path)
    $bw = New-Object System.IO.BinaryWriter($fs)

    # WAV header
    $bw.Write([char[]]'RIFF')
    $bw.Write([int](36 + $data.Length))
    $bw.Write([char[]]'WAVE')
    $bw.Write([char[]]'fmt ')
    $bw.Write([int]16)
    $bw.Write([int16]1)
    $bw.Write([int16]1)
    $bw.Write([int]$sampleRate)
    $bw.Write([int]($sampleRate * 2))
    $bw.Write([int16]2)
    $bw.Write([int16]16)
    $bw.Write([char[]]'data')
    $bw.Write([int]$data.Length)
    $bw.Write($data)

    $bw.Close()
    $fs.Close()
}

# William Tell Overture Finale notes (frequencies in Hz)
# The famous galloping theme
# Notes: G4=392, A4=440, B4=494, C5=523, D5=587, E5=659, F#5=740, G5=784

$notes = @(
    @{Name='note01'; Freq=392; Dur=120},   # G4
    @{Name='note02'; Freq=392; Dur=120},   # G4
    @{Name='note03'; Freq=392; Dur=120},   # G4
    @{Name='note04'; Freq=392; Dur=120},   # G4
    @{Name='note05'; Freq=392; Dur=120},   # G4
    @{Name='note06'; Freq=392; Dur=120},   # G4
    @{Name='note07'; Freq=392; Dur=120},   # G4
    @{Name='note08'; Freq=330; Dur=120},   # E4
    @{Name='note09'; Freq=392; Dur=120},   # G4
    @{Name='note10'; Freq=494; Dur=120},   # B4
    @{Name='note11'; Freq=587; Dur=120},   # D5
    @{Name='note12'; Freq=587; Dur=120},   # D5
    @{Name='note13'; Freq=587; Dur=120},   # D5
    @{Name='note14'; Freq=587; Dur=120},   # D5
    @{Name='note15'; Freq=587; Dur=120},   # D5
    @{Name='note16'; Freq=587; Dur=120},   # D5
    @{Name='note17'; Freq=587; Dur=120},   # D5
    @{Name='note18'; Freq=494; Dur=120},   # B4
    @{Name='note19'; Freq=587; Dur=120},   # D5
    @{Name='note20'; Freq=784; Dur=200},   # G5 (longer)
    @{Name='note21'; Freq=392; Dur=120},   # G4 - repeat
    @{Name='note22'; Freq=392; Dur=120},   # G4
    @{Name='note23'; Freq=392; Dur=120},   # G4
    @{Name='note24'; Freq=392; Dur=120},   # G4
    @{Name='note25'; Freq=392; Dur=120},   # G4
    @{Name='note26'; Freq=392; Dur=120},   # G4
    @{Name='note27'; Freq=392; Dur=120},   # G4
    @{Name='note28'; Freq=330; Dur=120},   # E4
    @{Name='note29'; Freq=392; Dur=120},   # G4
    @{Name='note30'; Freq=494; Dur=120},   # B4
    @{Name='note31'; Freq=440; Dur=120},   # A4
    @{Name='note32'; Freq=494; Dur=120},   # B4
    @{Name='note33'; Freq=523; Dur=120},   # C5
    @{Name='note34'; Freq=587; Dur=120},   # D5
    @{Name='note35'; Freq=659; Dur=120},   # E5
    @{Name='note36'; Freq=740; Dur=120},   # F#5
    @{Name='note37'; Freq=784; Dur=250},   # G5 (finale)
    @{Name='note38'; Freq=784; Dur=250},   # G5 (finale)
    @{Name='note39'; Freq=784; Dur=350}    # G5 (big finale!)
)

foreach ($note in $notes) {
    $path = Join-Path $PSScriptRoot "$($note.Name).wav"
    New-WavFile -Path $path -Frequency $note.Freq -DurationMs $note.Dur -Volume 0.5
    Write-Host "Created $($note.Name).wav - $($note.Freq)Hz"
}

Write-Host "William Tell Overture notes created!"
