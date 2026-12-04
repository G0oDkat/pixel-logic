namespace GOoDkat.PixelLogic.Miscellaneous;

using System;
using System.IO;
using System.Runtime.InteropServices;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.PixelFormats;

/// <summary>
/// Converts between ImageSharp images and packed DIBs (a BMP without its BITMAPFILEHEADER),
/// the format used by the Windows clipboard (CF_DIB).
/// </summary>
internal static class DibCodec
{
    private static readonly BmpEncoder Encoder = new()
    {
        BitsPerPixel = BmpBitsPerPixel.Pixel32,
        SupportTransparency = true
    };

    public static void Encode(SixLabors.ImageSharp.Image image, Stream stream)
    {
        int fileHeaderSize = Marshal.SizeOf<BITMAPFILEHEADER>();

        using (var bmpStream = new MemoryStream())
        {
            image.Save(bmpStream, Encoder);

            bmpStream.Seek(fileHeaderSize, SeekOrigin.Begin);
            bmpStream.CopyTo(stream);
        }
    }

    public static Image<TPixel> Decode<TPixel>(ReadOnlySpan<byte> dib) where TPixel : unmanaged, IPixel<TPixel>
    {
        int fileHeaderSize = Marshal.SizeOf<BITMAPFILEHEADER>();

        var buffer = new byte[fileHeaderSize + dib.Length];

        dib.CopyTo(buffer.AsSpan(fileHeaderSize));

        var infoHeader = MemoryMarshal.Read<BITMAPINFOHEADER>(dib);

        var fileHeader = new BITMAPFILEHEADER
        {
            bfType = BITMAPFILEHEADER.BM,
            bfSize = fileHeaderSize + infoHeader.biSize + infoHeader.biSizeImage,
            bfReserved1 = 0,
            bfReserved2 = 0,
            bfOffBits = fileHeaderSize + infoHeader.biSize + infoHeader.biClrUsed * 4
        };

        MemoryMarshal.Write(buffer, in fileHeader);

        using (var bmpStream = new MemoryStream(buffer))
        {
            return BmpDecoder.Instance.Decode<TPixel>(new DecoderOptions(), bmpStream);
        }
    }
}

[StructLayout(LayoutKind.Sequential, Pack = 2)]
internal struct BITMAPFILEHEADER
{
    public static readonly short BM = 0x4d42; // BM

    public short bfType;
    public int bfSize;
    public short bfReserved1;
    public short bfReserved2;
    public int bfOffBits;
}

[StructLayout(LayoutKind.Sequential)]
internal struct BITMAPINFOHEADER
{
    public int biSize;
    public int biWidth;
    public int biHeight;
    public short biPlanes;
    public short biBitCount;
    public int biCompression;
    public int biSizeImage;
    public int biXPelsPerMeter;
    public int biYPelsPerMeter;
    public int biClrUsed;
    public int biClrImportant;
}
