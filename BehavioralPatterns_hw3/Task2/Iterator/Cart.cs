namespace Task2.Iterator
{
    public class Cart : IIterableCart
    {
        private readonly List<string> _products = [];

        public List<string> Products { get { return _products; } }

        public void Push(string product)
        {
            _products.Add(product);
        }

        public string Pop()
        {
            if (Products.Count < 1)
            {
                throw new InvalidOperationException("Cannot get product from empty cart");
            }

            var removed = _products[^1];
            _products.Remove(removed);
            return removed;
        }

        public IProductIterator<string> CreateIterator()
        {
            return new ConcreteProductIterator(this);
        }
    }
}
