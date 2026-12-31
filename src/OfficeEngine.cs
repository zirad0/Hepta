using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;

namespace Hepta
{
    internal sealed class OfficeEngine : IDisposable
    {
        internal static readonly string[] Formats = { "doc", "docx", "odt", "ppt", "pptx", "odp", "xls", "xlsx", "ods" };
        internal static bool Needs(string path, string target)
        {
            string ext = Engine.Ext(path);
            if (!Formats.Contains(ext)) return false;
            if (target == "pdf" || target == "pdf-merge") return true;
            switch (ext)
            {
                case "doc": return target == "txt" || target == "odt";
                case "docx": return target == "odt";
                case "odt": return target == "docx";
                case "ppt": case "pptx": return target == "jpg" || target == "png";
                case "odp": return target == "pptx";
                case "xls": case "xlsx": return target == "ods";
                case "ods": return target == "xlsx";
                default: return false;
            }
        }

        internal static string Program;
        internal static string Status = Detect();
        internal static string Detect()
        {
            Program = null;
            string status = "doc.missing";
            foreach (var root in new[]{Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86})
            {
                string path = Path.Combine(Environment.GetFolderPath(root),"LibreOffice","program");
                string exe = Path.Combine(path,"soffice.exe");
                if (!File.Exists(exe)) continue;
                status = "doc.incompatible";
                try
                {
                    if (FileVersionInfo.GetVersionInfo(exe).FileMajorPart < 24 ||
                        !File.Exists(Path.Combine(path,"python.exe")) || !File.Exists(Path.Combine(path,"uno.py"))) continue;
                    Program = path;
#if HEPTA_OFFICE_TESTS
                    return "doc.ready";
#else
                    return "doc.unverified";
#endif
                }
                catch (IOException) {}
                catch (UnauthorizedAccessException) {}
            }
            return status;
        }
        public static bool Ready { get { return Status == "doc.ready"; } }

        // A child cannot start soffice until the parent has attached it to the job.
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr CreateJobObject(IntPtr attributes, string name);
        [DllImport("kernel32.dll")] static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);
        [DllImport("kernel32.dll")] static extern bool TerminateJobObject(IntPtr job, uint code);
        [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);
        string root;
        internal string Convert(string source, string target, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (!Ready) throw new InvalidOperationException(OutputOptions.Current.Message(Status));
            if (!Needs(source,target)) throw new InvalidDataException("Office");
            if (root == null) root = Path.Combine(Path.GetTempPath(),"Hepta-"+Guid.NewGuid().ToString("N"));
            string dir = Path.Combine(root,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            string input = "input."+Engine.Ext(source);
            string output = Path.Combine(dir,"output."+target);
            using (var src = File.OpenRead(source))
            using (var dst = File.Create(Path.Combine(dir,input)))
            {
                byte[] bytes = new byte[65536];
                int n;
                while ((n = src.Read(bytes,0,bytes.Length)) != 0)
                {
                    token.ThrowIfCancellationRequested();
                    dst.Write(bytes,0,n);
                }
            }
            string script = Path.Combine(dir,"office_worker.py");
            File.WriteAllText(script, Locale.Resource("office_worker.py"), new System.Text.UTF8Encoding(false));
            var info = new ProcessStartInfo(Path.Combine(Program,"python.exe"), "-I -B \""+script+"\" "+input+" "+target)
            {
                CreateNoWindow=true, UseShellExecute=false, WorkingDirectory=Program,
                RedirectStandardInput=true, WindowStyle=ProcessWindowStyle.Hidden
            };
            foreach (string key in new[]{"PYTHONPATH","PYTHONHOME","URE_BOOTSTRAP","UNO_PATH","USERPROFILE","APPDATA","LOCALAPPDATA","TEMP","TMP"})
                info.EnvironmentVariables.Remove(key);
            foreach (string key in new[]{"USERPROFILE","APPDATA","LOCALAPPDATA","TEMP","TMP"}) info.EnvironmentVariables[key]=dir;
            info.EnvironmentVariables["PATH"]=Program+";"+Environment.SystemDirectory;
            var job = CreateJobObject(IntPtr.Zero,null);
            if (job == IntPtr.Zero) throw new IOException("Windows Job");
            try
            {
                using (var worker = Process.Start(info))
                {
                    try
                    {
                        if (!AssignProcessToJobObject(job,worker.Handle)) throw new IOException("Windows Job");
                        worker.StandardInput.WriteLine("start");
                        worker.StandardInput.Close();
                        var clock = Stopwatch.StartNew();
                        while (!worker.WaitForExit(100))
                        {
                            token.ThrowIfCancellationRequested();
                            if (clock.Elapsed.TotalMinutes >= 4) throw new TimeoutException(OutputOptions.Current.Message("doc.timeout"));
                        }
                        token.ThrowIfCancellationRequested();
                        if (worker.ExitCode != 0 || !File.Exists(output) || new FileInfo(output).Length == 0)
                            throw new InvalidDataException(OutputOptions.Current.Message("doc.invalid"));
                    }
                    finally
                    {
                        TerminateJobObject(job,1);
                        if (!worker.HasExited) worker.Kill();
                        worker.WaitForExit(5000);
                    }
                }
            }
            finally { CloseHandle(job); }
            if (target == "pdf") PdfPages.Validate(output,90);
            return output;
        }

        public static string Run(string file, string target, CancellationToken token)
        {
            using (var office = new OfficeEngine())
            {
                if (target=="jpg" || target=="png")
                    return PdfPages.RenderAll(office.Convert(file,"pdf",token),target,token,file);
                string result = office.Convert(file,target,token);
                return Engine.Output(file,target, p => File.Copy(result,p,true),token);
            }
        }

        public void Dispose()
        {
            if (root == null) return;
            for (int n=0; Directory.Exists(root); n++)
            {
                try { Directory.Delete(root,true); }
                catch (IOException) { if (n>=10) throw; Thread.Sleep(100); }
            }
        }
    }
}
