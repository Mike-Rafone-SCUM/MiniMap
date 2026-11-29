using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScumMiniMap {

    sealed class ShortcutCaptureDialog:Form {
        readonly Func<int,int,string> validate;
        readonly Label instruction;
        internal int CapturedKey { get; private set; }
        internal int CapturedScanCode { get; private set; }
        internal ShortcutCaptureDialog(string title,Func<int,int,string> validate) {
            this.validate=validate;
            Text=Localization.T("ShortcutTitle",title);
            StartPosition=FormStartPosition.CenterParent;
            FormBorderStyle=FormBorderStyle.FixedDialog;
            MaximizeBox=false; MinimizeBox=false; ShowInTaskbar=false;
            ClientSize=new Size(460,150);
            RightToLeft=Localization.Current==AppLanguage.Arabic?RightToLeft.Yes:RightToLeft.No;
            instruction=new Label { Text=Localization.Get("ShortcutPrompt"),Dock=DockStyle.Fill,Padding=new Padding(12) };
            Controls.Add(instruction);
            Button unbind=new Button { Text=Localization.Get("ControlUnbind"),Dock=DockStyle.Bottom,Height=32 };
            unbind.Click+=(s,e)=> {
                string error=validate(0,0);
                if(error!=null) { instruction.Text=error; return; }
                CapturedKey=0; CapturedScanCode=0; DialogResult=DialogResult.OK;
            };
            Controls.Add(unbind);
            OverlayTheme.Style(this);
        }
        protected override bool ProcessCmdKey(ref Message msg,Keys keyData) {
            if((keyData&Keys.KeyCode)==Keys.Escape) { DialogResult=DialogResult.Cancel; return true; }
            if((keyData&Keys.Modifiers)!=Keys.None) { instruction.Text=Localization.Get("ShortcutSingleKey")+"\n"+Localization.Get("ShortcutCancel"); return true; }
            int key=(int)(keyData&Keys.KeyCode);
            int scan;
            if(!PhysicalKeyCapture.TryGet(key,out scan)) { instruction.Text=Localization.Get("ShortcutRetry")+"\n"+Localization.Get("ShortcutCancel"); return true; }
            string error=validate(key,scan);
            if(error!=null) { instruction.Text=error+"\n"+Localization.Get("ShortcutCancel"); return true; }
            CapturedKey=key; CapturedScanCode=scan; DialogResult=DialogResult.OK;
            return true;
        }
    }

    public sealed partial class MapWindow {
        // Keep the main window minimized for a persistent taskbar button while the overlay runs.
        bool SettingsVisible { get { return Visible && WindowState!=FormWindowState.Minimized; } }
        bool taskbarMinimized;
        int fieldConsoleSettingsTab;
        void BuildFieldConsoleSettingsTabs() {
            var original=new List<Control>();foreach(Control control in bar.Controls)original.Add(control);
            WpfCaptureSettings(original);
            bar.Controls.Clear();bar.AutoScroll=false;
            var view=new FieldConsoleSettingsView(original,fieldConsoleSettingsTab,index=>fieldConsoleSettingsTab=index);
            EventHandler resize=(sender,args)=> { if(!view.IsDisposed)view.Size=new Size(Math.Max(390,bar.ClientSize.Width-bar.Padding.Horizontal-4),Math.Max(180,bar.ClientSize.Height-bar.Padding.Vertical-4)); };
            bar.SizeChanged+=resize;view.Disposed+=(sender,args)=>bar.SizeChanged-=resize;bar.Controls.Add(view);resize(null,EventArgs.Empty);
        }

        void AddShortcutSettings(FlowLayoutPanel panel) {
            panel.Controls.Add(new Label { Text=Localization.Get("ShortcutHeading"),Width=365,Height=40 });
            foreach(var action in AppControlBindings.AllActions) {
                var selected=action;
                AddShortcutButton(panel,Localization.Get(AppControlBindings.LabelKey(selected)),
                    ()=>AppControlKey(selected),()=>AppControlScanCode(selected),
                    (key,scan)=> {
                        var bindings=CurrentAppControls();
                        bindings.Set(selected,key,scan);
                        ApplyAppControls(bindings);
                    },(key,scan)=>AppControlBindingError(selected,key,scan));
            }
            panel.Controls.Add(new Label { Text=Localization.Get("ShortcutPhysicalHelp"),Width=365,Height=64 });
            AddCheck(panel,Localization.Get("AutomaticDeathMarkers"),automaticDeathMarkers,SetAutomaticDeathMarkers);
        }

        void AddShortcutButton(FlowLayoutPanel panel,string title,Func<int> read,Func<int> readScan,Action<int,int> write,Func<int,int,string> bindingValidator=null) {
            Panel row=new Panel { Width=365,Height=48,BackColor=OverlayTheme.Background,Margin=new Padding(0,0,0,4) };
            Label name=new Label { Text=title,Location=new Point(0,0),Size=new Size(220,46),TextAlign=ContentAlignment.MiddleLeft,Font=OverlayTheme.UiFont(12),ForeColor=OverlayTheme.Ink };
            Button button=new FieldConsoleButton { Text=PhysicalKeyCapture.KeyName(read()),Location=new Point(240,6),Size=new Size(118,36),AccessibleName=title };
            row.Controls.Add(name);row.Controls.Add(button);
            button.Click+=(s,e)=> {
                shortcutCaptureOpen=true;
                Native.CancelActiveCopy();
                try {
                    using(var capture=new ShortcutCaptureDialog(title,bindingValidator??((key,scan)=>ShortcutBindingError(key,read(),scan,readScan())))) {
                        if(RunUiModal(() => capture.ShowDialog(this))!=DialogResult.OK) return;
                        write(capture.CapturedKey,capture.CapturedScanCode);
                        button.Text=PhysicalKeyCapture.KeyName(read());
                        fallbackKeysArmed=false;
                    }
                } finally { shortcutCaptureOpen=false; }
            };
            panel.Controls.Add(row);
        }

        static bool ValidShortcutKey(int key) {
            return key==0 || AppControlBindings.ValidKey(key);
        }

        string ShortcutBindingError(int key,int previous,int scan,int previousScan) {
            if(!ValidShortcutKey(key)) return Localization.Get("ShortcutReserved");
            var bindings=CurrentAppControls();
            foreach(var action in AppControlBindings.AllActions) {
                if(bindings.Key(action)==previous || PhysicalKeyCapture.SameBinding(previous,previousScan,bindings.Key(action),bindings.ScanCode(action))) {
                    bindings.Set(action,key,scan);
                    return bindings.BindingError(scumMapKey,scumMapScanCode,scumChatKey,scumChatScanCode,scumCopyKey,scumCopyScanCode);
                }
            }
            return Localization.Get("ShortcutConflict");
        }
        void HandleTaskbarRestore(object sender,EventArgs args) {
            if(WindowState==FormWindowState.Minimized) { taskbarMinimized=true; return; }
            if(!taskbarMinimized || WindowState!=FormWindowState.Normal) return;
            taskbarMinimized=false;
            if(diagnosticMode || panelOpening || closing || !IsHandleCreated) return;
            BeginInvoke(new Action(()=> {
                if(closing || IsDisposed || WindowState!=FormWindowState.Normal) return;
                BuildSettingsPanel();
                ShowSettings();
            }));
        }

        void AddCheck(FlowLayoutPanel panel,string text,bool value,Action<bool> changed) {



            TacticalCheckBox box = new TacticalCheckBox { Text = text, Checked = value, Width = 365, Margin = new Padding(0, 2, 0, 2) };



            box.CheckedChanged+=(s,e)=> { changed(box.Checked); SettingsChanged(); }; panel.Controls.Add(box);



        }



        NumericUpDown AddNumber(FlowLayoutPanel panel,string text,int min,int max,int value,Action<int> changed) {



            FlowLayoutPanel row=new FlowLayoutPanel { Width=365,Height=31 };



            row.Controls.Add(new Label { Text=text,Width=220,Padding=new Padding(0,5,0,0) });



            NumericUpDown number=new NumericUpDown { Minimum=min,Maximum=max,Value=value,Width=100 };



            number.ValueChanged+=(s,e)=> { changed((int)number.Value); SettingsChanged(); }; row.Controls.Add(number); panel.Controls.Add(row); return number;



        }



        void InvalidateFullMapSidebar() { fullMapSidebarRevision++; }



        void SettingsChanged() { wpfZoneRevision++;terrainKey=null; lastFrameKey=null; cachedLocationAnchors=null; locationDescriptionRevision++; InvalidateFullMapSidebar(); saveAfter=DateTime.UtcNow.AddMilliseconds(700); }



        static bool IsCustomWaypointZone(MapZone zone) {



            // Saved custom zones are polygons; saved waypoints are the cyan, single-point



            // entries created by Insert or the full-map context menu.



            return zone!=null && zone.Points!=null && zone.Points.Length==1;



        }







        static int ReadCopyInterval(int value,bool legacy) {



            // Legacy settings store seconds; current settings allow 250 ms tracking.



            if(legacy) return value<=1?1000:Math.Min(10,value)*1000;



            return Math.Max(Program.MinimumCopyIntervalMs,Math.Min(10000,value));



        }



        void LoadSettings() {



            try {



                if(!File.Exists(settingsPath)) {



                    isFirstLaunch = true;



                    Localization.DetectSystemLanguage();



                    SaveSettings();



                    return;



                }



                // Legacy settings contain only a virtual key. Never reuse a scan code from a previous load.
                scumCopyScanCode=0;
                scumMapScanCode=0; scumChatScanCode=0;
                appControls=new AppControlBindings();
                settingsShortcutKey=0x24; pinShortcutKey=0x2D; searchShortcutKey=0x2E;
                settingsShortcutScanCode=0; pinShortcutScanCode=0; searchShortcutScanCode=0;
                string[] lines;



                try { lines=File.ReadAllLines(settingsPath); }



                catch(IOException) { return; }



                catch(UnauthorizedAccessException) { return; }
                try { string versionFile=settingsPath+".version"; updateResetPending=!File.Exists(versionFile) || File.ReadAllText(versionFile).Trim()!=VersionString; } catch { updateResetPending=true; }



                bool foundWelcomed=false, foundLanguage=false, foundTrackingRevision=false;
                string embeddedSettingsVersion=null;



                int width=savedWidth,height=savedHeight,left=overlay!=null?overlay.Left:savedLeft,top=overlay!=null?overlay.Top:savedTop;



                foreach(string line in lines) {



                    try {



                        if(string.IsNullOrEmpty(line)) continue;



                        int eqIdx=line.IndexOf('=');



                        if(eqIdx<1 || eqIdx>=line.Length-1) continue;



                        string key=line.Substring(0,eqIdx).Trim();



                        string val=line.Substring(eqIdx+1).Trim();



                        if(string.IsNullOrEmpty(key) || string.IsNullOrEmpty(val)) continue;

                        if(key=="SettingsVersion") { embeddedSettingsVersion=val;continue; }



                        int n; bool b; float z;



                        if((key=="TrackingRevision" && val=="1") || (Program.IsTestBuild && key=="TestTrackingRevision" && val=="2")) { foundTrackingRevision=true; continue; }
                        if(key=="VoiceEnabled") { bool enabled; if(bool.TryParse(val,out enabled)) voiceEnabled=enabled; continue; }
                        if(key=="VoiceName") { if(val==Path.GetFileName(val)) voiceName=val; continue; }
                        if(key=="VoiceVolume") { int volume; if(int.TryParse(val,out volume)) voiceVolume=Math.Max(0,Math.Min(100,volume)); continue; }
                        if(key=="SuppressCopyKeyReminder") { if(bool.TryParse(val,out b)) suppressCopyKeyReminder=b; continue; }
                        if(key=="Welcomed") { foundWelcomed=true; continue; }
                        if(key=="OnboardingVersion") { wpfOnboardingVersion=val;continue; }
                        if(key=="HideOnboardingGuide") { if(bool.TryParse(val,out b))hideOnboardingGuide=b;continue; }
                        if(key=="RouteMode") { RoadRouteMode mode;if(Enum.TryParse(val,out mode)&&Enum.IsDefined(typeof(RoadRouteMode),mode))wpfRouteMode=mode;continue; }
                        if(key=="ManualMapPlacement") { if(bool.TryParse(val,out b))WpfManualMap=b;continue; }
                        if(key=="MapPlacementBounds") { var parts=val.Split(',');int x,y,w,h;if(parts.Length==4&&int.TryParse(parts[0],out x)&&int.TryParse(parts[1],out y)&&int.TryParse(parts[2],out w)&&int.TryParse(parts[3],out h)&&x>=-100000&&x<=100000&&y>=-100000&&y<=100000&&w>=640&&w<=32768&&h>=420&&h<=32768)WpfMapBounds=new Rectangle(x,y,w,h);continue; }
                        if(key=="RotateMinimap") { if(bool.TryParse(val,out b))wpfRotateMap=b;continue; }
                        if(key=="PoiClustering") { if(bool.TryParse(val,out b))wpfPoiClustering=b;continue; }
                        if(key=="AdminToolsEnabled") { if(bool.TryParse(val,out b))adminToolsEnabled=b;continue; }
                        if(key=="AdminPanelDismissed") { adminPanelDismissedForFullMap=false;continue; }



                        if(key=="Language") { Localization.SetLanguage(val); foundLanguage=true; continue; }



                        if(bool.TryParse(val,out b)) {
                            if(key=="AutomaticDeathMarkers") automaticDeathMarkers=b;



                            switch(key) { case "LocationHistory":locationHistory=b;break;case "LocationHistoryTimestamps":locationHistoryTimestamps=b;break;case "GridLabels":gridLabels=b;break;case "GridBorders":gridBorders=b;break;case "ShowStatus":showStatus=b;break;case "ShowZones":showZones=b;break;case "AutoZoom":autoZoom=b;break;case "ShowHeading":showHeading=b;break;case "ShowCompass":showCompass=b;break;case "ZoneChime":zoneChime=b;break;case "ShowCustomWaypoints":showCustomWaypoints=b;break;case "ShowScumMap":showScumMap=b;break;case "ShowZoneLabels":showZoneLabels=b;break;case "SmartLabelLod":smartLabelLod=b;break;case "SidebarWildlifeExpanded":sidebarWildlifeExpanded=b;break;case "SidebarZonesExpanded":sidebarZonesExpanded=b;break; }
                        }
                        if(key=="DisabledZoneLayers") {
                            disabledZoneLayers.Clear();
                            if(!string.IsNullOrWhiteSpace(val)) {
                                foreach(string dl in val.Split(new[]{',',';'}, StringSplitOptions.RemoveEmptyEntries)) {
                                    string trimmed = dl.Trim();
                                    if(!string.IsNullOrEmpty(trimmed)) disabledZoneLayers.Add(trimmed);
                                }
                            }
                        }
                        if(key=="DisabledWpfZones") { disabledWpfZones.Clear();foreach(string id in val.Split(new[]{';'},StringSplitOptions.RemoveEmptyEntries))disabledWpfZones.Add(id); }
                        if(key=="ScumMapDisabledCats") {
                            if(scumMap!=null) scumMap.ApplyDisabledCategoriesString(val);
                            else pendingDisabledCats=val;
                        }



                        if(key=="StatusPos") { statusPos=val=="Above"?"Above":"Below"; }



                        if(key=="Shape") { overlayShape=val=="Circle"?"Circle":"Square"; }
                        if(key=="PlayerColor" || key=="PlayerConeColor") {
                            try {
                                if(val.StartsWith("#")) playerConeColor = ColorTranslator.FromHtml(val);
                                else if(int.TryParse(val, out n)) playerConeColor = Color.FromArgb(n);
                            } catch {}
                            continue;
                        }
                        if(key=="RouteColor") {
                            try {
                                if(val.StartsWith("#")) routeGuidanceColor = ColorTranslator.FromHtml(val);
                                else if(int.TryParse(val, out n)) routeGuidanceColor = Color.FromArgb(n);
                            } catch {}
                            continue;
                        }
                        if(key=="RouteHistoryColor") {
                            try { if(val.StartsWith("#"))routeHistoryColor=ColorTranslator.FromHtml(val);else if(int.TryParse(val,out n))routeHistoryColor=Color.FromArgb(n); }catch {}
                            continue;
                        }
                        if(key=="WpfDefaultsRevision"&&int.TryParse(val,out n)) { wpfDefaultsRevision=n;continue; }



                        if(int.TryParse(val,out n)) {
                            foreach(var action in AppControlBindings.AllActions) {
                                string prefix="AppControl"+action;
                                if(key==prefix+"Key" || key==prefix+"ScanCode") {
                                    var loadedControl=CurrentAppControls();
                                    loadedControl.Set(action,key==prefix+"Key"?n:AppControlKey(action),
                                        key==prefix+"ScanCode"?n:AppControlScanCode(action));
                                    StoreAppControls(loadedControl);
                                }
                            }

                            if(key=="SettingsShortcutKey" && ValidShortcutKey(n)) settingsShortcutKey=n;
                            if(key=="PinShortcutKey" && ValidShortcutKey(n)) pinShortcutKey=n;
                            if(key=="SearchShortcutKey" && ValidShortcutKey(n)) searchShortcutKey=n;
                            if(key=="SettingsShortcutScanCode" && PhysicalKeyCapture.Valid(n)) settingsShortcutScanCode=n;
                            if(key=="PinShortcutScanCode" && PhysicalKeyCapture.Valid(n)) pinShortcutScanCode=n;
                            if(key=="SearchShortcutScanCode" && PhysicalKeyCapture.Valid(n)) searchShortcutScanCode=n;
                            if(key=="ScumCopyScanCode" && PhysicalKeyCapture.Valid(n)) scumCopyScanCode=n;
                            if(key=="ScumMapScanCode" && PhysicalKeyCapture.Valid(n)) scumMapScanCode=n;
                            if(key=="ScumChatScanCode" && PhysicalKeyCapture.Valid(n)) scumChatScanCode=n;



                            switch(key) { case "LocationHistoryMinutes":locationHistoryMinutes=Math.Max(1,Math.Min(240,n));break;case "Width":width=Math.Max(240,Math.Min(800,n));break;case "Height":height=Math.Max(240,Math.Min(800,n));break;case "Left":left=n;break;case "Top":top=n;break;case "Opacity":mapOpacity=Math.Max(30,Math.Min(100,n));break;case "FullMapOpacity":fullMapOpacity=Math.Max(0,Math.Min(100,n));break;case "GridOpacity":gridOpacity=Math.Max(0,Math.Min(100,n));break;case "LabelSize":labelSize=Math.Max(6,Math.Min(24,n));break;case "MaxZoom":maxZoom=Math.Max(4,Math.Min(32,n));break;case "AutoZoomMin":autoZoomMin=Math.Max(1,Math.Min(32,n));break;case "AutoZoomMax":autoZoomMax=Math.Max(1,Math.Min(32,n));break;case "ZoomStep":zoomStepPercent=Math.Max(10,Math.Min(100,n));break;case "CopyInterval":copyIntervalMs=ReadCopyInterval(n,true);break;case "CopyIntervalMs":copyIntervalMs=ReadCopyInterval(n,false);break;case "ScumMapKey":if(n>0&&n<256)scumMapKey=n;break;case "ScumChatKey":if(n>0&&n<256)scumChatKey=n;break;case "ScumCopyModifierKey":if(n==0||PhysicalKeyCapture.IsModifierKey(n))scumCopyModifierKey=n;break;case "ScumCopyKey":if(n>0&&n<256&&!PhysicalKeyCapture.IsModifierKey(n))scumCopyKey=n;break; }



                        }



                        if(key=="Zoom" && float.TryParse(val,NumberStyles.Float,CultureInfo.InvariantCulture,out z) && !float.IsNaN(z) && !float.IsInfinity(z)) { zoom=Math.Max(1,Math.Min(maxZoom,z)); targetZoom=zoom; }



                    } catch { /* skip malformed line */ }



                }



                // New saves carry their version in the atomically replaced settings file.
                // Older profiles still use the legacy sidecar read above.
                if(embeddedSettingsVersion!=null) updateResetPending=embeddedSettingsVersion!=VersionString;

                // Upgrade the old one-second default once; retain slower custom intervals.
                copyIntervalMs=Program.UpgradeCopyInterval(copyIntervalMs,foundTrackingRevision);
                if(!foundWelcomed) isFirstLaunch=true;



                if(!foundLanguage) Localization.DetectSystemLanguage();



                if(PhysicalKeyCapture.SameBinding(scumMapKey,scumMapScanCode,scumChatKey,scumChatScanCode)) {



                    // A malformed or hand-edited config must not make the map key permanently



                    // indistinguishable from the chat key.



                    scumMapKey=0x4D;



                    scumChatKey=0x54;
                    scumMapScanCode=0; scumChatScanCode=0;



                }



                if(scumCopyModifierKey!=0 && !PhysicalKeyCapture.IsModifierKey(scumCopyModifierKey)) scumCopyModifierKey=Program.DefaultCopyModifierKey;



                if(scumCopyKey<=0 || scumCopyKey>=256 || PhysicalKeyCapture.IsModifierKey(scumCopyKey)) scumCopyKey=Program.DefaultCopyKey;
                if(!PhysicalKeyCapture.Valid(scumCopyScanCode)) scumCopyScanCode=0;
                if(!PhysicalKeyCapture.Valid(scumMapScanCode)) scumMapScanCode=0;
                if(!PhysicalKeyCapture.Valid(scumChatScanCode)) scumChatScanCode=0;
                if(!PhysicalKeyCapture.Valid(settingsShortcutScanCode)) settingsShortcutScanCode=0;
                if(!PhysicalKeyCapture.Valid(pinShortcutScanCode)) pinShortcutScanCode=0;
                if(!PhysicalKeyCapture.Valid(searchShortcutScanCode)) searchShortcutScanCode=0;
                var loadedBindings=CurrentAppControls();
                loadedBindings.Sanitize(scumMapKey,scumMapScanCode,scumChatKey,scumChatScanCode,scumCopyKey,scumCopyScanCode);
                StoreAppControls(loadedBindings);
                controlBindingRevision++;
                fallbackKeysArmed=false;
                autoZoomMax=Math.Max(autoZoomMin,autoZoomMax);
                zoom=Math.Max(1,Math.Min(maxZoom,zoom)); targetZoom=zoom;
                savedWidth=width; savedHeight=height; savedLeft=left; savedTop=top;



                if(overlay!=null) {



                    overlay.Size=new Size(width,height);



                    try {



                        Rectangle area=Screen.FromPoint(new Point(left,top)).WorkingArea;



                        overlay.Location=new Point(Math.Max(area.Left,Math.Min(area.Right-width,left)),Math.Max(area.Top,Math.Min(area.Bottom-height,top)));



                    } catch { /* default position if screen detection fails */ }



                }



            } catch { /* catch-all: proceed with defaults on any unexpected error */ }



        }



        bool SaveSettings() {



            if(diagnosticMode)return true;



            saveAfter=DateTime.MaxValue;
            Rectangle minimapBounds=overlay!=null?overlay.MinimapBounds:new Rectangle(savedLeft,savedTop,savedWidth,savedHeight);



            try { var settingsLines=new List<string>(new string[]{"Welcomed=True","SettingsVersion="+VersionString,"TrackingRevision=1","LocationHistory="+locationHistory,"LocationHistoryTimestamps="+locationHistoryTimestamps,"LocationHistoryMinutes="+locationHistoryMinutes,"SuppressCopyKeyReminder="+suppressCopyKeyReminder,"VoiceEnabled="+voiceEnabled,"VoiceName="+voiceName,"VoiceVolume="+voiceVolume,"Language="+Localization.CurrentCode,"GridLabels="+gridLabels,"GridBorders="+gridBorders,"GridOpacity="+gridOpacity,"ShowZones="+showZones,"LabelSize="+labelSize,"Shape="+overlayShape,"ShowHeading="+showHeading,"ShowCompass="+showCompass,"ZoneChime="+zoneChime,"CopyIntervalMs="+copyIntervalMs,"AutoZoom="+autoZoom,"AutoZoomMin="+autoZoomMin,"AutoZoomMax="+autoZoomMax,"ShowStatus="+showStatus,"StatusPos="+statusPos,"Opacity="+mapOpacity,"FullMapOpacity="+fullMapOpacity,"Width="+minimapBounds.Width,"Height="+minimapBounds.Height,"Left="+minimapBounds.Left,"Top="+minimapBounds.Top,"Zoom="+zoom.ToString(CultureInfo.InvariantCulture),"MaxZoom="+maxZoom,"ZoomStep="+zoomStepPercent,"ScumMapKey="+scumMapKey,"ScumChatKey="+scumChatKey,"ScumCopyModifierKey="+scumCopyModifierKey,"ScumCopyKey="+scumCopyKey,"ShowCustomWaypoints="+showCustomWaypoints,"ShowScumMap="+showScumMap,"ScumMapDisabledCats="+(scumMap!=null?scumMap.GetDisabledCategoriesString():""),"ShowZoneLabels="+showZoneLabels,"SmartLabelLod="+smartLabelLod,"SidebarWildlifeExpanded="+sidebarWildlifeExpanded,"SidebarZonesExpanded="+sidebarZonesExpanded,"DisabledZoneLayers="+string.Join(";",disabledZoneLayers),"RouteColor="+ColorTranslator.ToHtml(routeGuidanceColor),"PlayerColor="+ColorTranslator.ToHtml(playerConeColor)});



                settingsLines.Add("ScumCopyScanCode="+scumCopyScanCode+Environment.NewLine+"ScumMapScanCode="+scumMapScanCode+Environment.NewLine+"ScumChatScanCode="+scumChatScanCode+Environment.NewLine);
                settingsLines.Add("AutomaticDeathMarkers="+automaticDeathMarkers+Environment.NewLine);
                settingsLines.Add("RouteMode="+wpfRouteMode);
                settingsLines.Add("ManualMapPlacement="+WpfManualMap);
                settingsLines.Add("MapPlacementBounds="+string.Join(",",new[]{WpfMapBounds.X,WpfMapBounds.Y,WpfMapBounds.Width,WpfMapBounds.Height}));
                settingsLines.Add("RotateMinimap="+wpfRotateMap+Environment.NewLine);
                settingsLines.Add("OnboardingVersion="+wpfOnboardingVersion);
                settingsLines.Add("HideOnboardingGuide="+hideOnboardingGuide);
                settingsLines.Add("PoiClustering="+wpfPoiClustering+Environment.NewLine);
                settingsLines.Add("AdminToolsEnabled="+adminToolsEnabled+Environment.NewLine+"AdminPanelDismissed="+adminPanelDismissedForFullMap+Environment.NewLine);
                settingsLines.AddRange(new[]{"WpfDefaultsRevision="+wpfDefaultsRevision,"FullMapOpacity="+fullMapOpacity,"RouteHistoryColor="+ColorTranslator.ToHtml(routeHistoryColor),"SettingsShortcutKey="+settingsShortcutKey,"PinShortcutKey="+pinShortcutKey,"SearchShortcutKey="+searchShortcutKey,"SettingsShortcutScanCode="+settingsShortcutScanCode,"PinShortcutScanCode="+pinShortcutScanCode,"SearchShortcutScanCode="+searchShortcutScanCode});
                settingsLines.AddRange(new[]{"DisabledWpfZones="+string.Join(";",disabledWpfZones)});
                foreach(var action in AppControlBindings.AllActions) {
                    // Preserve legacy keys for the first three actions; new actions have stable names.
                    if(action==AppControlAction.Settings || action==AppControlAction.AddWaypoint || action==AppControlAction.Search) continue;
                    settingsLines.AddRange(new[]{"AppControl"+action+"Key="+AppControlKey(action),"AppControl"+action+"ScanCode="+AppControlScanCode(action)});
                }
                File.WriteAllLines(settingsPath+".tmp",settingsLines);
                if(File.Exists(settingsPath)) File.Replace(settingsPath+".tmp",settingsPath,settingsPath+".bak"); else File.Move(settingsPath+".tmp",settingsPath);
                // Retain a best-effort sidecar for older builds. Its failure must
                // not report a failed save after the primary file has committed.
                try { File.WriteAllText(settingsPath+".version",VersionString); }
                catch(IOException) {} catch(UnauthorizedAccessException) {}
            }



            catch(IOException) { note=Localization.Get("NoteSettingsSaveFail");return false; } catch(UnauthorizedAccessException) { note=Localization.Get("NoteSettingsSaveFail");return false; }


            return true;
        }



        readonly GameFocusReturn settingsFocus=new GameFocusReturn();



        bool panelOpening;
        bool layoutSettingsRequested;

        void FocusLayoutSettings() {
            if(!layoutSettingsRequested || widthOption==null) return;
            layoutSettingsRequested=false;
            bar.ScrollControlIntoView(widthOption.Parent);
            widthOption.Focus();
        }



        void DismissSettings() {



            if(!SaveSettings())return;
            WindowState=FormWindowState.Minimized; settingsFocus.Restore();



            resumeAfter=DateTime.UtcNow.AddMilliseconds(400);



        }



        async void ShowSettings() {
            if(WpfFieldConsoleRuntime.Active!=null) { WpfFieldConsoleRuntime.Active.Handle(AppControlAction.Settings);return; }
            if(panelOpening || searchOpen) return;
            PrepareUiInput();
            if(SettingsVisible) {



                Height=Math.Min(640,Screen.FromControl(overlay).WorkingArea.Height - 40);



                OverlayTheme.Anchor(this,overlay);



                BringToFront();



                Activate();



                Native.ForceForeground(Handle);

                FocusLayoutSettings();



                return;



            }



            panelOpening=true;



            lastHomeAction=DateTime.UtcNow;



            settingsFocus.Capture();



            try {



                while(Native.CopyInProgress) await Task.Delay(5);



                if(closing || IsDisposed) return;



                Height=Math.Min(640,Screen.FromControl(overlay).WorkingArea.Height - 40);



                OverlayTheme.Anchor(this,overlay);



                BuildSettingsPanel();
                WindowState=FormWindowState.Normal;
                Show();
                FocusLayoutSettings();



                BringToFront();



                Activate();



                Native.ForceForeground(Handle);



            } finally { panelOpening=false; }



        }

    }

}
