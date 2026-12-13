namespace NotificationMaster;

internal partial class ConfigGui
{
    private string[] HttpTypes = { "GET", "POST", "JSON POST" };

    private void DrawHttpMaster(List<HttpRequestElement> l, ref bool enable, string placeholders = "")
    {
        ImGui.Checkbox("##PerformRequests", ref enable);
        ImGui.SameLine();
        if(ImGui.CollapsingHeader(TcLoc.L("Perform following HTTP requests:")))
        {
            ImGui.TextUnformatted(TcLoc.T("You may use following placeholders:\n") + placeholders);
            if(ImGui.Button(TcLoc.L("-  Add  -")))
            {
                l.Add(new HttpRequestElement());
            }
            var i = 0;
            var toDelete = -1;
            foreach(var e in l)
            {
                i++;
                if(ImGui.Button(TcLoc.L("Delete##") + i) && ImGui.GetIO().KeyCtrl)
                {
                    toDelete = i - 1;
                }
                if(ImGui.IsItemHovered()) ImGui.SetTooltip(TcLoc.T("Hold CTRL + click to delete"));
                ImGui.SameLine();
                if(ImGui.Button(TcLoc.L("Test##") + i))
                {
                    p.httpMaster.DoRequests(l,
                        [
                            ["$N", "The Aurum Vale"],
                            ["$T", "45"]
                        ]
                    );
                }
                ImGui.SameLine();
                ImGui.Text(TcLoc.T("URL:"));
                ImGui.SameLine();
                ImGui.SetNextItemWidth(100f);
                ImGui.Combo("##type" + i, ref e.Type, HttpTypes, HttpTypes.Length);
                ImGui.SameLine();
                ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);
                ImGui.InputText("##url" + i, ref e.URI, 100000);
                ImGui.Text(TcLoc.T("Content:"));
                ImGui.InputTextMultiline("##MultilineContent" + i, ref e.Content, 1000000, new Vector2(ImGui.GetContentRegionAvail().X, Math.Min((e.Content.Split('\n').Length + 1) * ImGui.CalcTextSize("AAAAAAAA").Y, 300f)));
                ImGui.Separator();
            }
            try
            {
                if(toDelete >= 0)
                {
                    l.RemoveAt(toDelete);
                    toDelete = -1;
                }
            }
            catch(Exception e)
            {
                PluginLog.Error($"Error: {e.Message}\n{e.StackTrace ?? ""}");
            }
        }
    }
}
