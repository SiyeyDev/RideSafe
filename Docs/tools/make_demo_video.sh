#!/usr/bin/env bash
# Arma un mp4 a tiempo real a partir de los JPG de una demo y su frames.txt ("n segundos" por línea).
# Uso: Docs/tools/make_demo_video.sh Docs/verification/demo/m2 Docs/verification/<nombre>.mp4 [música.mp3]
# Con música (la del M1: Assets/_Project/Audio/Music/background.mp3) la pone en bucle debajo; MUSIC_VOLUME la ajusta.
# La demo se graba con los tests explícitos Module02RouteDemo.Demo_video_m2_* (PlayMode, batchmode).
set -euo pipefail
dir=$(cygpath -am "$1"); out=$(cygpath -am "$2")
list="$dir/concat.txt"
awk -v d="$dir" '
  NR > 1 { printf "file '\''%s/f%06d.jpg'\''\nduration %.3f\n", d, prev_n, $2 - prev_t }
  { prev_n = $1; prev_t = $2 }
  END { printf "file '\''%s/f%06d.jpg'\''\nduration 0.040\nfile '\''%s/f%06d.jpg'\''\n", d, prev_n, d, prev_n }
' "$dir/frames.txt" > "$list"
music=${3:-}
if [ -z "$music" ]; then
  ffmpeg -y -loglevel error -f concat -safe 0 -i "$list" -vf "fps=30,format=yuv420p" -c:v libx264 -preset veryfast -crf 23 "$out"
else
  # La música del M1 en bucle debajo de todo el vídeo, con fundido al entrar y al salir (las capturas no llevan audio).
  total=$(tail -1 "$dir/frames.txt" | awk '{ printf "%.3f", $2 + 0.04 }')
  end=$(awk -v t="$total" 'BEGIN { printf "%.2f", (t > 4 ? t - 3 : 0) }')
  ffmpeg -y -loglevel error -f concat -safe 0 -i "$list" -stream_loop -1 -i "$(cygpath -am "$music")" \
    -filter_complex "[0:v]fps=30,format=yuv420p[v];[1:a]volume=${MUSIC_VOLUME:-0.5},afade=t=in:d=2,afade=t=out:st=$end:d=3[a]" \
    -map "[v]" -map "[a]" -c:v libx264 -preset veryfast -crf 23 -c:a aac -b:a 160k -t "$total" "$out"
fi
echo "$out"
