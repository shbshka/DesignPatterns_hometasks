namespace Task2.ChainOfResponsibility
{
    public class Authenticator : Handler
    {
        public override bool DoHandle(User user)
        {
            var ok = user.Name != "Jane Doe";
            Console.WriteLine($"[Authenticator] {(ok ? "OK" : "FAIL")} (Name={user.Name})");
            return !ok;
        }
    }
}
