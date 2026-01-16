namespace CreationalPatterns.Builder
{
    public class ReptileBuilder : IAnimalBuilder
    {
        private Animal _animal = new();
        public void Reset() => _animal = new Animal();
        public void SetType() => _animal.Type = "reptile";
        public void SetSkin() => _animal.Skin = "scales";
        public void SetDiet(string diet) => _animal.Diet = diet;
        public Animal Spawn() => _animal;
    }
}
