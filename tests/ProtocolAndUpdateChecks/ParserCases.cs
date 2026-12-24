using System.Reflection;
using System.Xml.Linq;

internal static class ParserCases
{
    public static List<object> Run(Assembly assembly)
    {
        var parser = assembly.GetType("MxClient.Core.Behavior.FlashExternalCall", true)!.GetMethod("TryParse")!;
        var inputs = new List<(string Name, string? Text, bool? Expected)>();
        void Add(string name, string? text, bool? expected = null) => inputs.Add((name, text, expected));
        string Request(string method, params XElement[] values) => new XElement("invoke", new XAttribute("name", method), new XElement("arguments", values)).ToString(SaveOptions.DisableFormatting);
        Add("null", null, false); Add("empty", "", false); Add("space", " ", false);
        string[] methods = ["get_platfrom_src", "tianjiLegacyCombatUi48", "tianjiLegacyCombatUiFallback", "unknown", "STARTPAY", "", "startPay", "tianjiMatchPermissionV1"];
        foreach (string method in methods)
        {
            bool noArguments = Array.IndexOf(methods, method) < 3;
            Add("no-arguments:" + method, Request(method), noArguments);
            Add("argument-text:" + method, $"<invoke name=\"{method}\"><arguments>ignored text<!--comment--></arguments></invoke>", noArguments);
            Add("extra-argument:" + method, Request(method, new XElement("number", 1)), false);
            Add("missing-arguments:" + method, $"<invoke name=\"{method}\"/>", false);
            Add("extra-root-child:" + method, $"<invoke name=\"{method}\"><arguments/><extra/></invoke>", false);
            Add("namespaced-root:" + method, $"<invoke xmlns=\"urn:fixture\" name=\"{method}\"><arguments/></invoke>", false);
            Add("namespaced-arguments:" + method, $"<invoke name=\"{method}\"><arguments xmlns=\"urn:fixture\"/></invoke>", false);
        }
        foreach (string account in new[] { "1", "0001", "4294967295", "4294967296", "0", "-1", "+1", " 1", "1 ", "1.0", "1e2", "１２３", "١٢٣", "", "18446744073709551615" })
        foreach (string mode in new[] { "ladder", "peak", "element", "Ladder", " ladder", "element ", "", "anything" })
        {
            bool validMatch = (account is "1" or "0001" or "4294967295") && (mode is "ladder" or "peak" or "element");
            Add("match:" + account + ":" + mode, Request("tianjiMatchPermissionV1", new XElement("string", account), new XElement("string", mode)), validMatch);
        }
        foreach (string type in new[] { "0", "1", "2", "-1", "3", "2147483648", "1.0", "1e0", "null", "true", "\"1\"", "[]", "{}" })
            Add("payment-type:" + type, Request("startPay", new XElement("string", "{\"type\":" + type + "}")), type is "0" or "1" or "2");
        foreach (string json in new[] { "", "null", "[]", "{}", "{\"Type\":1}", "{\"type\":1,}", "{/*comment*/\"type\":1}", "{\"type\":0,\"type\":2}", "{\"type\":2,\"type\":7}", "{\"type\":1,\"unused\":\"中文😀\"}" })
            Add("json:" + json, Request("startPay", new XElement("string", json)));
        foreach (int depth in new[] { 1, 10, 11, 12, 13, 20 })
            Add("json-depth:" + depth, Request("startPay", new XElement("string", "{\"type\":1,\"unused\":" + new string('[', depth) + "0" + new string(']', depth) + "}")));
        Add("nested-payment", Request("startPay", new XElement("string", new XElement("string", "{\"type\":1}"))), false);
        Add("nested-match", Request("tianjiMatchPermissionV1", new XElement("string", new XElement("x", "1")), new XElement("string", "ladder")), false);
        Add("wrong-match-types", Request("tianjiMatchPermissionV1", new XElement("number", "1"), new XElement("string", "ladder")), false);
        Add("cdata-payment", "<invoke name=\"startPay\"><arguments><string><![CDATA[{\"type\":1}]]></string></arguments></invoke>", true);
        Add("external-dtd", "<!DOCTYPE invoke SYSTEM 'https://fixture.invalid/blocked'><invoke name='get_platfrom_src'><arguments/></invoke>", false);
        Add("internal-dtd", "<!DOCTYPE invoke [<!ENTITY x 'text'>]><invoke name='get_platfrom_src'><arguments>&x;</arguments></invoke>", false);
        Add("two-roots", Request("get_platfrom_src") + Request("get_platfrom_src"), false);
        Add("missing-name", "<invoke><arguments/></invoke>", false);
        string paddingPrefix = "<invoke name='get_platfrom_src'><arguments>";
        const string suffix = "</arguments></invoke>";
        foreach (int length in new[] { 32767, 32768, 32769, 40000 })
            Add("length:" + length, paddingPrefix + new string(' ', length - paddingPrefix.Length - suffix.Length) + suffix, length <= 32768);
        var random = new Random(7891);
        string[] valid = inputs.Where(input => input.Expected == true).Select(input => input.Text!).Where(text => text.Length < 1000).ToArray();
        const string alphabet = "<>/='\"&;{}[]012xyz \n\0";
        for (int i = 0; i < 2500; i++)
        {
            string text = valid[random.Next(valid.Length)];
            int position = random.Next(text.Length);
            text = (i % 3) switch
            {
                0 => text.Remove(position, 1),
                1 => text.Insert(position, alphabet[random.Next(alphabet.Length)].ToString()),
                _ => text[..position] + alphabet[random.Next(alphabet.Length)] + text[(position + 1)..]
            };
            Add("mutation:" + i, text);
        }
        var results = new List<object>();
        foreach (var input in inputs)
        {
            object?[] parameters = [input.Text, null];
            bool accepted = (bool)parser.Invoke(null, parameters)!;
            if (input.Expected is bool expected && accepted != expected)
                throw new Exception("Unexpected parser result for " + input.Name);
            var invocation = parameters[1];
            if (!accepted && invocation != null) throw new Exception("Failed parse left a result: " + input.Name);
            object? result = invocation == null ? null : new
            {
                method = invocation.GetType().GetProperty("Method")!.GetValue(invocation),
                paymentType = invocation.GetType().GetProperty("PaymentType")!.GetValue(invocation),
                account = invocation.GetType().GetProperty("Account")!.GetValue(invocation),
                mode = invocation.GetType().GetProperty("Mode")!.GetValue(invocation)
            };
            results.Add(new { input.Name, input.Text, accepted, result });
        }
        return results;
    }
}
