using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using ScumMiniMap;

static class AuditRegressionTests {
    static int count;
    const BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
    static void Check(bool ok,string name) { if(!ok) throw new Exception(name); count++; Console.WriteLine("PASS: "+name); }
    static void Reject(Action action,string name) {
        try { action(); } catch(InvalidDataException) { Check(true,name); return; }
        throw new Exception("Expected data rejection: "+name);
    }
    static FieldInfo Field(object value,string name) { return value.GetType().GetField(name,Hidden); }
    static object Call(object value,string name,params object[] args) { return value.GetType().GetMethod(name,Hidden).Invoke(value,args); }
    static string Hash(string path) { using(var sha=SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path))); }
    static byte[] Binary(Action<BinaryWriter> action) {
        using(var stream=new MemoryStream()) { using(var writer=new BinaryWriter(stream)) { action(writer); return stream.ToArray(); } }
    }
    static MapZone Zone(string name) { return new MapZone { Name=name,Category=ZoneCategory.Custom,Argb=Color.Cyan.ToArgb(),Points=new[]{new PointF(.5f,.5f)} }; }
    static Control FindControl(Control parent,string text) {
        foreach(Control child in parent.Controls) {
            if(child.Text==text) return child;
            Control found=FindControl(child,text); if(found!=null) return found;
        }
        return null;
    }
    static NumericUpDown SettingNumber(Control parent,string key) {
        Control label=FindControl(parent,Localization.Get(key));
        foreach(Control child in label.Parent.Controls) if(child is NumericUpDown) return (NumericUpDown)child;
        throw new Exception("Missing setting: "+key);
    }
    static void PumpUntil(Func<bool> done) {
        DateTime timeout=DateTime.UtcNow.AddSeconds(10);
        while(!done() && DateTime.UtcNow<timeout) { Application.DoEvents(); Thread.Sleep(10); }
        if(!done()) throw new Exception("Async test timed out.");
    }
    [STAThread] public static int Main(string[] args) {
        if(args.Length==2 && args[0]=="-ApplyVerifiedUpdate") { UpdateInstaller.Run(args[1]); return 0; }
        string root=Path.Combine(Path.GetTempPath(),"MiniMap-audit-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try {
            string zoneFile=Path.Combine(root,"zones.tsv");
            var zones=new List<MapZone>();
            for(int i=0;i<501;i++) zones.Add(Zone("Waypoint "+i));
            ZoneStore.Save(zoneFile,zones);
            Check(ZoneStore.Load(zoneFile).Count==501,"501 zones survive save/reload");
            var filledZone=Zone("Separate zone colours");filledZone.Argb=Color.Red.ToArgb();filledZone.FillArgb=Color.FromArgb(120,Color.Blue).ToArgb();ZoneStore.Save(zoneFile,new List<MapZone>{filledZone});var loadedFill=ZoneStore.Load(zoneFile)[0];
            Check(loadedFill.Argb==filledZone.Argb&&loadedFill.FillArgb==filledZone.FillArgb&&loadedFill.Clone().FillArgb==filledZone.FillArgb,"Independent outline and translucent fill colours survive save/load and cloning");
            Check(ZoneStore.Load(new MemoryStream(Encoding.UTF8.GetBytes("Legacy\t-65536\t0.2,0.2;0.8,0.2;0.8,0.8\tCustom\tDefault")))[0].FillArgb==null,"Existing zone files retain the default fill without migration");
            Reject(()=>ZoneStore.Load(new MemoryStream(Encoding.UTF8.GetBytes("Bad fill\t-65536\t0.2,0.2\tCustom\tDefault\t\tnot-a-colour"))),"Malformed custom fill colours fail closed");
            foreach(string name in new[]{"Custom Bunker","Gas Cache","D4 Clock house"}) {
                var sample=new List<MapZone>{Zone(name)}; ZoneStore.Save(zoneFile,sample);
                Check(ZoneStore.Load(zoneFile)[0].Category==ZoneCategory.Custom,"Explicit category survives: "+name);
            }
            byte[] before=File.ReadAllBytes(zoneFile);
            var tooMany=new List<MapZone>(); for(int i=0;i<=ZoneStore.MaxZones;i++) tooMany.Add(Zone("x"));
            Reject(()=>ZoneStore.Save(zoneFile,tooMany),"Oversized save rejected");
            Check(Convert.ToBase64String(before)==Convert.ToBase64String(File.ReadAllBytes(zoneFile)),"Rejected save preserves disk content");
            Reject(()=>ZoneStore.Load(new MemoryStream(Encoding.UTF8.GetBytes("bad\t1\tNaN,0.5"))),"Non-finite zone rejected");
            Reject(()=>ZoneStore.Load(new MemoryStream(Encoding.UTF8.GetBytes(new string('x',ZoneStore.MaxLineLength+1)))),"Long zone line rejected before splitting");
            using(var wizard=new StartupGuideDialog(0x4D,0x54,0,0x43,null,null))
                Check((int)Field(wizard,"copyModKey").GetValue(wizard)==0,"No-modifier survives wizard reopening");

            var eventField=typeof(Localization).GetField("LanguageChanged",BindingFlags.NonPublic|BindingFlags.Static);
            Func<int> subscribers=()=> { var d=(Delegate)eventField.GetValue(null); return d==null?0:d.GetInvocationList().Length; };
            int originalSubscribers=subscribers();
            for(int i=0;i<20;i++) using(var frame=new Form()) OverlayTheme.Frame(frame,"Audit",()=>{});
            Check(subscribers()==originalSubscribers,"Disposed framed dialogs unsubscribe from localization");

            string map=Path.Combine(root,"map.png");
            using(var bitmap=new Bitmap(32,32)) bitmap.Save(map,System.Drawing.Imaging.ImageFormat.Png);
            byte[] validMap=File.ReadAllBytes(map); File.WriteAllText(map,"invalid image"); string warning;
            using(var recovered=SafeMapImage.Load(map,()=>new MemoryStream(validMap),out warning))
                Check(recovered.Width==32 && warning!=null && File.ReadAllText(map)=="invalid image","Bad custom image falls back without deleting user data");
            File.WriteAllBytes(map,validMap);

            // Exercise the real transaction entry point under a locked destination.
            using(var window=new MapWindow(root,true)) {
                var minimap=(OverlayWindow)Field(window,"overlay").GetValue(window);
                Check(minimap.Size==new Size(240,240) && !(bool)Field(window,"fullMapActive").GetValue(window),
                    "Fresh installation starts with compact minimap, not full map");
                Rectangle compactBounds=minimap.MinimapBounds;
                Call(window,"SetFullMap",true);
                Rectangle expandedBounds=minimap.Bounds;
                Check(minimap.MinimapBounds==compactBounds,"Full map retains normal bounds for settings persistence");
                Call(window,"BuildSettingsPanel");
                Check(SettingNumber((Control)Field(window,"bar").GetValue(window),"MapWidth").Value==240 &&
                    minimap.Bounds==expandedBounds,"Settings in full-map mode show compact dimensions without shrinking full map");
                minimap.SetMinimapSize(new Size(280,260));
                Check(minimap.Bounds==expandedBounds && minimap.MinimapBounds.Size==new Size(280,260),
                    "Editing compact dimensions does not resize active full map");
                Call(window,"SetFullMap",false);
                Check(minimap.Size==new Size(280,260) && minimap.Location==compactBounds.Location,
                    "Closing full map restores chosen compact size and original position");
                File.WriteAllLines(Path.Combine(root,"settings.ini"),new[]{
                    "Welcomed=True","Language=en","Width=420","Height=340","ShowHuntingLegend=False","ShowGasStations=True",
                    "ShowCities=True","ShowCustomWaypoints=False","GridBorders=False",
                    "CopyInterval=3","PlayerConeColor=#123456","RouteHistoryColor=#E14579","AutoZoomMin=12","AutoZoomMax=4"});
                Call(window,"LoadSettings");
                Check(minimap.Size==new Size(420,340),"Existing users retain their saved minimap dimensions");
                Check(!(bool)Field(window,"showCustomWaypoints").GetValue(window) &&
                    !(bool)Field(window,"gridBorders").GetValue(window),"Old settings preserve active layer preferences");
                Check((int)Field(window,"copyIntervalMs").GetValue(window)==3000 &&
                    ((Color)Field(window,"playerConeColor").GetValue(window)).ToArgb()==ColorTranslator.FromHtml("#123456").ToArgb(),
                    "Legacy interval and player colour aliases remain compatible");
                Check((int)Field(window,"autoZoomMax").GetValue(window)==12,"Inverted saved zoom bounds are normalised");
                Check(((Color)Field(window,"routeHistoryColor").GetValue(window)).ToArgb()==ColorTranslator.FromHtml("#E14579").ToArgb(),"Saved route history colour loads independently of player and guidance colours");
                Field(window,"fullMapOpacity").SetValue(window,0);
                Field(window,"diagnosticMode").SetValue(window,false);
                try { Call(window,"SaveSettings"); }finally { Field(window,"diagnosticMode").SetValue(window,true); }
                Field(window,"routeHistoryColor").SetValue(window,Color.Black);Call(window,"LoadSettings");
                Check(((Color)Field(window,"routeHistoryColor").GetValue(window)).ToArgb()==ColorTranslator.FromHtml("#E14579").ToArgb(),"Route history colour survives a real settings save/load round trip");
                Check((int)Field(window,"fullMapOpacity").GetValue(window)==0,"Fully transparent tactical opacity survives settings save/load");
                string settingsFile=(string)Field(window,"settingsPath").GetValue(window);
                byte[] savedSettings=File.ReadAllBytes(settingsFile);
                window.WindowState=FormWindowState.Normal;Field(window,"diagnosticMode").SetValue(window,false);
                try {
                    using(var locked=new FileStream(settingsFile,FileMode.Open,FileAccess.Read,FileShare.Read))Call(window,"DismissSettings");
                    Check(window.WindowState==FormWindowState.Normal,"Legacy Settings remains open when Done cannot save");
                    Check(Convert.ToBase64String(File.ReadAllBytes(settingsFile))==Convert.ToBase64String(savedSettings),"Failed Settings dismissal preserves the saved profile");
                    Call(window,"DismissSettings");
                    Check(window.WindowState==FormWindowState.Minimized,"Legacy Settings can close after a successful save retry");
                } finally { Field(window,"diagnosticMode").SetValue(window,true); }
                Call(window,"BuildSettingsPanel");
                Control settings=(Control)Field(window,"bar").GetValue(window);
                var minimum=SettingNumber(settings,"AutoZoomMin");
                var maximum=SettingNumber(settings,"AutoZoomMax");
                minimum.Value=20;
                Check(maximum.Value==20 && (int)Field(window,"autoZoomMax").GetValue(window)==20,"Raising minimum updates maximum control and state");
                maximum.Value=5;
                Check(minimum.Value==5 && (int)Field(window,"autoZoomMin").GetValue(window)==5,"Lowering maximum updates minimum control and state");
                Field(window,"gridBorders").SetValue(window,true);
                Call(window,"BuildSettingsPanel");
                Check(((TacticalCheckBox)FindControl(settings,Localization.Get("GridBorders"))).Checked,"Rebuilt settings reflect sidebar layer changes");
                Position deathPosition=new Position { X=12345,Y=54321,Z=100,Yaw=0 };
                Field(window,"position").SetValue(window,new Position { X=-123456,Y=-54321,Z=100,Yaw=0 });
                Call(window,"SaveDeathMarker",deathPosition,true);
                var markerList=(List<MapZone>)Field(window,"zones").GetValue(window);
                MapZone deathMarker=markerList.Find(z=>z.IsDeathMarker);
                PointF expectedDeathPoint=MapWindow.ToMap(deathPosition);
                Check(deathMarker!=null && deathMarker.Points[0]==expectedDeathPoint,"Automatic marker uses captured death position rather than later respawn position");
                Check(ZoneStore.Load((string)Field(window,"customWaypointsPath").GetValue(window)).Exists(z=>z.IsDeathMarker && z.Points[0]==expectedDeathPoint),"Automatic death marker persists in current map waypoint file");
                var current=(List<MapZone>)Field(window,"zones").GetValue(window);
                var added=new List<MapZone>(current); added.Add(Zone("Must not commit"));
                var deleted=new List<MapZone>();
                string scopedZoneFile=(string)Field(window,"zonesPath").GetValue(window);
                using(var locked=new FileStream(scopedZoneFile,FileMode.Open,FileAccess.Read,FileShare.Read)) {
                    Check(!(bool)Call(window,"TryCommitZones",added,null),"Locked-file addition reports failure");
                    Check(Object.ReferenceEquals(current,Field(window,"zones").GetValue(window)),"Failed addition preserves live collection");
                    Check(!(bool)Call(window,"TryCommitZones",deleted,null),"Locked-file deletion reports failure");
                    Check(Object.ReferenceEquals(current,Field(window,"zones").GetValue(window)),"Failed deletion preserves live collection");
                }
                Call(window,"BeginCopyRequest");
                Field(window,"pending").SetValue(window,false); // timer consumed an early response
                Call(window,"CompleteCopyRequest",CopyResult.Sent);
                Check(!(bool)Field(window,"pending").GetValue(window),"Early clipboard response is not rearmed after chord completion");
                Call(window,"BeginCopyRequest"); Call(window,"CompleteCopyRequest",CopyResult.Cancelled);
                Check(!(bool)Field(window,"pending").GetValue(window),"Cancelled copy clears its pending request");

                RoadRouter.Instance.InitializeFromResource();
                var gate=typeof(RoadRouter).GetField("searchLock",Hidden).GetValue(RoadRouter.Instance);
                var target=Zone("A"); target.Points=new[]{new PointF(.6727f,.03878f)};
                Field(window,"searchTarget").SetValue(window,target);
                Monitor.Enter(gate);
                try {
                    Call(window,"UpdateRouteAsync",new PointF(.62767f,.63618f),target);
                    Field(window,"searchTarget").SetValue(window,Zone("B"));
                } finally { Monitor.Exit(gate); }
                PumpUntil(()=>!(bool)Field(window,"routeCalculating").GetValue(window));
                Check(Field(window,"activeRoute").GetValue(window)==null,"Superseded route completion cannot publish");
                Field(window,"searchTarget").SetValue(window,target);
                Monitor.Enter(gate);
                try { Call(window,"UpdateRouteAsync",new PointF(.62767f,.63618f),target); Field(window,"searchTarget").SetValue(window,null); }
                finally { Monitor.Exit(gate); }
                PumpUntil(()=>!(bool)Field(window,"routeCalculating").GetValue(window));
                Check(Field(window,"activeRoute").GetValue(window)==null,"Cleared route completion cannot publish");
            }

            Reject(()=>RoadRouter.Instance.LoadBinary(new BinaryReader(new MemoryStream(new byte[]{1}))),"Truncated road header rejected");
            byte[] badRoad=Binary(w=> { w.Write(Encoding.ASCII.GetBytes("ROAD")); w.Write(2u); w.Write(int.MaxValue); w.Write(1); w.Write(128); });
            Reject(()=>RoadRouter.Instance.LoadBinary(new BinaryReader(new MemoryStream(badRoad))),"Oversized road counts rejected before allocation");
            byte[] badPoi=Binary(w=> { w.Write(Encoding.ASCII.GetBytes("SCMP")); w.Write((ushort)1); w.Write((ushort)0); w.Write(-1); });
            Reject(()=>new ScumMapStore().ReadBinary(new MemoryStream(badPoi)),"Negative POI count rejected");
            byte[] nanPoi=Binary(w=> {
                w.Write(Encoding.ASCII.GetBytes("SCMP")); w.Write((ushort)1); w.Write((ushort)1);
                w.Write(1); w.Write((byte)1); w.Write((byte)'s'); w.Write((byte)1); w.Write((byte)'c');
                w.Write(0); w.Write(0); w.Write((byte)1); w.Write(1);
                w.Write(1); w.Write(1); w.Write(float.NaN); w.Write(.5f); w.Write((ushort)0);
            });
            Reject(()=>new ScumMapStore().ReadBinary(new MemoryStream(nanPoi)),"Non-finite POI coordinate rejected");

            string installDir=Path.Combine(root,"Unicode-é-%PATH%"); Directory.CreateDirectory(installDir);
            string installed=Path.Combine(installDir,"app.exe"), staged=installed+".update";
            File.WriteAllText(installed,"old"); File.WriteAllText(staged,"new");
            Reject(()=>UpdateInstaller.ReplaceAndLaunch(staged,installed,"wrong",path=>{}),"Updater rejects modified staging file");
            Check(File.ReadAllText(installed)=="old","Hash rejection retains installed executable");
            bool failed=false;
            try { UpdateInstaller.ReplaceAndLaunch(staged,installed,Hash(staged),path=> { throw new IOException("Simulated launch failure"); }); } catch(IOException) { failed=true; }
            Check(failed && File.ReadAllText(installed)=="old","Failed restart rolls back installation");
            File.WriteAllText(staged,"new");
            using(var locked=new FileStream(installed,FileMode.Open,FileAccess.Read,FileShare.Read)) {
                failed=false; try { UpdateInstaller.ReplaceAndLaunch(staged,installed,Hash(staged),path=>{}); } catch(IOException) { failed=true; }
                Check(failed,"Locked installation rejects update");
            }
            Check(File.ReadAllText(installed)=="old","Locked installation remains unchanged");
            bool launched=false;
            UpdateInstaller.ReplaceAndLaunch(staged,installed,Hash(staged),path=> { launched=path==installed; });
            Check(launched && File.ReadAllText(installed)=="new","Unicode and percent paths replace successfully without shell expansion");

            // These two owned executables only write a version marker and exit. The actual
            // helper exercises secure v3 readiness/commit, stable metadata and package replacement.
            // Parent=null describes a closed installation, so no running process can be targeted.
            File.Copy(args[0],installed,true);File.Copy(args[1],staged);
            Directory.CreateDirectory(UpdatePackage.AssetDirectory(staged));
            File.WriteAllText(Path.Combine(UpdatePackage.AssetDirectory(staged),"map-tiles.bin"),"owned map fixture");
            File.WriteAllText(Path.Combine(UpdatePackage.AssetDirectory(staged),"roads.bin"),"owned road fixture");
            string assetIdentity=UpdatePackage.AssetIdentity(staged);
            string replacementHash=Hash(staged),status=Path.Combine(root,"result.txt"),helperDirectory=null;
            Check(UpdateBootstrap.ReadStableVersion(installed)==new Version(1,2,4,0)
                && UpdateBootstrap.ReadStableVersion(staged)==new Version(1,2,10,0),
                "Owned updater fixtures contain authentic stable older/newer MiniMap metadata without interactive app code");
            UpdateInstaller.StartForTarget(staged,installed,status,null,true,start=> {
                Check(!start.UseShellExecute && start.Verb=="" && start.CreateNoWindow,
                    "Owned helper roundtrip never requests UAC or opens an interactive window");
                helperDirectory=start.WorkingDirectory;
                string prefix="-ApplyVerifiedUpdate ";
                Check(start.Arguments.StartsWith(prefix,StringComparison.Ordinal),"Real helper uses the verified-update entry point");
                string request=Encoding.UTF8.GetString(Convert.FromBase64String(start.Arguments.Substring(prefix.Length)));
                Check(Path.GetFullPath(request)==Path.Combine(helperDirectory,"request.bin") && Path.GetFileName(start.FileName)=="Updater.exe",
                    "Real helper reads its binary request from the private update directory");
                using(var reader=new BinaryReader(File.OpenRead(request))) {
                    Check(reader.ReadString()=="SCUM-MiniMap-update-v3" && reader.ReadInt32()==0 && reader.ReadInt64()==0,
                        "Secure helper handoff identifies a closed owned fixture rather than any running application");
                    Check(reader.ReadString()==staged && reader.ReadString()==installed && reader.ReadString()==status,
                        "Unicode and percent paths round-trip unchanged through the secure binary request");
                    Check(reader.ReadString()==replacementHash && reader.ReadString()==Hash(installed) && reader.ReadString()==Hash(start.FileName)
                        && reader.ReadString()==assetIdentity && reader.BaseStream.Position==reader.BaseStream.Length,
                        "Secure helper handoff pins replacement, original, helper and asset identity with no trailing request data");
                }
                Check(!File.Exists(request+".commit"),"Caller has not approved installation before helper readiness");
                return System.Diagnostics.Process.Start(start);
            });
            string launchMarker=Path.Combine(installDir,"started.txt");
            PumpUntil(()=> { try { return File.Exists(launchMarker) && File.ReadAllText(launchMarker).Contains("1.2.10"); }catch(IOException) { return false; } });
            Check(File.ReadAllText(Path.Combine(installDir,"assets","map-tiles.bin"))=="owned map fixture"
                && File.ReadAllText(Path.Combine(installDir,"assets","roads.bin"))=="owned road fixture",
                "Real helper installs both verified package assets before restarting the owned fixture");
            PumpUntil(()=> { try { return File.Exists(status) && File.ReadAllText(status).StartsWith("Update installed"); }catch(IOException) { return false; } });
            Check(Hash(installed)==replacementHash,"Real helper commits the exact verified replacement executable bytes");
            Check(File.ReadAllText(status).StartsWith("Update installed"),"Helper records success after starting the replacement executable");
            PumpUntil(()=>UpdateInstaller.CleanupHelper(status));
            Check(!File.Exists(status+".helper") && !Directory.Exists(helperDirectory),"Completed v2 helper and request files are safely removed");
            string[] launchRecords=File.ReadAllLines(launchMarker);
            Check(launchRecords.Length==1 && launchRecords[0]=="1.2.10","Real helper starts the new owned fixture exactly once and never launches the old fixture");
            foreach(AppLanguage language in Enum.GetValues(typeof(AppLanguage))) {
                Localization.Current=language;
                Check(Localization.T("PoiSectionSummary","A",2,3)!="PoiSectionSummary","POI section translated: "+language);
                Check(Localization.Get("ResetDefaultMapConfirm")!="ResetDefaultMapConfirm" &&
                    Localization.Get("ResetDefaultMapDone")!="ResetDefaultMapDone" &&
                    Localization.T("MapResetFailed","test error").Contains("test error"),
                    "Reset-map messages resolve and format: "+language);
            }
            Console.WriteLine("Passed "+count+" audit regression checks."); return 0;
        } catch(Exception ex) { Console.Error.WriteLine(ex); return 1; }
        finally {
            // This directory was created by this harness under the system temp directory.
            try { Directory.Delete(root,true); } catch(IOException) {} catch(UnauthorizedAccessException) {}
        }
    }
}
