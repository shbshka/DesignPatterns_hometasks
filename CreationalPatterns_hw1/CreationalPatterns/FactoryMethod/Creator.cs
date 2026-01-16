namespace CreationalPatterns.FactoryMethod
{
    public abstract class Creator
    {
        public abstract IEmployee CreateEmployee();
        public string StartWorking() => $"Currently: {CreateEmployee().DoSomething()}";
    }
}
