namespace hw_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyList<int> numbers = new MyList<int>();

            numbers.Add(10);
            numbers.Add(20);
            numbers.Add(30);

            Console.WriteLine("Количество элементов: " + numbers.Size);
            Console.WriteLine("Вместимость: " + numbers.Capacity);

            Console.WriteLine("Первый элемент: " + numbers[0]);

           
            numbers[0] = 100;

           
            numbers.Erase(1);

            Console.WriteLine("После удаления:");

            for (int i = 0; i < numbers.Size; i++)
            {
                Console.WriteLine(numbers[i]);
            }

            Console.WriteLine("Количество элементов: " + numbers.Size);
            Console.WriteLine("Вместимость: " + numbers.Capacity);
        }
        public class MyList<T>
        {
            
            private T[] _buffer;

            
            private int _size;

            
            private int _capacity;


          
            public MyList()
            {
                _capacity = 4;
                _size = 0;
                _buffer = new T[_capacity];
            }


            
            public MyList(int cap)
            {
                if (cap < 0)
                    throw new ArgumentOutOfRangeException(nameof(cap));

                _capacity = cap;
                _size = 0;
                _buffer = new T[_capacity];
            }


            
            public int Size
            {
                get
                {
                    return _size;
                }
            }


            
            public int Capacity
            {
                get
                {
                    return _capacity;
                }

                set
                {
                    if (value < _size || value < 0)
                        throw new ArgumentOutOfRangeException(nameof(value));

                    T[] newBuffer = new T[value];

                    Array.Copy(_buffer, newBuffer, _size);

                    _buffer = newBuffer;
                    _capacity = value;
                }
            }


           
            public void Add(T el)
            {
                
                if (_size == _capacity)
                {
                   
                    int newCapacity = _capacity == 0 ? 4 : _capacity * 2;

                    Capacity = newCapacity;
                }

               
                _buffer[_size] = el;

               
                _size++;
            }


            
            public void Erase(int idx)
            {
                
                if (idx < 0 || idx >= _size)
                    throw new ArgumentOutOfRangeException(nameof(idx));

                
                for (int i = idx; i < _size - 1; i++)
                {
                    _buffer[i] = _buffer[i + 1];
                }

               
                _buffer[_size - 1] = default;

                
                _size--;
            }


            
            public T this[int index]
            {
                get
                {
                    if (index < 0 || index >= _size)
                        throw new IndexOutOfRangeException();

                    return _buffer[index];
                }

                set
                {
                    if (index < 0 || index >= _size)
                        throw new IndexOutOfRangeException();

                    _buffer[index] = value;
                }
            }
        }
    }
}
