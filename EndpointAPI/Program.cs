using EndpointAPI;

var builder = WebApplication.CreateBuilder(args);

// Endpoint API configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<Hesaplama>();

// Dýþ dünyadan veri çekmek için kullanýlan yapý. js yapýsýndaki fetch benzeri C# teknolojisi.
builder.Services.AddHttpClient("koeri", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Sources:koeri"]!);
});

builder.Services.AddSingleton<IDepremServis, DepremServis>();

var app = builder.Build();

// Simple endpoint api route for testing.
// Endpoint API: Sadece adres bilgisi detaylý belirtilen rotalara servis uçlarý oluþturmak için kullanýlýr. Esnek deðildirler. Minimal API olarak da bilinirler. Belli baþlý isimlendirmelerle büyük çaplý iþlemleri parçalamak için ideal yapýdadýrlar. Elektronik altyapýlý (akýllý sistemler) için de idealdirler. Çünkü az kaynak tüketirler ve hýzlýdýrlar.
app.MapGet("/", () => new { message = "Hello World!" });
app.MapGet("/bruttennete/{brutmaas:decimal=0}", (decimal brutmaas, Hesaplama hesaplama) =>
{
    var sonuc = hesaplama.BruttenNete(brutmaas);
    return Results.Ok(sonuc);
});

// Örn: sondepremler/5: Son 5 depremi getirir.
app.MapGet("sondepremler/{adet:int=0}", async (int adet, IDepremServis depremServis) =>
{
    var depremler = await depremServis.SonDepremlerAsync(adet);
    return Results.Ok(depremler);
});

// Örn: sondepremler/2023-01-01/2023-02-01: 2023 Ocak ayý içerisindeki depremleri getirir.
app.MapGet("sondepremler/{baslangicTarihi:DateTime?}/{bitisTarihi:DateTime?}", async (DateTime? baslangicTarihi, DateTime? bitisTarihi, IDepremServis depremServis) =>
{
    var depremler = await depremServis.SonDepremlerAsync(baslangicTarihi, bitisTarihi);
    return Results.Ok(depremler);
});

// Örn: sondepremler/min/4.0: Magnitüdü 4.0 ve üzeri depremleri getirir.
app.MapGet("sondepremler/min/{minBuyukluk:double=0}", async (double minBuyukluk, IDepremServis depremServis) =>
{
    var depremler = await depremServis.SonDepremlerAsync(minBuyukluk);
    return Results.Ok(depremler);
});


// GET, POST, PUT, DELETE vs. gibi HTTP isteklerini karþýlayabiliriz.
// MapGet: GET isteklerini karþýlar. Genel olarak okuma amaçlý kullanýlýr.
// MapPost: POST isteklerini karþýlar. Genel olarak veri oluþturma amaçlý kullanýlýr. Formlardan gelen talepleri veya baþka tür istemcilerden gelen talepleri karþýlar.
// MapPut: PUT isteklerini karþýlar. Genel olarak veri güncelleme amaçlý kullanýlýr.
// MapDelete: DELETE isteklerini karþýlar. Genel olarak veri silme amaçlý kullanýlýr.
// Bunlarý dýþýnda da Patch, Head, Options gibi istek türlerini de karþýlayabiliriz. Fakat bu yapýlar çok kullanýlmaz. Hatta bazý sistemler hiç kullanmaz.

app.Run();
