namespace Zadanie_3_Stos_Csharp
{
    class Stos
    {

        private int[] elements;
        private int index_counter = -1;
        private int actual_size;

        //public Stos(int size)
        //{
        //    Init(size);
        //}
        public void Push(int value)
        {
            elements[++(index_counter)] = value;
        }
        public void Init(int size)
        {
            elements = new int[size];
            actual_size = size;

        }
        public int Pop()
        {
            return elements[(index_counter)--];
        }
        public int Top()
        {
            return elements[index_counter];
        }
        public bool IsEmpty()
        {
            return (index_counter == -1);
        }
        public bool IsFull()
        {
            return index_counter + 1 == actual_size;
        }

    }
}
