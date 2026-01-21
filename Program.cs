namespace DIEUKIEN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.Write("So can doc la: (000 - 999) ");

            if (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.WriteLine("Input khong hop le");
                return;
            }

            DocSo(num);
            Console.WriteLine();
        }
        static void DocMotChuSo(int n)
        {
            switch (n)
            {
                case 0:
                    Console.Write("zero");
                    break;
                case 1:
                    Console.Write("one");
                    break;
                case 2:
                    Console.Write("two");
                    break;
                case 3:
                    Console.Write("three");
                    break;
                case 4:
                    Console.Write("four");
                    break;
                case 5:
                    Console.Write("five");
                    break;
                case 6:
                    Console.Write("six");
                    break;
                case 7:
                    Console.Write("seven");
                    break;
                case 8:
                    Console.Write("eight");
                    break;
                case 9:
                    Console.Write("nine");
                    break;
                default:
                    Console.Write("out of ability");
                    break;
            }
        }

        // Bước 3: Đọc số có hai chữ số từ 10-19
        static void DocTu10Den19(int n)
        {
            switch (n)
            {
                case 10:
                    Console.Write("ten");
                    break;
                case 11:
                    Console.Write("eleven");
                    break;
                case 12:
                    Console.Write("twelve");
                    break;
                case 13:
                    Console.Write("thirteen");
                    break;
                case 14:
                    Console.Write("fourteen");
                    break;
                case 15:
                    Console.Write("fifteen");
                    break;
                case 16:
                    Console.Write("sixteen");
                    break;
                case 17:
                    Console.Write("seventeen");
                    break;
                case 18:
                    Console.Write("eighteen");
                    break;
                case 19:
                    Console.Write("nineteen");
                    break;
            }
        }

        // Bước 4: Đọc hàng chục
        static void DocHangChuc(int n)
        {
            switch (n)
            {
                case 2:
                    Console.Write("twenty");
                    break;
                case 3:
                    Console.Write("thirty");
                    break;
                case 4:
                    Console.Write("forty");
                    break;
                case 5:
                    Console.Write("fifty");
                    break;
                case 6:
                    Console.Write("sixty");
                    break;
                case 7:
                    Console.Write("seventy");
                    break;
                case 8:
                    Console.Write("eighty");
                    break;
                case 9:
                    Console.Write("ninety");
                    break;
            }
        }

        // Hàm chính để đọc số
        static void DocSo(int num)
        {
            // Bước 2: Đọc số có một chữ số (0-9)
            if (num >= 0 && num < 10)
            {
                DocMotChuSo(num);
            }
            // Bước 3: Đọc số hai chữ số từ 10-19
            else if (num >= 10 && num < 20)
            {
                DocTu10Den19(num);
            }
            // Bước 4: Đọc số hai chữ số từ 20-99
            else if (num >= 20 && num < 100)
            {
                int tens = num / 10;
                int ones = num % 10;

                DocHangChuc(tens);
                if (ones != 0)
                {
                    Console.Write(" ");
                    DocMotChuSo(ones);
                }
            }
            // Bước 5: Đọc số ba chữ số (100-999)
            else if (num >= 100 && num < 1000)
            {
                int hundreds = num / 100;
                int remainder = num % 100;

                DocMotChuSo(hundreds);
                Console.Write(" hundred");

                if (remainder != 0)
                {
                    Console.Write(" and ");
                    DocSo(remainder);
                }
            }
            else
            {
                Console.Write("out of ability");
            }
        }
    }
}
