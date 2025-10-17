using NetworkInfo.NetworkInfo;

var collection = NetworkAdapterCollection.Load();

var json = System.Text.Json.JsonSerializer.Serialize(
    collection,
    new System.Text.Json.JsonSerializerOptions()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    });
Console.WriteLine(json);

Console.ReadLine();
