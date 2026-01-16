namespace CreationalPatterns.Builder
{
    public interface IAnimalBuilder
    {
        void Reset();
        void SetType();
        void SetSkin();
        void SetDiet(string diet);
        Animal Spawn();
    }
}
