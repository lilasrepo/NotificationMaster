namespace NotificationMaster;

internal partial class ConfigGui
{
    private void DrawSoundSettings(ref SoundSettings settings)
    {
        ImGui.Checkbox(TcLoc.L("Play sound"), ref settings.PlaySound);
        if(settings.PlaySound)
        {
            ImGui.Text(TcLoc.T("Path to file: "));
            ImGui.SameLine();
            ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X - 100);
            ImGui.InputText("##PathToFile", ref settings.SoundPath, 1000);
            ImGui.SameLine();
            if(ImGui.Button(TcLoc.L("Browse...")))
            {
                p.fileSelector.SelectFile(settings);
            }
            if(ImGui.Button(TcLoc.L("Test")))
            {
                p.audioPlayer.Play(settings.SoundPath, false, settings.Volume, settings.Repeat);
            }
            ImGui.SameLine();
            if(ImGui.Button(TcLoc.L("Stop")))
            {
                p.audioPlayer.Stop();
            }
            ImGui.SameLine();
            if(ImGui.Checkbox(TcLoc.L("Stop playing once game is focused"), ref settings.StopSoundOnceFocused))
            {
                if(!settings.StopSoundOnceFocused) settings.Repeat = false;
            }
            ImGui.SameLine();
            if(ImGui.Checkbox(TcLoc.L("Repeat"), ref settings.Repeat))
            {
                if(settings.Repeat) settings.StopSoundOnceFocused = true;
            }
            ImGui.SameLine();
            ImGui.Text(TcLoc.T("|  Volume: "));
            ImGui.SameLine();
            ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);
            ImGui.SliderFloat("##volume", ref settings.Volume, 0f, 1f);
        }
    }
}
