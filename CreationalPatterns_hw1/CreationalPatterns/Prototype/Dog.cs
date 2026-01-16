namespace CreationalPatterns.Prototype
{
    public class Dog : IPrototype<Dog>
    {
        public string Name { get; set; } = String.Empty;
        public string Breed { get; set; } = String.Empty;
        public int Age { get; set; }
        public Owner Owner { get; set; } = new Owner();

       
        public Dog Clone()
        {
            Dog clonedDog = (Dog)this.MemberwiseClone();
            clonedDog.Owner = new Owner { Name = this.Owner.Name, PhoneNumber = this.Owner.PhoneNumber };
            return clonedDog;
        }

        public override string ToString()
        {
            return $"{this.Name} is a {this.Age}-year-old {this.Breed}. Contact owner: {this.Owner.PhoneNumber} ({this.Owner.Name})";
        }
    }
}
