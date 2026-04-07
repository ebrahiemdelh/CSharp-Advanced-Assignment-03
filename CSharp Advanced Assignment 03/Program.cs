namespace CSharp_Advanced_Assignment_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ex1();
            Ex2();
            Ex3();
            Ex4();
            Ex5();
            Ex6();
        }
        public static void Ex1()
        {
            // Ex. No. 1:
            //1. Create list
            var grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
            // 2. Print List, Count, first, last
            foreach (var g in grades)
            {
                Console.Write(g + ", ");
            }
            Console.WriteLine();

            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First: {grades[0]}");
            Console.WriteLine($"Last: {grades[grades.Count - 1]}");

            // 3. sort
            grades.Sort();
            Console.WriteLine("Sorted:");
            foreach (var g in grades)
                Console.Write(g + ", ");
            Console.WriteLine();

            // 4. First About 90
            foreach (var g in grades)
            {
                if (g > 90)
                {
                    Console.WriteLine($"First > 90: {g}");
                    break;
                }
            }

            // 5. Grades < 75
            var failed = new List<int>();
            foreach (var g in grades)
            {
                if (g < 75)
                    failed.Add(g);
            }
            Console.WriteLine("failed:");
            foreach (var g in failed)
                Console.Write(g + ", ");
            Console.WriteLine();

            // 6. Remove failed
            grades.RemoveAll(g => g < 75);
            Console.WriteLine("After removal:");
            foreach (var g in grades)
                Console.Write(g + ", ");
            Console.WriteLine();

            // 7. Check if any = 100

            foreach (var g in grades)
            {
                if (g == 100)
                {
                    Console.WriteLine($"Has 100: True");
                    break;
                }
            }

            // 8. Transform to string list
            var labels = new List<string>();
            foreach (var g in grades)
            {
                labels.Add($"Grade: {g}");
            }

            foreach (var s in labels)
                Console.WriteLine(s);
        }

        public static void Ex2()
        {
            // 1. create leaderboard
            var leaderboard = new SortedDictionary<int, string>();

            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            // 2. Print (auto sorted)
            foreach (var entry in leaderboard)
            {
                Console.WriteLine(entry.Key + " = " + entry.Value);
            }

            // 3. First key & value
            int firstKey = 0;
            string firstValue = "";
            foreach (var entry in leaderboard)
            {
                firstKey = entry.Key;
                firstValue = entry.Value;
                break;
            }
            Console.WriteLine($"First Key: {firstKey}");
            Console.WriteLine($"First Value: {firstValue}");

            // 4. Check if 500 exists
            Console.WriteLine(leaderboard.ContainsKey(500));

            // 5. Safe get 999
            if (leaderboard.TryGetValue(999, out string player))
                Console.WriteLine(player);
            else
                Console.WriteLine("Not Found");

            // 6. Remove 200
            leaderboard.Remove(200);

            Console.WriteLine("After removal:");
            foreach (var entry in leaderboard)
            {
                Console.WriteLine(entry.Key + " = " + entry.Value);
            }
        }

        public static void Ex3()
        {
            var phoneBook = new Dictionary<string, string>();

            phoneBook.Add("Ahmed", "010");
            phoneBook.Add("Sara", "011");
            phoneBook.Add("Ali", "012");
            phoneBook.Add("Mona", "015");

            // 2. Add
            phoneBook["Ahmed"] = "999";

            // 3. Duplicate
            phoneBook.TryAdd("Ahmed", "123");

            // 4. TryAdd
            bool added = phoneBook.TryAdd("Ahmed", "123");
            Console.WriteLine($"TryAdd success: {added}");

            // 5. Search non-existent
            Console.WriteLine(phoneBook.ContainsKey("Omar"));

            // 6. Get with fallback
            string result;
            if (phoneBook.TryGetValue("Omar", out string number))
                result = number;
            else
                result = "Not Found";

            Console.WriteLine(result);

            // 7. Keys
            foreach (var key in phoneBook.Keys)
                Console.Write(key + " ");
            Console.WriteLine();

            // Values
            foreach (var value in phoneBook.Values)
                Console.Write(value + " ");
            Console.WriteLine();
        }

        public static void Ex4()
        {
            var emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            Console.WriteLine($"Count: {emails.Count}");

            var A = new HashSet<int> { 1, 2, 3, 4, 5 };
            var B = new HashSet<int> { 4, 5, 6, 7, 8 };

            var union = new HashSet<int>(A);
            union.UnionWith(B);

            var intersect = new HashSet<int>(A);
            intersect.IntersectWith(B);

            var except = new HashSet<int>(A);
            except.ExceptWith(B);

            foreach (var x in union) Console.Write(x + " ");
            Console.WriteLine();

            foreach (var x in intersect) Console.Write(x + " ");
            Console.WriteLine();

            foreach (var x in except) Console.Write(x + " ");
            Console.WriteLine();

            var subset = new HashSet<int> { 1, 2 };
            Console.WriteLine(subset.IsSubsetOf(A));
        }

        public static void Ex5()
        {
            var queue = new Queue<string>();

            queue.Enqueue("Report.pdf");
            queue.Enqueue("Invoice.pdf");
            queue.Enqueue("Letter.docx");
            queue.Enqueue("Resume.pdf");
            queue.Enqueue("Photo.jpg");

            foreach (var doc in queue)
                Console.Write(doc + " ");
            Console.WriteLine();

            Console.WriteLine($"Count: {queue.Count}");

            Console.WriteLine($"Next: {queue.Peek()}");

            while (queue.Count > 0)
            {
                Console.WriteLine("Printing: " + queue.Dequeue());
            }

            bool success = queue.TryDequeue(out string docOut);
            Console.WriteLine($"TryDequeue success: {success}");
        }
        public static void Ex6()
        {
            var history = new Stack<string>();

            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            Console.WriteLine("Current: " + history.Peek());

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Leaving: " + history.Pop());
            }

            Console.WriteLine("Now at: " + history.Peek());

            var empty = new Stack<string>();
            bool popped = empty.TryPop(out string page);
            Console.WriteLine($"TryPop success: {popped}");
        }
    }
}