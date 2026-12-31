namespace MxClient.Core.Combat;

internal static class LuciferRules
{
    internal static bool Fallen(SpiritState p)
    {
        if(Marks(p)>0)return true;
        foreach(var mark in p.TalentDisplayMarks.Values)
            if(mark.Key=="sly_layers" && mark.Summary?.Contains("堕落")==true)return true;
        return false;
    }
    internal static int? Marks(SpiritState p)
    {
        foreach(var mark in p.TalentDisplayMarks.Values)
        {
            if(mark.Key!="sly_layers")continue;
            if(int.TryParse(mark.Count,out int n) && n is >=0 and <=3)return n;
            if(mark.Summary is {} text && text.StartsWith("狡黠") && text.Length>=5 &&
                text[2] is >= '0' and <= '3' && text[3]=='/' && text[4]=='3')return text[2]-'0';
        }
        return null;
    }

    internal static HitRule Accuracy(int id,bool fallen,bool star) =>
        star && (id==3671 ? fallen : !fallen) ? HitRule.Guaranteed : HitRule.Normal;
}
