#!/usr/bin/env bash
# Arma un mp4 a tiempo real a partir de los JPG de una demo y su frames.txt ("n segundos" por línea).
# Uso: Docs/tools/make_demo_video.sh Docs/verification/demo/m2 Docs/verification/<nombre>.mp4
# La demo se graba con el test explícito Module02RouteDemo.Demo_video_m2_completo (PlayMode, batchmode).
set -euo pipefail
dir=$(cygpath -am "$1"); out=$(cygpath -am "$2")
list="$dir/concat.txt"
awk -v d="$dir" '
  NR > 1 { printf "file '\''%s/f%06d.jpg'\''\nduration %.3f\n", d, prev_n, $2 - prev_t }
  { prev_n = $1; prev_t = $2 }
  END { printf "file '\''%s/f%06d.jpg'\''\nduration 0.040\nfile '\''%s/f%06d.jpg'\''\n", d, prev_n, d, prev_n }
' "$dir/frames.txt" > "$list"
ffmpeg -y -loglevel error -f concat -safe 0 -i "$list" -vf "fps=30,format=yuv420p" -c:v libx264 -preset veryfast -crf 23 "$out"
echo "$out"
