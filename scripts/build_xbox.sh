#!/bin/bash
# Build the WrestleFest Plus app for Xbox Series X/S (Developer Mode) on 64-bit Linux (Ubuntu 24.04).
# Needs: git curl make cmake g++ python3 openssl osslsigncode(2.8 or later) and the Python package py7zr.
#   scripts/build_xbox.sh [work folder]
# RA_7Z=file   use this RetroArch-MSVC26-UWP64.7z instead of downloading it
# RA_ANY=1     accept a newer RetroArch than the one this was tested with
set -euo pipefail
R=$(cd "$(dirname "$0")/.." && pwd); W=$(mkdir -p "${1:-$R/work}" && cd "${1:-$R/work}" && pwd); J=$(nproc)
STABLE=v0.1.1              # versions of the core, from the PS4 project
ONLINE=v0.2.0-beta.2
PS4=https://github.com/livefilesinfo-sys/wrestlefest-plus-ps4.git
RA_URL=https://buildbot.libretro.com/nightly/windows-msvc2026-uwp/x86_64/RetroArch-MSVC26-UWP64.7z
RA_SHA=2336a0deeae47c23c43e6f0f3c561d83ec78eafd877868e773e6a2df12e7394c
LM=llvm-mingw-20261215-ucrt-ubuntu-22.04-x86_64

get() { # folder url commit-or-tag
	[ -d "$W/$1/.git" ] && return
	git init -q "$W/$1"; git -C "$W/$1" fetch -q --depth 1 "$2" "$3"; git -C "$W/$1" checkout -q FETCH_HEAD
}
echo "== sources and tools"
get mame https://github.com/libretro/mame2003-plus-libretro.git d97e113e5b8ed624716ac837b77d8cc3ff68e96c
get core_stable $PS4 refs/tags/$STABLE
get core_online $PS4 refs/tags/$ONLINE
get msix https://github.com/microsoft/msix-packaging.git 25a65f5c1690930813bcc10cdf1d59fa865f2bb1
[ -d "$W/$LM" ] || curl -sfL "https://github.com/mstorsjo/llvm-mingw/releases/download/20261215/$LM.tar.xz" | tar xJ -C "$W"
if [ ! -x "$W/msix/b/bin/makemsix" ]; then
	mkdir -p "$W/msix/b"; cd "$W/msix/b"
	cmake -DCMAKE_BUILD_TYPE=MinSizeRel -DMSIX_PACK=on -DUSE_VALIDATION_PARSER=on -DMSIX_TESTS=off -DMSIX_SAMPLES=off \
		-DCMAKE_TOOLCHAIN_FILE=../cmake/linux.cmake -DLINUX=on .. > "$W/msix.log" 2>&1
	make -j"$J" >> "$W/msix.log" 2>&1 || { tail -30 "$W/msix.log"; exit 1; }
fi
XCC=$W/$LM/bin/x86_64-w64-mingw32uwp-clang; export XCC

one() { # compile one source file of the core
	x=; [ "$1" = src/libretro-common/vfs/vfs_implementation.c ] && x="-include $SHIM"
	"$XCC" -c $F '-DGIT_VERSION=" wfplus"' -DWIN32 -D_WIN32_WINNT=0x0A00 -w $x -O2 -march=x86-64-v2 -fno-strict-aliasing \
		-o "$B/$(echo "${1%.c}" | tr / _).o" "$1"
}
export -f one; export SHIM=$R/src/uwp_shim.h

core() { # core_folder name
	echo "== compile $2"
	cd "$W/mame"; git checkout -q -- .; git clean -fdq
	git apply "$W/$1/src/mame2003-plus.patch"
	cp "$W/$1/src/"wwfwfestp* "$W/$1/src/driver_ps4.c" src/drivers/; mv src/drivers/driver_ps4.c src/
	cp "$W/$1/src/"wfnet.* src/ 2>/dev/null || true
	B=$W/obj_$2; rm -rf "$B"; mkdir -p "$B"
	make -n -B platform=unix 2>/dev/null | grep -oE '^cc -c -o.*' > "$W/cmds" || true
	{ grep -oE 'src/[^ ]*\.c( |$)' "$W/cmds" | tr -d ' ' | grep -vE '^src/driver\.c$|lib/sljit/'; echo src/driver_ps4.c; } | sort -u > "$W/srcs"
	[ -s "$W/srcs" ] && grep -q 'wwfwfestp\.c' "$W/cmds" || { echo "no list of source files"; exit 1; }
	F=$(grep 'wwfwfestp\.c' "$W/cmds" | head -1 | sed -E 's/^cc -c -o[^ ]* [^ ]* //; s/-DGIT_VERSION=[^ ]*"* *[0-9a-f]+"?\\?"* ?//; s/-Werror=[a-z-]*//g; s/-W[a-z-]*//g; s/-D_XOPEN_SOURCE=500//; s/-DHAVE_ICONV//; s/-DHAVE_LANGINFO_CODESET//')
	export F B
	xargs -P"$J" -I{} bash -c 'one {}' < "$W/srcs"
	"$XCC" -c -w -O2 -o "$B/stub.o" "$W/$1/src/sljit_stub.c"
	"$XCC" -c -O2 -o "$B/threads.o" "$R/src/uwp_threads.c"
	# from a library, so that only the parts the WrestleFest games use end up in the core
	rm -f "$W/$2.a"; (cd "$B" && printf '%s\n' *.o | sort > "$W/objs" && "$W/$LM/bin/llvm-ar" rcs "$W/$2.a" "@$W/objs")
	"$XCC" -shared -s -static -Wl,--appcontainer -Wl,--nxcompat -Wl,--dynamicbase -Wl,--high-entropy-va -Wl,--no-insert-timestamp \
		-o "$W/$2_libretro.dll" "$B/threads.o" "$W/$2.a" "$R/src/libretro.def" -lws2_32
}
core core_stable wrestlefestplus
core core_online wrestlefestplus_online

echo "== RetroArch"
Z=${RA_7Z:-$W/RetroArch-UWP64.7z}
[ -f "$Z" ] || curl -sfL --retry 3 -o "$Z" "$RA_URL"
S=$(sha256sum "$Z" | cut -d' ' -f1); echo "RetroArch package sha256 $S"
if [ "$S" != "$RA_SHA" ]; then
	echo "This is a different RetroArch than the tested one."
	[ "${RA_ANY:-}" = 1 ] || { echo "Set RA_ANY=1 to use it anyway."; exit 1; }
fi

echo "== package"
rm -rf "$W/pkg" "$R/out"; mkdir -p "$R/out"
python3 "$R/scripts/make_package.py" "$Z" "$W" "$W/pkg" "$W/core_stable/wrestlefestplus_libretro.info" "$R/out"
"$W/msix/b/bin/makemsix" pack -d "$W/pkg" -p "$W/unsigned.appx" > "$W/pack.log" || { cat "$W/pack.log"; exit 1; }
# The signature only has to match the publisher name in the manifest. A new key each time is fine.
openssl req -x509 -newkey rsa:2048 -nodes -keyout "$W/key.pem" -out "$W/cert.pem" -days 7300 -subj "/CN=WrestleFestPlusXbox" \
	-addext "keyUsage=critical,digitalSignature" -addext "extendedKeyUsage=codeSigning" -addext "basicConstraints=critical,CA:FALSE" 2>/dev/null
A="$R/out/1_RetroArch_WrestleFestPlus_Xbox.appx"
osslsigncode sign -h sha256 -certs "$W/cert.pem" -key "$W/key.pem" -in "$W/unsigned.appx" -out "$A" > "$W/sign.log" 2>&1 || { cat "$W/sign.log"; exit 1; }
osslsigncode verify -CAfile "$W/cert.pem" -in "$A" > "$W/sign.log" 2>&1 || { cat "$W/sign.log"; exit 1; }
rm -f "$W/key.pem"
python3 "$R/scripts/check_package.py" "$A"
ls -l "$R/out"
