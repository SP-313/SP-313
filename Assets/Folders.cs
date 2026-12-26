// Source for Windows PowerShell 5.1 and .NET Framework 4.x.
// Does not patch shell files or start a service. Only the Defaults worker needs elevation.
using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using Microsoft.Win32;

namespace GlassFolders {
    public static class Engine {
        const string Branch = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Shell Icons";
        const string Digest = "98cfd862a89e2f956688f29f949ca888b5769fd69953e7fcacc2ae521f8fa4c3";
        const string FileName = "Obsidian-98cfd862.ico";
        static string Programs {
            get {
                string p=Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                if(Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess)
                    throw new InvalidOperationException("Run the launcher from native Windows Explorer.");
                return p;
            }
        }
        static string Shared {get {return Path.Combine(Programs,"BlackGlass-Folders-3");}}
        static string Private {get {return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"DesktopStyle\BlackGlassFolders3");}}
        static string GlobalIcon {get {return Path.Combine(Shared,FileName);}}
        static string PersonalIcon {get {return Path.Combine(Private,FileName);}}
        static string History {get {return Path.Combine(Shared,"First-install.txt");}}
        static string Value {get {return GlobalIcon+",0";}}
        static RegistryView[] Views {
            get {return Environment.Is64BitOperatingSystem ?
                new RegistryView[]{RegistryView.Registry64,RegistryView.Registry32} :
                new RegistryView[]{RegistryView.Registry32};}
        }
        static void ValidateFolder(string path,bool create) {
            if(String.IsNullOrEmpty(path) || path.Length<4 || path[1]!=':' || path[2]!='\\' ||
               path.IndexOf(':',2)>=0 || new DriveInfo(path.Substring(0,3)).DriveType!=DriveType.Fixed)
                throw new IOException("Choose a local folder on a fixed drive.");
            DirectoryInfo dir=new DirectoryInfo(path);
            for(DirectoryInfo x=dir;x!=null;x=x.Parent) {
                if(x.Exists && (x.Attributes & FileAttributes.ReparsePoint)!=0)
                    throw new IOException("Linked or cloud-managed location skipped.");
            }
            if(create && !dir.Exists) dir.Create();
        }
        static void CheckFile(string f) {
            FileInfo fi=new FileInfo(f);
            if(!fi.Exists || (fi.Attributes & (FileAttributes.ReparsePoint|FileAttributes.Offline))!=0 || fi.Length>1048576)
                throw new IOException("Missing, linked or unexpected file: "+Path.GetFileName(f));
        }
        static bool ValidIcon(string f) {
            if(!File.Exists(f)) return false;
            CheckFile(f);
            using(SHA256 h=SHA256.Create()) using(Stream s=File.OpenRead(f))
                return BitConverter.ToString(h.ComputeHash(s)).Replace("-","").ToLowerInvariant()==Digest;
        }
        static void InstallAsset(string src,string dest) {
            if(!ValidIcon(src)) throw new IOException("Package icon missing or incorrect. Extract the full ZIP.");
            string parent=Path.GetDirectoryName(dest);
            ValidateFolder(parent,true);
            if(ValidIcon(dest)) return;
            if(File.Exists(dest))
                throw new IOException("A different icon file is at the reserved location. It was kept.");
            string tmp=Path.Combine(parent,Guid.NewGuid().ToString("N")+".tmp");
            File.Copy(src,tmp,false);
            try {
                if(!ValidIcon(tmp)) throw new IOException("Icon copy failed verification.");
                File.Move(tmp,dest);
            } finally {if(File.Exists(tmp)) File.Delete(tmp);}
        }

        // Read and restore only known Black Glass paths or an absent value.
        // No path from the backup is used as input to a registry write.
        static string Decode(string token) {
            switch(token) {
                case "-":return null;
                case "10":return Path.Combine(Programs,@"BlackGlass-Folders-Win10\DefaultFolder.ico");
                case "11":return Path.Combine(Programs,@"BlackGlass-Folders-v2\DefaultFolder.ico");
                case "3":return Value;
                default:throw new IOException("Unrecognized backup. No changes were made.");
            }
        }
        static string ReadToken(RegistryKey k,string name) {
            if(k==null || Array.IndexOf(k.GetValueNames(),name)<0) return "-";
            if(k.GetValueKind(name)!=RegistryValueKind.String) return "?";
            string text=k.GetValue(name,null,RegistryValueOptions.DoNotExpandEnvironmentNames) as string;
            foreach(string id in new string[]{"10","11","3"})
                if(String.Equals(text,Decode(id),StringComparison.OrdinalIgnoreCase)) return id;
            return "?";
        }
        static string[] ReadAll() {
            List<string> state=new List<string>();
            foreach(RegistryView view in Views)
              using(RegistryKey root=RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,view))
              using(RegistryKey k=root.OpenSubKey(Branch,false)) {
                state.Add(ReadToken(k,"3"));state.Add(ReadToken(k,"4"));
              }
            return state.ToArray();
        }
        static string Text(string id) {
            switch(id) {
                case "3":return "Black Glass";
                case "10":case "11":return "Earlier version";
                case "-":return "Windows default";
                default:return "Other setting";
            }
        }
        public static string Status() {
            string[] s=ReadAll();
            bool icon=ValidIcon(GlobalIcon);
            List<string> lines=new List<string>();
            for(int i=0;i<s.Length;i+=2) {
                string label=(i==0 && s.Length==4)?"64-bit":"32-bit";
                string row=Text(s[i]);
                if(s[i]!=s[i+1]) row+=" / "+Text(s[i+1]);
                if(!icon && (s[i]=="3" || s[i+1]=="3")) row+=" (icon missing)";
                lines.Add(label+"     "+row);
            }
            return String.Join("       •       ",lines.ToArray());
        }
        static void WriteOne(int i,string from,string to) {
            if(from==to) return;
            string name=(i%2==0)?"3":"4";
            using(RegistryKey root=RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,Views[i/2]))
            using(RegistryKey key=root.CreateSubKey(Branch)) {
                string current=ReadToken(key,name);
                if(current==to) return;
                if(current!=from) throw new IOException("Icon settings changed. Run again.");
                if(to=="-") key.DeleteValue(name,true);
                else key.SetValue(name,Decode(to),RegistryValueKind.String);
                key.Flush();
                if(ReadToken(key,name)!=to) throw new IOException("The setting could not be verified.");
            }
        }
        static string[] Backup(string[] current,bool install) {
            if(!File.Exists(History)) {
                if(install && Array.IndexOf(current,"3")>=0) throw new IOException("Previous backup missing. Please keep these settings and use Choose folder instead.");
                if(!install)
                    throw new IOException("Original settings were not found. Kept the current settings.");
                byte[] data=Encoding.ASCII.GetBytes("BGF3|"+String.Join("|",current));
                using(FileStream output=new FileStream(History,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                    output.Write(data,0,data.Length); output.Flush(true);
                }
            }
            CheckFile(History);
            string[] fields=File.ReadAllText(History,Encoding.ASCII).Split('|');
            if(fields.Length!=current.Length+1 || fields[0]!="BGF3") throw new IOException("Unexpected backup format.");
            string[] prior=new string[current.Length];
            for(int i=0;i<prior.Length;i++) {
                string id=fields[i+1];
                if(id!="-" && id!="10" && id!="11") throw new IOException("Invalid previous icon entry.");
                prior[i]=id;
            }
            return prior;
        }
        public static void Defaults(string src,string action) {
            if(action!="Apply" && action!="Restore") throw new ArgumentException("Select Apply or Restore.");
            if(!new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator))
                throw new UnauthorizedAccessException("Administrator permission is needed for system defaults.");
            bool install=action=="Apply";
            ValidateFolder(Shared,install);
            string[] initial=ReadAll();
            if(Array.IndexOf(initial,"?")>=0) throw new IOException("Other folder-icon settings found. Nothing was overwritten. Use Choose folder for a local change.");
            if(!install && !File.Exists(History)) throw new IOException("No saved changes from this version.");
            if(install) InstallAsset(src,GlobalIcon);
            string[] prior=Backup(initial,install);
            string[] wanted=new string[initial.Length];
            for(int i=0;i<initial.Length;i++) {
                if(initial[i]!="3" && initial[i]!=prior[i])
                    throw new IOException("Another tool changed the defaults. The current settings were kept.");
                wanted[i]=install?"3":prior[i];
                if(!install && prior[i]!="-" && !File.Exists(Decode(prior[i])))
                    throw new IOException("An older Black Glass icon is missing. Restore its file before reverting.");
            }
            try {
                for(int i=0;i<wanted.Length;i++) WriteOne(i,initial[i],wanted[i]);
                if(String.Join("|",ReadAll())!=String.Join("|",wanted)) throw new IOException("Verification failed.");
            } catch(Exception failure) {
                bool error=false;
                for(int i=initial.Length-1;i>=0;i--) {
                    try {
                        string now=ReadAll()[i];
                        if(now==wanted[i] && initial[i]!=now) WriteOne(i,now,initial[i]);
                    } catch {error=true;}
                }
                if(error) throw new IOException("Could not verify rollback. Check the displayed status and backup.");
                throw new IOException(failure.Message);
            }
            if(!install) {
                CheckFile(History);
                File.Move(History,Path.Combine(Shared,"Restored-"+Guid.NewGuid().ToString("N")+".txt"));
            }
            Refresh();
        }
        // Direct customization is optional. Only manage desktop.ini files created by this version.
        static string IniText(bool readOnly) {
            return "[.ShellClassInfo]\r\nIconResource="+PersonalIcon+",0\r\nIconFile="+PersonalIcon+
                "\r\nIconIndex=0\r\n; Black Glass folders 3 / original R="+(readOnly?"1":"0")+"\r\n";
        }
        static void ValidateChoice(string folder) {
            ValidateFolder(folder,false);
            DirectoryInfo dir=new DirectoryInfo(folder);
            if(!dir.Exists || dir.Parent==null || dir.FullName.Length>238 ||
                (dir.Attributes&(FileAttributes.System|FileAttributes.Hidden|FileAttributes.ReparsePoint|FileAttributes.Offline))!=0)
                throw new IOException("Protected or unavailable folder.");
            foreach(string reserved in new string[]{Environment.GetFolderPath(Environment.SpecialFolder.Windows),Programs,
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}) {
                if(!String.IsNullOrEmpty(reserved) && (dir.FullName+"\\").StartsWith(reserved+"\\",StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Choose a personal folder.");
            }
        }
        static int State(string folder) {
            ValidateChoice(folder);
            string ini=Path.Combine(folder,"desktop.ini");
            if(Directory.Exists(ini)) return -2;
            if(!File.Exists(ini)) return -1;
            CheckFile(ini);
            if(new FileInfo(ini).Length>4096) return -2;
            string s=File.ReadAllText(ini);
            if(String.Equals(s,IniText(false),StringComparison.Ordinal)) return 0;
            if(String.Equals(s,IniText(true),StringComparison.Ordinal)) return 1;
            return -2;
        }
        public static string[] SelectFolders(string folder,bool desktop,bool restore) {
            List<string> list=new List<string>();
            if(desktop) {
                string desk=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                ValidateFolder(desk,false);
                foreach(string f in Directory.GetDirectories(desk)) {
                    if(Path.GetFileName(f).StartsWith(".")) continue;
                    try {
                        int state=State(f);
                        if(state==-2 || (restore && state<0)) continue;
                        list.Add(f);
                    } catch(IOException) {} catch(UnauthorizedAccessException) {}
                }
            } else {
                int state=State(folder);
                if(state==-2) throw new IOException("Existing desktop.ini kept. Use Properties > Customize > Change Icon for that folder.");
                if(restore && state<0) throw new IOException("No direct change from this version on the selected folder.");
                list.Add(folder);
            }
            list.Sort(StringComparer.CurrentCultureIgnoreCase);
            return list.ToArray();
        }
        static void SetOne(string folder,bool undo) {
            int state=State(folder);
            if(state==-2 || (undo && state<0)) throw new IOException("Folder already customized or changed.");
            string ini=Path.Combine(folder,"desktop.ini");
            FileAttributes prior=File.GetAttributes(folder);
            if(undo) {
                if(state==0) File.SetAttributes(folder,prior & ~FileAttributes.ReadOnly);
                try {File.Delete(ini);}
                catch {File.SetAttributes(folder,prior);throw;}
            } else {
                bool fresh=false;
                try {
                    if(state==-1) {
                        byte[] bytes=Encoding.Unicode.GetBytes("\uFEFF"+IniText((prior & FileAttributes.ReadOnly)!=0));
                        using(FileStream output=new FileStream(ini,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                            fresh=true;
                            output.Write(bytes,0,bytes.Length);output.Flush(true);
                        }
                    }
                    File.SetAttributes(ini,FileAttributes.Hidden|FileAttributes.System);
                    File.SetAttributes(folder,prior|FileAttributes.ReadOnly);
                    if(State(folder)<0 || (File.GetAttributes(folder)&FileAttributes.ReadOnly)==0)
                        throw new IOException("Folder settings did not verify.");
                } catch {
                    if(fresh && State(folder)>=0) {
                        File.Delete(ini);File.SetAttributes(folder,prior);
                    }
                    throw;
                }
            }
            SHChangeNotify(0x2000,0x2005,folder,IntPtr.Zero);
            SHChangeNotify(0x1000,0x2005,Path.GetDirectoryName(folder),IntPtr.Zero);
        }
        public static string Direct(string src,string[] list,bool undo) {
            if(!undo) InstallAsset(src,PersonalIcon);
            int count=0;List<string> failed=new List<string>();
            foreach(string folder in list) {
                try {SetOne(folder,undo);count++;}
                catch(Exception e) {if(failed.Count<4) failed.Add(Path.GetFileName(folder)+"  -  "+e.Message);}
            }
            return "Updated  "+count+"     Skipped  "+(list.Length-count)+"\r\n\r\n"+
                String.Join("\r\n",failed.ToArray())+"\r\nPress F5 to refresh. Custom or special folders can look different.";
        }
        [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
        struct ShellInfo {
            public IntPtr hIcon;
            public int index;
            public uint attributes;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)] public string name;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=80)] public string type;
        }
        [DllImport("shell32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
        static extern IntPtr SHGetFileInfoW(string path,uint attribs,out ShellInfo info,uint size,uint flags);
        [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
        [DllImport("shell32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
        static extern void SHChangeNotify(int what,uint flags,[MarshalAs(UnmanagedType.LPWStr)] string item,IntPtr other);
        public static void Refresh() {SHChangeNotify(0x08000000,0x2000,null,IntPtr.Zero);}
        public static byte[] Probe() {
            string root=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            ValidateFolder(root,false);
            string dir=Path.Combine(root,"GlassFolderTest-"+Guid.NewGuid().ToString("N"));
            if(Directory.Exists(dir)) throw new IOException("Test folder unavailable.");
            Directory.CreateDirectory(dir);
            try {
                ShellInfo info;
                if(SHGetFileInfoW(dir,0,out info,(uint)Marshal.SizeOf(typeof(ShellInfo)),0x100)==IntPtr.Zero ||
                   info.hIcon==IntPtr.Zero) throw new IOException("No icon returned by the Windows shell.");
                try {
                    using(Icon icon=Icon.FromHandle(info.hIcon))
                    using(Bitmap image=icon.ToBitmap())
                    using(MemoryStream data=new MemoryStream()) {
                        image.Save(data,ImageFormat.Png);
                        return data.ToArray();
                    }
                } finally {DestroyIcon(info.hIcon);}
            } finally {
                // Remove only this new empty directory. Never delete children.
                try {Directory.Delete(dir,false);} catch(IOException) {} catch(UnauthorizedAccessException) {}
            }
        }
    }
}
