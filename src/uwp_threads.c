/* CPU affinity calls used by the thread library. They belong to an old Windows interface that may be
   missing on a console, so the core carries harmless versions of its own. */
typedef void *H;
typedef unsigned long long Q;

static int __stdcall get_mask(H process, Q *a, Q *b) { (void)process; *a = *b = 0xff; return 1; }
static Q __stdcall set_mask(H thread, Q mask) { (void)thread; return mask; }

int (__stdcall *__imp_GetProcessAffinityMask)(H, Q *, Q *) = get_mask;
Q (__stdcall *__imp_SetThreadAffinityMask)(H, Q) = set_mask;
int __stdcall GetProcessAffinityMask(H p, Q *a, Q *b) { return get_mask(p, a, b); }
Q __stdcall SetThreadAffinityMask(H t, Q m) { return set_mask(t, m); }
