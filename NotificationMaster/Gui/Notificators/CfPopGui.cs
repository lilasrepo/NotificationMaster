namespace NotificationMaster;

internal partial class ConfigGui
{
    internal void DrawCfPopConfig()
    {
        if(ImGui.Checkbox(TcLoc.L("Enable"), ref p.cfg.cfPop_Enable))
        {
            CfPop.Setup(p.cfg.cfPop_Enable, p);
        }
        if(p.cfg.cfPop_Enable)
        {
            ImGui.Text(TcLoc.T("When duty pops, do the following if FFXIV is running in background:"));
            ImGui.Checkbox(TcLoc.L("Show tray notification"), ref p.cfg.cfPop_ShowToastNotification);
            ImGui.Checkbox(TcLoc.L("Flash taskbar icon"), ref p.cfg.cfPop_FlashTrayIcon);
            ImGui.Checkbox(TcLoc.L("Bring FFXIV to foreground"), ref p.cfg.cfPop_AutoActivateWindow);
            ImGui.Checkbox(TcLoc.L("Execute actions even if game is active"), ref p.cfg.cfPop_AlwaysExecute);
            ForegroundWarning(p.cfg.cfPop_AutoActivateWindow);
            DrawSoundSettings(ref p.cfg.cfPop_SoundSettings);
            ImGui.Checkbox(TcLoc.L("Repeat in 30 seconds if invitation still not accepted"), ref p.cfg.cfPop_NotifyIn30);
            if(p.cfg.cfPop_NotifyIn30)
            {
                ImGui.Indent();
                ImGui.Checkbox(TcLoc.L("Only notify when 15 seconds are left"), ref p.cfg.cfPop_NotifyOnlyIn30);
                ImGui.Unindent();
            }
            DrawHttpMaster(p.cfg.cfPop_HttpRequests, ref p.cfg.cfPop_HttpRequestsEnable,
                "$N - name of the duty\n$T - time left to accept the duty");
        }
    }
}
