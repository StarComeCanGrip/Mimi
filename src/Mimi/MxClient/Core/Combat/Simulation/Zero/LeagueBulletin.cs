using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Combat;

internal sealed record LeagueBulletin(DateOnly Start,DateOnly Until,string Allowed,string Banned,Uri Source,
    DateOnly LadderStart,string? LadderBanned)
{
    internal static readonly Uri Index=new("https://roco.qq.com/webplat/info/news_version3/397/11016/11018/m8583/list_1.shtml");
    private static readonly HttpClient Client=new(new HttpClientHandler{
        AllowAutoRedirect=false,UseCookies=false,AutomaticDecompression=DecompressionMethods.All
    }){Timeout=TimeSpan.FromSeconds(10),MaxResponseContentBufferSize=2_000_000};
    internal static DateOnly Today=>DateOnly.FromDateTime(DateTime.UtcNow.AddHours(8));
    internal static DateOnly Period(DateOnly day)
    {
        int sinceTuesday=((int)day.DayOfWeek+5)%7;
        return day.AddDays(sinceTuesday>=3?3-sinceTuesday:-sinceTuesday);
    }
    internal static string Decode(byte[] data)
    {
        try{return new UTF8Encoding(false,true).GetString(data);}
        catch(DecoderFallbackException)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            return Encoding.GetEncoding(936).GetString(data);
        }
    }
    private static readonly TimeSpan Limit=TimeSpan.FromSeconds(1);
    internal static (Uri Link,DateOnly Friday) Find(string html,DateOnly day)
    {
        const string pattern="""href=["'](?<path>/webplat/info/news_version3/397/11016/11018/m8584/\d{6}/\d+\.shtml)["'][^<]{0,200}(?:<[^>]+>|\s)*洛克王国\s*(?<m>\d+)月(?<d>\d+)日更新速递[^<]{0,60}(?:<[^>]+>|\s)*(?<pub>\d{4}-\d{2}-\d{2})""";
        foreach(Match row in Regex.Matches(html,pattern,RegexOptions.IgnoreCase,Limit))
        {
            if(!DateOnly.TryParseExact(row.Groups["pub"].Value,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var pub))continue;
            for(int year=pub.Year-1;year<=pub.Year+1;year++)
            {
                if(!DateOnly.TryParseExact($"{year}-{row.Groups["m"].Value}-{row.Groups["d"].Value}","yyyy-M-d",CultureInfo.InvariantCulture,DateTimeStyles.None,out var date))continue;
                if(date.DayOfWeek==DayOfWeek.Friday && Math.Abs(date.DayNumber-pub.DayNumber)<=7 && date<=day && day<date.AddDays(7))
                    return (new Uri(Index,row.Groups["path"].Value),date);
            }
        }
        throw new InvalidDataException("官网尚未找到覆盖该日期的更新速递，请从游戏名单页读取。");
    }
    internal static LeagueBulletin Parse(string html,DateOnly friday,Uri link,DateOnly day)
    {
        if(friday.DayOfWeek!=DayOfWeek.Friday || day<friday || day>=friday.AddDays(7))throw new InvalidDataException("公告不适用于此日期");
        string plain=Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(html,"<[^>]*>","",RegexOptions.None,Limit)),@"\s+","",RegexOptions.None,Limit);
        int begin=plain.IndexOf("系别禁赛宠与参赛系别",StringComparison.Ordinal);
        int end=plain.IndexOf("天梯禁赛",Math.Max(0,begin),StringComparison.Ordinal);
        if(begin<0 || end<begin)throw new InvalidDataException("公告的系别禁赛段落格式有变");
        bool tue=day>=friday.AddDays(4);
        var match=Regex.Match(plain[begin..end],(tue?"下周二":"本周五")+@"参赛系别[：:]([^。●]{1,50})。禁赛宠物[：:]([^。●]{1,400})。",RegexOptions.None,Limit);
        if(!match.Success)throw new InvalidDataException("本期参赛系别或禁赛名单不完整");
        string[] Split(int i)=>match.Groups[i].Value.Split(['，',',','；',';','、'],StringSplitOptions.RemoveEmptyEntries);
        var types=Split(1).Select(x=>x.TrimEnd('系')).ToArray();
        if(types.Length!=3 || types.Distinct().Count()!=3 || types.Any(t=>!AttrChart.Names.Contains(t)) || Split(2).Length==0)
            throw new InvalidDataException("公告内容无法核对");
        var ladder=Regex.Match(plain[end..],@"^天梯禁赛[●★]?本周禁赛宠物(?:包括|[：:])([^。●]{1,400})。",RegexOptions.None,Limit);
        return new(friday.AddDays(tue?4:0),friday.AddDays(tue?7:4),string.Join("、",types),string.Join("、",Split(2)),link,
            friday,ladder.Success?string.Join("、",ladder.Groups[1].Value.Split(['，',',','；',';','、'],StringSplitOptions.RemoveEmptyEntries)):null);
    }
    internal static async Task<LeagueBulletin> Fetch(DateOnly day,CancellationToken token)
    {
        var (uri,friday)=Find(Decode(await Client.GetByteArrayAsync(Index,token)),day);
        return Parse(Decode(await Client.GetByteArrayAsync(uri,token)),friday,uri,day);
    }
}
