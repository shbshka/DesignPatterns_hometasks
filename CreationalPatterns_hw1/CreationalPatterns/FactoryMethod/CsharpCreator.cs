namespace CreationalPatterns.FactoryMethod
{
    public class CsharpCreator : Creator
    {
        public override IEmployee CreateEmployee() => new CsharpEngineer();
    }
}
