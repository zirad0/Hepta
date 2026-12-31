using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Hepta
{
    internal static partial class PdfPages
    {
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern IntPtr FPDFText_LoadPage(IntPtr page);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern void FPDFText_ClosePage(IntPtr text);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern int FPDFText_CountChars(IntPtr text);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern int FPDFText_GetText(IntPtr text, int start, int count, [Out] ushort[] buffer);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern int FPDFPage_CountObjects(IntPtr page);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern IntPtr FPDFPage_GetObject(IntPtr page, int index);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern int FPDFPageObj_GetType(IntPtr obj);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern int FPDFFormObj_CountObjects(IntPtr form);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern IntPtr FPDFFormObj_GetObject(IntPtr form, uint index);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern IntPtr FPDFImageObj_GetBitmap(IntPtr obj);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern int FPDFImageObj_GetImagePixelSize(IntPtr obj, out uint w, out uint h);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern int FPDFBitmap_GetFormat(IntPtr bitmap);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern int FPDFBitmap_GetWidth(IntPtr bitmap);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern int FPDFBitmap_GetHeight(IntPtr bitmap);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern int FPDFBitmap_GetStride(IntPtr bitmap);
        [DllImport(Lib), DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
        static extern IntPtr FPDFBitmap_GetBuffer(IntPtr bitmap);

        static void Visit(string file, CancellationToken token, Action<IntPtr,int> act)
        {
            lock (Gate)
            {
                Initialize();
                using (var src = new Input(file, 90))
                foreach (int i in OutputOptions.Current.Pages(FPDF_GetPageCount(src.Doc)))
                {
                    token.ThrowIfCancellationRequested();
                    var page = FPDF_LoadPage(src.Doc, i);
                    if (page == IntPtr.Zero) throw new InvalidDataException("PDF");
                    try { act(page, i+1); }
                    finally { FPDF_ClosePage(page); }
                }
            }
        }

        public static string Text(string file, CancellationToken token)
        {
            var result = new StringBuilder();
            Visit(file, token, (page, number) =>
            {
                var text = FPDFText_LoadPage(page);
                if (text == IntPtr.Zero) throw new InvalidDataException("PDF");
                try
                {
                    int count = FPDFText_CountChars(text);
                    if (count < 0 || count > 8000000 - result.Length) throw new InvalidDataException("PDF > 8M");
                    if (count == 0) return;
                    var chars = new ushort[count+1];
                    int len = FPDFText_GetText(text, 0, count, chars);
                    if (len < 1 || len > chars.Length) throw new InvalidDataException("PDF");
                    for (int i=0; i<len-1; i++) result.Append((char)chars[i]);
                    result.AppendLine();
                }
                finally { FPDFText_ClosePage(text); }
            });
            string value = result.ToString();
            if (string.IsNullOrWhiteSpace(value)) throw new InvalidDataException(OutputOptions.Current.Message("doc.scan"));
            return value;
        }

        public static string Images(string file, CancellationToken token)
        {
            return Documents.Folder(file, dir =>
            {
                int index = 0, budget = 100000;
                Visit(file, token, (page, number) =>
                    Extract(page, 0, dir, number, ref index, ref budget, token));
                if (index == 0) throw new InvalidDataException(OutputOptions.Current.Message("doc.noImages"));
            }, token);
        }

        static void Extract(IntPtr parent, int depth, string dir, int page, ref int index, ref int budget, CancellationToken token)
        {
            int count = depth == 0 ? FPDFPage_CountObjects(parent) : FPDFFormObj_CountObjects(parent);
            if (count < 0 || depth > 16 || (budget -= count) < 0) throw new InvalidDataException("PDF");
            for (int i=0; i<count; i++)
            {
                token.ThrowIfCancellationRequested();
                var obj = depth == 0 ? FPDFPage_GetObject(parent,i) : FPDFFormObj_GetObject(parent,(uint)i);
                if (obj == IntPtr.Zero) throw new InvalidDataException("PDF");
                int type = FPDFPageObj_GetType(obj);
                if (type == 5) Extract(obj, depth+1, dir, page, ref index, ref budget, token);
                if (type != 3) continue;
                uint w,h;
                if (FPDFImageObj_GetImagePixelSize(obj,out w,out h)==0 || (long)w*h > 32000000 || ++index>5000)
                    throw new InvalidDataException("PDF / PNG");
                var bmp = FPDFImageObj_GetBitmap(obj);
                if (bmp == IntPtr.Zero) throw new InvalidDataException("PDF / PNG");
                try
                {
                    int fmt = FPDFBitmap_GetFormat(bmp);
                    int width = FPDFBitmap_GetWidth(bmp), height = FPDFBitmap_GetHeight(bmp);
                    if (fmt < 1 || fmt > 4 || width != w || height != h) throw new InvalidDataException("PDF / PNG");
                    var pixel = fmt == 1 ? PixelFormat.Format8bppIndexed : fmt == 2 ? PixelFormat.Format24bppRgb :
                        fmt == 3 ? PixelFormat.Format32bppRgb : PixelFormat.Format32bppArgb;
                    using (var image = new Bitmap(width,height,FPDFBitmap_GetStride(bmp),pixel,FPDFBitmap_GetBuffer(bmp)))
                    {
                        if (fmt == 1)
                        {
                            var palette = image.Palette;
                            for (int j=0;j<256;j++) palette.Entries[j]=Color.FromArgb(j,j,j);
                            image.Palette=palette;
                        }
                        image.Save(Path.Combine(dir,string.Format("{0:D4}-{1:D4}.png",page,index)),ImageFormat.Png);
                    }
                }
                finally { FPDFBitmap_Destroy(bmp); }
            }
        }
    }
}
