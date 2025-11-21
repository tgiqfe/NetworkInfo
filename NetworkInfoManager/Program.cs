using NetworkInfo.NetworkInfo;

var adapters = NetworkAdapter.Load();

var json = System.Text.Json.JsonSerializer.Serialize(
    adapters,
    new System.Text.Json.JsonSerializerOptions()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    });
Console.WriteLine(json);

Console.ReadLine();
