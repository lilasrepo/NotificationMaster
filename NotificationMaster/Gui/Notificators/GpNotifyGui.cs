using Dalamud.Game.ClientState.Objects.Enums;

namespace NotificationMaster;

internal unsafe partial class ConfigGui
{
    internal void DrawGpNotify()
    {
        var curPosEnable = ImGui.GetCursorPos();
        if(ImGui.Checkbox(TcLoc.L("Enable##gpn"), ref p.cfg.gp_Enable))
        {
            GpNotify.Setup(p.cfg.gp_Enable, p);
        }
        if(p.cfg.gp_Enable)
        {
            var curPosCont = ImGui.GetCursorPos();
            ImGui.SetCursorPos(new Vector2(500f, curPosEnable.Y));
            ImGui.PushStyleColor(ImGuiCol.Text, ImGuiColors.DalamudGrey);
            ImGui.Text(TcLoc.T("Debug info: "));
            ImGui.SetCursorPosX(500f);
            ImGui.Text(TcLoc.T($"Nodes around: {Svc.Objects.Count(x => x.ObjectKind == ObjectKind.GatheringPoint)}"));
            ImGui.SetCursorPosX(500f);
            ImGui.Text(TcLoc.T($"Potion cooldown: {FFXIVClientStructs.FFXIV.Client.Game.ActionManager.Instance()->GetRecastGroupDetail(GpNotify.PotionCDGroup)->IsActive}"));
            ImGui.PopStyleColor();
            ImGui.SetCursorPos(curPosCont);
            ImGui.SetNextItemWidth(100f);
            ImGui.DragInt(TcLoc.L("Notify upon reaching this amount of GP"), ref p.cfg.gp_GPTreshold, 1f, 0, 10000);
            ImGui.Text(TcLoc.T("Use command /gp <number> to quickly change this amount"));
            ImGui.SetNextItemWidth(100f);
            ImGui.DragInt(TcLoc.L("Potion capacity"), ref p.cfg.gp_PotionCapacity, 1f, 0, 1000);
            ImGui.SetNextItemWidth(100f);
            ImGui.DragInt(TcLoc.L("Tolerance"), ref p.cfg.gp_Tolerance, 1f, 0, 100);
            ImGui.Checkbox(TcLoc.L("Suppress notification if no potential gathering places are around"), ref p.cfg.gp_SuppressIfNoNodes);
            if(ImGui.IsItemHovered())
            {
                ImGui.SetTooltip(TcLoc.T("If your GP is lower than targeted by not more than this amount, notification will not be sent upon regaining it."));
            }
            ImGui.Text(TcLoc.T("Notification options:"));
            ImGui.Checkbox(TcLoc.L("Show tray notification"), ref p.cfg.gp_ShowToastNotification);
            ImGui.Checkbox(TcLoc.L("Flash taskbar icon"), ref p.cfg.gp_FlashTrayIcon);
            ImGui.Checkbox(TcLoc.L("Bring FFXIV to foreground"), ref p.cfg.gp_AutoActivateWindow);
            ImGui.Checkbox(TcLoc.L("Execute actions even if game is active"), ref p.cfg.gp_AlwaysExecute);
            ForegroundWarning(p.cfg.gp_AutoActivateWindow);
            DrawSoundSettings(ref p.cfg.gp_SoundSettings);
            DrawHttpMaster(p.cfg.gp_HttpRequests, ref p.cfg.gp_HttpRequestsEnable,
                "$G - available GP");
        }
    }
}
