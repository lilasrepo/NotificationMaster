namespace NotificationMaster;

internal partial class ConfigGui
{
    internal void DrawFishBiteConfig()
    {
        if (ImGui.Checkbox(TcLoc.L("Enable"), ref p.cfg.fishBite_Enable))
        {
            FishBite.Setup(p.cfg.fishBite_Enable, p);
        }
        if (p.cfg.fishBite_Enable)
        {
            ImGui.Text(TcLoc.T("When a fish bites, do the following:"));
            ImGui.Checkbox(TcLoc.L("Show tray notification"), ref p.cfg.fishBite_ShowToastNotification);
            ImGui.Checkbox(TcLoc.L("Flash taskbar icon"), ref p.cfg.fishBite_FlashTrayIcon);
            ImGui.Checkbox(TcLoc.L("Bring FFXIV to foreground"), ref p.cfg.fishBite_AutoActivateWindow);
            ImGui.Checkbox(TcLoc.L("Show chat message"), ref p.cfg.fishBite_ChatMessage);
            ImGui.Checkbox(TcLoc.L("Execute actions even if game is active"), ref p.cfg.fishBite_AlwaysExecute);
            ForegroundWarning(p.cfg.fishBite_AutoActivateWindow);

            ImGui.Separator();
            ImGui.Text(TcLoc.T("Bite type settings:"));

            ImGui.PushID("fishbite_light");
            if (ImGui.CollapsingHeader(TcLoc.L("Light bite (!)"), ImGuiTreeNodeFlags.DefaultOpen))
            {
                ImGui.Indent();
                ImGui.Checkbox(TcLoc.L("Enabled##light"), ref p.cfg.fishBite_LightEnabled);
                if (p.cfg.fishBite_LightEnabled)
                {
                    DrawSoundSettings(ref p.cfg.fishBite_LightSoundSettings);
                }
                ImGui.Unindent();
            }
            ImGui.PopID();

            ImGui.PushID("fishbite_medium");
            if (ImGui.CollapsingHeader(TcLoc.L("Medium bite (!!)"), ImGuiTreeNodeFlags.DefaultOpen))
            {
                ImGui.Indent();
                ImGui.Checkbox(TcLoc.L("Enabled##medium"), ref p.cfg.fishBite_MediumEnabled);
                if (p.cfg.fishBite_MediumEnabled)
                {
                    DrawSoundSettings(ref p.cfg.fishBite_MediumSoundSettings);
                }
                ImGui.Unindent();
            }
            ImGui.PopID();

            ImGui.PushID("fishbite_heavy");
            if (ImGui.CollapsingHeader(TcLoc.L("Heavy bite (!!!)"), ImGuiTreeNodeFlags.DefaultOpen))
            {
                ImGui.Indent();
                ImGui.Checkbox(TcLoc.L("Enabled##heavy"), ref p.cfg.fishBite_HeavyEnabled);
                if (p.cfg.fishBite_HeavyEnabled)
                {
                    DrawSoundSettings(ref p.cfg.fishBite_HeavySoundSettings);
                }
                ImGui.Unindent();
            }
            ImGui.PopID();

            ImGui.Separator();
            DrawHttpMaster(p.cfg.fishBite_HttpRequests, ref p.cfg.fishBite_HttpRequestsEnable,
                "$B - bite type (light/medium/heavy)");

            ImGui.Separator();
            if (ImGui.Button(TcLoc.L("Reset to Defaults")))
            {
                FishBite.ResetToDefaults(p);
            }
            ImGui.SameLine();
            ImGui.TextDisabled(TcLoc.T("(Restores default sounds and settings)"));
        }
    }
}
