using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Hepta
{
    // One private staging directory per source, on the destination volume.
    internal sealed class BatchItem
    {
        public Job Job;
        string parent, stage, result;
        string[] contents;
        public string Run(string file, OutputOptions options, Func<string> work)
        {
            parent = OutputOptions.With(options, () => OutputOptions.Parent(file));
            stage = Path.Combine(parent,".hepta-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(stage);
            var local = options.Copy();
            local.DirectoryName = stage;
            try
            {
                result = OutputOptions.With(local,work);
                contents = Snapshot();
                return null;
            }
            catch
            {
                if (Directory.Exists(stage) && !Directory.EnumerateFileSystemEntries(stage).Any()) Directory.Delete(stage);
                throw;
            }
        }

        string[] Snapshot()
        {
            if (Path.GetDirectoryName(result) != stage || File.GetAttributes(stage).HasFlag(FileAttributes.ReparsePoint)
                || File.GetAttributes(result).HasFlag(FileAttributes.ReparsePoint)) throw new InvalidDataException("Hepta");
            var files = Directory.Exists(result) ? Directory.GetFileSystemEntries(result) : new[]{result};
            return files.OrderBy(f=>f).Select(f =>
            {
                var info = new FileInfo(f);
                if (!info.Exists || info.Attributes.HasFlag(FileAttributes.ReparsePoint)) throw new InvalidDataException("Hepta");
                using (var stream = File.OpenRead(f))
                using (var hash = System.Security.Cryptography.SHA256.Create())
                    return f+"|"+info.Length+"|"+info.LastWriteTimeUtc.Ticks+"|"+BitConverter.ToString(hash.ComputeHash(stream));
            }).ToArray();
        }

        public string Finish(bool keep, bool english)
        {
            if (!Snapshot().SequenceEqual(contents)) throw new IOException(Locale.Get(english,"doc.changed")+" "+stage);
            string dest = null;
            bool folder = Directory.Exists(result);
            if (!keep)
            {
                foreach (var entry in contents) File.Delete(entry.Split('|')[0]);
                if (folder) Directory.Delete(result);
            }
            else
            {
                string stem = folder ? Path.GetFileName(result) : Path.GetFileNameWithoutExtension(result);
                string suffix = folder ? "" : Path.GetExtension(result);
                for (int i=0;; i++)
                {
                    dest = Path.Combine(parent,stem+(i == 0 ? "" : " ("+i+")")+suffix);
                    try
                    {
                        if (folder) Directory.Move(result,dest);
                        else File.Move(result,dest);
                        break;
                    }
                    catch (IOException)
                    {
                        if (!File.Exists(dest) && !Directory.Exists(dest)) throw;
                    }
                }
            }
            try { Directory.Delete(stage); } catch (IOException) {} catch (UnauthorizedAccessException) {}
            return dest;
        }
    }

    internal partial class Dashboard
    {
        async Task DocumentBatch(string[] files, string id, int quality, MediaOptions media, OutputOptions output)
        {
            var items = files.Select(f => new BatchItem()).ToArray();
            await Task.WhenAll(files.Select((f,i) => Queue(new[]{f}, id, quality, null, null, media, output, items[i])));
            var ok = items.Where(i=>i.Job.State=="staged").ToArray();
            var failed = items.Except(ok).ToArray();
            bool keep = true;
            if (ok.Length > 0 && failed.Length > 0)
            {
                string message = L("doc.partial")+"\n\n"+L("included")+"\n"+string.Join("\n",ok.Select(i=>i.Job.Sources[0]))+
                    "\n\n"+L("skipped")+"\n"+string.Join("\n",failed.Select(i=>i.Job.Sources[0]+" — "+(i.Job.Error ?? State(i.Job))));
                keep = MessageBox.Show(message,"Hepta",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.Yes) != MessageBoxResult.No;
            }
            foreach (var item in ok)
            {
                var j = item.Job;
                try
                {
                    j.Output = await Task.Run(()=>item.Finish(keep,output.English));
                    j.State = keep ? "done" : "cancel";
                }
                catch (Exception ex) { j.State = "error"; j.Error = ex.Message; }
                Notice(State(j)+"\n"+(j.Error ?? j.Name),sourceMonitor,j.Error==null?p.SuccessSeconds:p.ErrorSeconds,j,false);
            }
            History();
            Refresh();
        }
    }
}
