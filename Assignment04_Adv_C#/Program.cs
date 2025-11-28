using System.Collections;

namespace Assignment04_Adv_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region question 1

            //int[] arr = { 1, 2, 3, 2, 1, 4, 2, 5, 1 };

            //Hashtable frequencyTable = new Hashtable();

            //foreach (int num in arr)
            //{
            //    if (frequencyTable.ContainsKey(num))
            //    {
            //        frequencyTable[num] = (int)frequencyTable[num] + 1;
            //    }
            //    else
            //    {
            //        frequencyTable.Add(num, 1);
            //    }
            //}

            //Console.WriteLine("Element Frequency:");
            //foreach (DictionaryEntry entry in frequencyTable)
            //{
            //    Console.WriteLine($"{entry.Key} → {entry.Value}");
            //}

            #endregion

            #region question 2

            //Hashtable table = new Hashtable();
            //table["A"] = 10;
            //table["B"] = 25;
            //table["C"] = 7;
            //table["D"] = 25;

            //object maxKey = null;
            //int maxValue = int.MinValue;

            //foreach (DictionaryEntry entry in table)
            //{
            //    int value = (int)entry.Value;

            //    if (value > maxValue)
            //    {
            //        maxValue = value;
            //        maxKey = entry.Key;
            //    }
            //}

            //Console.WriteLine($"Key with highest value: {maxKey}, Value: {maxValue}");
            #endregion

            #region question 3

            //Hashtable table = new Hashtable();
            //table["key1"] = "apple";
            //table["key2"] = "banana";
            //table["key3"] = "apple";

            //Console.Write("Enter target value: ");
            //string targetValue = Console.ReadLine();

            //bool found = false;

            //foreach (DictionaryEntry entry in table)
            //{
            //    if (entry.Value.ToString() == targetValue)
            //    {
            //        Console.WriteLine(entry.Key);
            //        found = true;
            //    }
            //}

            //if (!found)
            //{
            //    Console.WriteLine("Key not found");
            //}

            #endregion

            #region question 4

            //    string[] words = { "eat", "tea", "tan", "ate", "nat", "bat" };

            //    var result = GroupAnagrams(words);

            //    int groupNumber = 1;
            //    foreach (var group in result)
            //    {
            //        Console.WriteLine($"Group {groupNumber++}: {string.Join(", ", group)}");
            //    }
            //}

            //static List<List<string>> GroupAnagrams(string[] strs)
            //{
            //    Dictionary<string, List<string>> map = new Dictionary<string, List<string>>();

            //    foreach (var word in strs)
            //    {

            //        char[] chars = word.ToCharArray();
            //        Array.Sort(chars);
            //        string key = new string(chars);

            //        if (!map.ContainsKey(key))
            //            map[key] = new List<string>();

            //        map[key].Add(word);
            //    }


            //    return new List<List<string>>(map.Values);

            #endregion

            #region question 5

            //int[] arr = { 1, 2, 3, 4, 5, 2 };

            //bool result = ContainsDuplicates(arr);

            //Console.WriteLine(result ? "Duplicates found" : "No duplicates");
            #endregion

            #region question 6

            //SortedDictionary<int, string> students = new SortedDictionary<int, string>();


            //students.Add(102, "Ahmed");
            //students.Add(101, "Youssef");
            //students.Add(103, "Mona");

            //Console.WriteLine("Students after adding:");
            //PrintStudents(students);


            //students.Remove(102);

            //Console.WriteLine("\nStudents after removing ID=102:");
            //PrintStudents(students);


            //int targetId = 103;

            //if (students.TryGetValue(targetId, out string name))
            //{
            //    Console.WriteLine($"\nStudent with ID {targetId}: {name}");
            //}
            //else
            //{
            //    Console.WriteLine($"\nStudent ID {targetId} not found");
            //}


            #endregion

            #region question 7

            //SortedList<int, string> employees = new SortedList<int, string>();


            //employees.Add(1003, "Omar");
            //employees.Add(1001, "Youssef");
            //employees.Add(1002, "Sara");

            //Console.WriteLine("Employees after adding:");
            //PrintEmployees(employees);


            //employees.Remove(1003);
            //Console.WriteLine("\nEmployees after removing ID 1003:");
            //PrintEmployees(employees);


            //int targetId = 1002;
            //if (employees.TryGetValue(targetId, out string employeeName))
            //{
            //    Console.WriteLine($"\nEmployee with ID {targetId}: {employeeName}");
            //}
            //else
            //{
            //    Console.WriteLine($"\nEmployee with ID {targetId} not found.");
            //}

            #endregion

            #region question 8

            //int[] arr = { 1, 2, 4, 6, 7, 9 };
            //int N = 10; 

            //List<int> missing = FindMissingNumbers(arr, N);

            //Console.WriteLine("Missing numbers:");
            //foreach (int num in missing)
            //{
            //    Console.Write(num + " ");
            //}

            #endregion

            #region question 9

            //List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5, 1 };

            //HashSet<int> uniqueNumbers = new HashSet<int>(numbers);

            //Console.WriteLine("Unique values:");
            //foreach (int num in uniqueNumbers)
            //{
            //    Console.Write(num + " ");
            //}

            #endregion

            #region question 10

            //    Hashtable original = new Hashtable()
            //{
            //    { "A", 1 },
            //    { "B", 2 },
            //    { "C", 3 }
            //};

            //    Hashtable swapped = new Hashtable();

            //    foreach (DictionaryEntry entry in original)
            //    {
            //        swapped.Add(entry.Value, entry.Key);
            //    }

            //    Console.WriteLine("Swapped Hashtable:");
            //    foreach (DictionaryEntry entry in swapped)
            //    {
            //        Console.WriteLine($"{entry.Key} : {entry.Value}");
            //    }

            #endregion

            #region question 11

            //int[] set1 = { 1, 2, 3, 4 };
            //int[] set2 = { 3, 4, 5, 6 };

            //HashSet<int> unionSet = new HashSet<int>(set1);
            //unionSet.UnionWith(set2);

            //Console.WriteLine("Union of sets:");
            //foreach (int item in unionSet)
            //{
            //    Console.Write(item + " ");
            //}

            #endregion

            #region question 12


            //    Dictionary<string, int> dict = new Dictionary<string, int>()
            //{
            //    {"apple", 1},
            //    {"animal", 2},
            //    {"airport", 3},
            //    {"banana", 4}
            //};


            //    Console.Write("Enter target character: ");
            //    char targetChar = Console.ReadLine()[0]; // نفترض أن المستخدم يدخل حرف واحد


            //    int count = 0;
            //    foreach (var key in dict.Keys)
            //    {
            //        if (key.StartsWith(targetChar.ToString(), StringComparison.OrdinalIgnoreCase))
            //        {
            //            count++;
            //        }
            //    }


            //    Console.WriteLine("Count of keys starting with '" + targetChar + "': " + count);

            #endregion

            #region question 13

            //SortedSet<int> sortedSet = new SortedSet<int>() { 1, 3, 5, 7, 9, 11 };


            //Console.Write("Enter target integer: ");
            //int target = int.Parse(Console.ReadLine());

            //List<int> greaterElements = new List<int>();

            //foreach (int item in sortedSet)
            //{
            //    if (item > target)
            //    {
            //        greaterElements.Add(item);
            //    }
            //}


            //Console.WriteLine("Elements greater than " + target + ":");
            //foreach (int item in greaterElements)
            //{
            //    Console.Write(item + " ");
            //}


            #endregion

            #region question 14

        //    SortedList<int, int> sortedList = new SortedList<int, int>()
        //{
        //    {1, 10},
        //    {2, 15},
        //    {3, 8},
        //    {4, 7},
        //    {5, 12}
        //};

           
        //    List<int> evenValueKeys = new List<int>();

        //    foreach (var kvp in sortedList)
        //    {
        //        if (kvp.Value % 2 == 0) 
        //        {
        //            evenValueKeys.Add(kvp.Key);
        //        }
        //    }

            
        //    Console.WriteLine("Keys with even values:");
        //    foreach (int key in evenValueKeys)
        //    {
        //        Console.Write(key + " ");
        //    }

            #endregion
        }

        #region question 5
        //public static bool ContainsDuplicates(int[] arr)
        //{
        //    HashSet<int> set = new HashSet<int>();

        //    foreach (int num in arr)
        //    {
        //        if (set.Contains(num))
        //            return true;   

        //        set.Add(num);
        //    }

        //    return false; 
        //}

        #endregion

        #region question 6

        //static void PrintStudents(SortedDictionary<int, string> dict)
        //{
        //    foreach (var entry in dict)
        //    {
        //        Console.WriteLine($"ID: {entry.Key}, Name: {entry.Value}");
        //    }
        //}

        #endregion

        #region question 7

        //static void PrintEmployees(SortedList<int, string> list)
        //{
        //    foreach (var employee in list)
        //    {
        //        Console.WriteLine($"ID: {employee.Key}, Name: {employee.Value}");
        //    }
        //}

        #endregion

        #region question 8

        //static List<int> FindMissingNumbers(int[] nums, int N)
        //{
        //    HashSet<int> set = new HashSet<int>(nums);
        //    List<int> missing = new List<int>();

        //    for (int i = 1; i <= N; i++)
        //    {
        //        if (!set.Contains(i))
        //        {
        //            missing.Add(i);
        //        }
        //    }

        //    return missing;
        //}

        #endregion


    }
}
