namespace EndpointAPI
{
    public class NetMaasCevap
    {
        public decimal BrutMaas { get; set; }
        public decimal SGKIsciPayi { get; set; }
        public decimal IssizlikIsciPayi { get; set; }
        public decimal DamgaVergisi => BrutMaas * 0.00759m;
        public decimal AsgariUcretDamgaVergisi => 33030 * 0.00759m;
        public decimal NetMaas { get; set; }
    }
}
