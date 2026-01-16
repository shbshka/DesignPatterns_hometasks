namespace CreationalPatterns.FactoryMethod
{
    public class QACreator : Creator
    {
        public override IEmployee CreateEmployee() => new QAEngineer();
    }
}
