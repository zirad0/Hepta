using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace Hepta
{
    internal static class OfficeProbe
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            if (!OfficeEngine.Ready)
            {
                Console.Error.WriteLine(Locale.Get(true, OfficeEngine.Status));
                return 3;
            }
            if (args.Length == 0) return 0;
            if (args.Length < 2 || args.Skip(1).Any(p=> !File.Exists(p))) return 1;
            string target = args[0];
            string[] sources = args.Skip(1).ToArray();
            if (sources.Any(f=>!OfficeEngine.Needs(f,target))) return 1;
            try
            {
                using (var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(6)))
                {
                    var options = new OutputOptions { English=true, PdfDpi=96 };
                    var result = OutputOptions.With(options, () => OutputOptions.Watch(sources, () =>
                        Engine.Run(sources,target,90,timeout.Token)));
                    Console.WriteLine(result);
                }
                return 0;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.Message);
                return 2;
            }
        }
    }
}
