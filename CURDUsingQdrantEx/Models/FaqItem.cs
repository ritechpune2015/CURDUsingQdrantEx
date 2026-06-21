namespace CURDUsingQdrantEx.Models
{
    public class FaqItem
    {
        public ulong Id { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public float[] Embedding { get; set; }
    }
}
