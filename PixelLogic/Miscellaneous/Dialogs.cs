namespace GOoDkat.PixelLogic.Miscellaneous;

using System;
using System.Text;
using Interop.Comdlg32;

internal static class Dialogs
{
    public static unsafe bool OpenSaveFileDialog(SaveFileDialogOptions options, out string fileName)
    {
        if (options == null)
            throw new ArgumentNullException(nameof(options));


        string lpstrFilter;
        if (options.Filters.Count > 0)
        {
            var builder = new StringBuilder();

            foreach ((string key, string value) in options.Filters)
            {
                builder.Append(key);
                builder.Append('\0');
                builder.Append(value);
                builder.Append('\0');
            }

            lpstrFilter = builder.ToString();
        }
        else
        {
            lpstrFilter = null;
        }

        var buffer = new char[1024];

        options.FileName?.CopyTo(0, buffer, 0, Math.Min(options.FileName.Length, 1024));

        // Pinned .NET strings are NUL-terminated, which also supplies the final
        // double-NUL the filter list needs. A null string pins to a null pointer.
        fixed (char* pFilter = lpstrFilter)
        fixed (char* pDefExt = options.DefaultExtension)
        fixed (char* pFile = buffer)
        {
            var arg = new Comdlg32.LPOPENFILENAMEW
            {
                lStructSize = (uint)sizeof(Comdlg32.LPOPENFILENAMEW),
                lpstrFilter = (IntPtr)pFilter,
                lpstrFile = (IntPtr)pFile,
                nMaxFile = (uint)buffer.Length,
                Flags = Comdlg32.OFN_PATHMUSTEXIST | Comdlg32.OFN_OVERWRITEPROMPT,
                lpstrDefExt = (IntPtr)pDefExt
            };

            if (Comdlg32.GetSaveFileNameW(ref arg))
            {
                fileName = new string(buffer, 0, Array.IndexOf(buffer, '\0'));
                return true;
            }
        }

        //uint error = Comdlg32.CommDlgExtendedError();

        fileName = null;
        return false;
    }
}