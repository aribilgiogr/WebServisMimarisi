using HtmlAgilityPack;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EndpointAPI
{
    public class DepremModel
    {
        public DateTime TarihSaat { get; set; }
        public double Enlem { get; set; }
        public double Boylam { get; set; }
        public double Derinlik { get; set; }
        public double Buyukluk { get; set; }
        public string Konum { get; set; } = null!;
    }

    public interface IDepremServis
    {
        Task<IEnumerable<DepremModel>> SonDepremlerAsync(int adet = 0);
        Task<IEnumerable<DepremModel>> SonDepremlerAsync(DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null);
        Task<IEnumerable<DepremModel>> SonDepremlerAsync(double minBuyukluk = 0);
    }

    public class DepremServis : IDepremServis
    {
        private readonly HttpClient client;

        public DepremServis(IHttpClientFactory httpClientFactory)
        {
            client = httpClientFactory.CreateClient("koeri");
        }

        private async Task<string> getRawDataAsync()
        {
            var response = await client.GetAsync("");
            if (response.IsSuccessStatusCode)
            {
                string htmlContent = await response.Content.ReadAsStringAsync();
                var doc = new HtmlDocument();
                doc.LoadHtml(htmlContent);
                // Bütün deprem verisi sayfa içerisindeki ilk <pre> etiketi içinde yer almaktadır. Bu sebeple o etiketi seçiyoruz.
                return doc.DocumentNode.SelectSingleNode("//pre")!.InnerText.Trim();
            }
            return string.Empty;
        }

        private async Task<IEnumerable<DepremModel>> getAllData()
        {
            var rawData = await getRawDataAsync();

            // Her satır ayrıldı ve başlık satırları atlandı.
            var lines = rawData.Split('\n').Skip(6);

            List<DepremModel> depremler = new List<DepremModel>();

            foreach (var line in lines)
            {
                var parcalar = Regex.Split(line.Trim(), @"\s{2,}"); // İki veya daha fazla boşluk karakterine göre ayır.
                depremler.Add(new DepremModel
                {
                    TarihSaat = DateTime.Parse(parcalar[0]),
                    Enlem = double.Parse(parcalar[1], CultureInfo.InvariantCulture),
                    Boylam = double.Parse(parcalar[2], CultureInfo.InvariantCulture),
                    Derinlik = double.Parse(parcalar[3], CultureInfo.InvariantCulture),
                    Buyukluk = double.Parse(parcalar[5], CultureInfo.InvariantCulture),
                    Konum = parcalar[7]
                });
            }

            return depremler;
        }

        public async Task<IEnumerable<DepremModel>> SonDepremlerAsync(int adet = 0)
        {
            var data = await getAllData();
            return adet == 0 ? data : data.Take(adet);
        }

        public async Task<IEnumerable<DepremModel>> SonDepremlerAsync(DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null)
        {
            var data = await getAllData();
            if (baslangicTarihi != null)
            {
                data = data.Where(x => x.TarihSaat >= baslangicTarihi.Value.Date); // 00:00:00.000
            }

            if (bitisTarihi != null)
            {
                data = data.Where(x => x.TarihSaat <= bitisTarihi.Value.Date.AddDays(1).AddTicks(-1)); // 23.59.59.999
            }

            return data;
        }

        public async Task<IEnumerable<DepremModel>> SonDepremlerAsync(double minBuyukluk = 0)
        {
            var data = await getAllData();
            return data.Where(x => x.Buyukluk >= minBuyukluk);
        }
    }
}
