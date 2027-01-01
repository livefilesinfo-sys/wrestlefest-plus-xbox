/* Stand-ins for Windows calls that an Xbox app may not use, for the core's fallback file code.
   In practice the core reads files through RetroArch's own file layer. */
#include <windows.h>
#include <fileapi.h>
#include <memoryapi.h>
static inline DWORD uwp_version(void) { return 0x0000000A; }
static inline HANDLE uwp_open(LPCWSTR n, DWORD a, DWORD s, DWORD c, DWORD f)
{ CREATEFILE2_EXTENDED_PARAMETERS p; memset(&p, 0, sizeof p); p.dwSize = sizeof p; p.dwFileAttributes = f & 0xffff; p.dwFileFlags = f & 0xffff0000u; return CreateFile2(n, a, s, c, &p); }
static inline DWORD uwp_size(HANDLE h, LPDWORD hi) { LARGE_INTEGER l; if (!GetFileSizeEx(h, &l)) return INVALID_FILE_SIZE; if (hi) *hi = (DWORD)l.HighPart; return l.LowPart; }
#define GetVersion uwp_version
#define CreateFileW(n,a,s,sa,c,f,t) uwp_open(n,a,s,c,f)
#define GetFileSize uwp_size
#define CreateFileMapping(h,a,p,hi,lo,n) CreateFileMappingFromApp(h,a,p,((ULONG64)(hi)<<32)|(lo),NULL)
#define CreateFileMappingW CreateFileMapping
#define MapViewOfFile(h,a,hi,lo,n) MapViewOfFileFromApp(h,a,((ULONG64)(hi)<<32)|(lo),n)
#define QueryDosDeviceW(a,b,c) 0
