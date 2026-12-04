namespace GOoDkat.Interop.Kernel32
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Runtime.InteropServices;

    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public static partial class Kernel32
    {
        private const string LibraryName = "kernel32.dll";

        public const uint GHND = 0x0042u;
        public const uint GMEM_FIXED = 0x0000u;
        public const uint GMEM_MOVEABLE = 0x0002u;
        public const uint GPTR = 0x0040u;

        [LibraryImport(LibraryName, SetLastError = true)]
        public static partial IntPtr GlobalAlloc(uint uFlags, UIntPtr dwBytes);

        [LibraryImport(LibraryName, SetLastError = true)]
        public static partial IntPtr GlobalFree(IntPtr hMem);

        [LibraryImport(LibraryName, SetLastError = true)]
        public static partial IntPtr GlobalLock(IntPtr hMem);

        [LibraryImport(LibraryName, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static partial bool GlobalUnlock(IntPtr hMem);

        [LibraryImport(LibraryName, SetLastError = true)]
        public static partial UIntPtr GlobalSize(IntPtr hMem);

        [LibraryImport(LibraryName, EntryPoint = "RtlCopyMemory", SetLastError = false)]
        public static partial void CopyMemory(IntPtr Destination, IntPtr Source, UIntPtr Length);
    }
}
