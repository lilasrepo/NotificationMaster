namespace NotificationMaster;

internal partial class ConfigGui
{
    internal void DrawCutsceneConfig()
    {
        if(ImGui.Checkbox(TcLoc.L("Enable"), ref p.cfg.cutscene_Enable))
        {
            CutsceneEnded.Setup(p.cfg.cutscene_Enable, p);
        }
        if(p.cfg.cutscene_Enable)
        {
            ImGui.Text(TcLoc.T("When cutscene ends do the following if FFXIV is running in background:"));
            ImGui.Checkbox(TcLoc.L("Show tray notification"), ref p.cfg.cutscene_ShowToastNotification);
            ImGui.Checkbox(TcLoc.L("Flash taskbar icon"), ref p.cfg.cutscene_FlashTrayIcon);
            ImGui.Checkbox(TcLoc.L("Bring FFXIV to foreground"), ref p.cfg.cutscene_AutoActivateWindow);
            ImGui.Checkbox(TcLoc.L("Execute actions even if game is active"), ref p.cfg.cutscene_AlwaysExecute);
            ForegroundWarning(p.cfg.cutscene_AutoActivateWindow);
            DrawSoundSettings(ref p.cfg.cutscene_SoundSettings);
            ImGui.Text(TcLoc.T("Zone locking:"));
            ImGui.Checkbox(TcLoc.L("Only trigger in MSQ roulette dungeons"), ref p.cfg.cutscene_OnlyMSQ);
            DrawHttpMaster(p.cfg.cutscene_HttpRequests, ref p.cfg.cutscene_HttpRequestsEnable,
                "None available");
        }
    }
}
