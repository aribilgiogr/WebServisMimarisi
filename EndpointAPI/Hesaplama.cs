namespace EndpointAPI
{
    public class Hesaplama
    {
        public NetMaasCevap BruttenNete(decimal brut)
        {
            if (brut < 33030) brut = 33030;
            if (brut > 297270) brut = 297270;

            var net = brut - (brut * 0.14m) - (brut * 0.01m) - (brut * 0.00759m - 33030 * 0.00759m);

            return new NetMaasCevap
            {
                BrutMaas = brut,
                SGKIsciPayi = brut * 0.14m,
                IssizlikIsciPayi = brut * 0.01m,
                NetMaas = net
            };
        }


    }
}
