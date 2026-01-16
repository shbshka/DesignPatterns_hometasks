namespace CreationalPatterns.Builder
{
    public class Animal
    {
        public string Type { get; set; } = string.Empty;
        public string Skin { get; set; } = string.Empty;
        public string Diet { get; set; } = string.Empty;

        public override string ToString() => $"It is a {Type}, it has {Skin} and is a {Diet}";
    }
}
