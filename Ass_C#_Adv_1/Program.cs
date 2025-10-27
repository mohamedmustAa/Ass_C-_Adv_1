using System.Collections;

namespace Ass_C__Adv_1
{
    internal class Program
    {
        #region question_1
        public class Range<T> where T : IComparable<T>
        {
            public T Min { get; set; }
            public T Max { get; set; }

            public Range(T min, T max)
            {
                Min = min;
                Max = max;
            }

            public bool IsInRange(T value)
            {
                return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
            }

            public double Length()
            {
                // نستخدم Convert.ToDouble علشان نقدر نحسب الفرق للأرقام
                double minVal = Convert.ToDouble(Min);
                double maxVal = Convert.ToDouble(Max);
                return maxVal - minVal;
            }
        }
        #endregion
        #region question_2
        static void ReverseArrayList(ArrayList arr)
        {
            int left = 0;
            int right = arr.Count - 1;

            while (left < right)
            {
                object temp = arr[left];
                arr[left] = arr[right];
                arr[right] = temp;

                left++;
                right--;
            }
        }
        #endregion
        #region question_3
        static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> evens = new List<int>();
            foreach (int n in numbers)
            {
                if (n % 2 == 0)
                    evens.Add(n);
            }
            return evens;
        }
        #endregion
        #region question_4
        public class FixedSizeList<T>
        {
            private List<T> items;
            private int capacity;

            public FixedSizeList(int capacity)
            {
                this.capacity = capacity;
                items = new List<T>(capacity);
            }

            public void Add(T item)
            {
                if (items.Count >= capacity)
                    throw new InvalidOperationException("List is full! Cannot add more elements.");
                items.Add(item);
            }

            public T Get(int index)
            {
                if (index < 0 || index >= items.Count)
                    throw new IndexOutOfRangeException("Invalid index!");
                return items[index];
            }

            public void Display()
            {
                Console.WriteLine("List: " + string.Join(", ", items));
            }
        }
        #endregion
        #region question_5
        static int FirstNonRepeatedChar(string str)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();

            foreach (char c in str)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }

            for (int i = 0; i < str.Length; i++)
            {
                if (freq[str[i]] == 1)
                    return i;
            }

            return -1; // مفيش حرف فريد
        }
        #endregion
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region question_1
            Range<int> intRange = new Range<int>(10, 20);
            Console.WriteLine(intRange.IsInRange(15));
            Console.WriteLine(intRange.IsInRange(25)); 
            Console.WriteLine("Length = " + intRange.Length());
            #endregion
            #region question_2
            ArrayList arr = new ArrayList() { 1, 2, 3, 4, 5 };
            ReverseArrayList(arr);
            Console.WriteLine(string.Join(", ", arr));
            #endregion
            #region question_3
            List<int> nums = new List<int>() { 1, 2, 3, 4, 5, 6 };
            var result = GetEvenNumbers(nums);
            Console.WriteLine(string.Join(", ", result));
            #endregion
            #region question_4
            FixedSizeList<int> list = new FixedSizeList<int>(3);
            list.Add(10);
            list.Add(20);
            list.Add(30);
            list.Display();

            try
            {
                list.Add(40); // هيرمي Exception
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            #endregion
            #region question_5
            string input = "swiss";
            int index = FirstNonRepeatedChar(input);

            if (index != -1)
                Console.WriteLine($"First non-repeated char '{input[index]}' at index {index}");
            else
                Console.WriteLine("No unique character found");
            #endregion
        }
    }
}
