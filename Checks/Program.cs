using System.Text.Json;
using PokerLibrary;
using PokerLibrary.Enums;

var table = new PracticeTable();
int version = 0;
JsonElement Read(int player, string action = null, int amount = 0)
{
    var result = JsonSerializer.SerializeToElement(table.Visit(player, "Seat " + player, action, amount, version),
        new JsonSerializerOptions(JsonSerializerDefaults.Web));
    version = result.GetProperty("version").GetInt32();
    return result;
}
void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
Read(1, "join"); Read(2, "join"); Read(1, "ready");
var view = Read(2, "ready");
Check(view.GetProperty("pot").GetInt32() == 30, "Blinds");
Check(view.GetProperty("seats")[0].GetProperty("cards").GetArrayLength() == 0, "Private cards");
Read(1, "call"); Read(2, "check");
foreach (var stage in new[]{"Flop","Turn","River"})
{
    Check(Read(1).GetProperty("stage").GetString() == stage, stage);
    Read(2,"check"); view = Read(1,"check");
}
Check(view.GetProperty("stage").GetString()=="Finished", "Showdown");
Check(view.GetProperty("seats").EnumerateArray().Sum(s=>s.GetProperty("stack").GetInt32())==2000,"Payout");
Read(1,"ready"); view=Read(2,"ready");
Read(2,"raise",view.GetProperty("maxRaiseTo").GetInt32());
view=Read(1,"call");
Check(view.GetProperty("board").GetArrayLength()==5 && view.GetProperty("actor").GetInt32()==-1, "All-in runout");
Read(2,"leave"); Read(1,"practice");
view=Read(1,"fold");
Check(view.GetProperty("actor").GetInt32()==-1, "Practice fold");
Console.WriteLine("Table checks passed.");
