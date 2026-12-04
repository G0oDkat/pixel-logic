
namespace GOoDkat.Interop.Shell32
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Runtime.InteropServices;

    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public static partial class Shell32
    {
        private const string LibraryName = "shell32.dll";

        [LibraryImport(LibraryName, SetLastError = false)]
        public static partial void DragAcceptFiles(IntPtr hWnd, [MarshalAs(UnmanagedType.Bool)] bool fAccept);

        [LibraryImport(LibraryName, SetLastError = false)]
        public static partial uint DragQueryFileW(IntPtr hDrop, uint iFile, IntPtr lpszFile, uint cch);

        [LibraryImport(LibraryName, SetLastError = false)]
        public static partial void DragFinish(IntPtr hDrop);
    }
}
