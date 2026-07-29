
namespace taasskk2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();
            string choice;
            do
            {
                Console.WriteLine(
                                  "p-print numbers \n" +
                                  "A-Add numbers \n" +
                                  "M-display mean of the numbers \n" +
                                  "S-display the smallest number \n" +
                                  "L-display the largest number \n" +
                                  "R-clear the list \n" +
                                  "k-search for a number \n" +
                                  "C-count the  sum of the numbers in the list \n" +
                                  "q-Quit"
                                  );

                Console.WriteLine("enter your choice: ");
                choice = Console.ReadLine();


                switch (choice)
                {
                    case "p":
                    case "P":

                        if (list.Count > 0)
                        {
                            Console.Write("[" + " ");
                            for (int i = 0; i < list.Count; i++)
                            {
                                Console.Write(list[i]);

                                if (i < list.Count - 1)
                                {
                                    Console.Write(" ");
                                }
                            }
                            Console.WriteLine(" " + "]");
                        }
                        else
                        {
                            Console.WriteLine("The list is empty.");
                        }

                        break;

                    case "A":
                    case "a":

                        string flag;
                        do
                        {

                            Console.WriteLine("Enter a number to add: ");

                            int number = Convert.ToInt32(Console.ReadLine());
                            bool found = false;
                            for (int i = 0; i < list.Count; i++)
                            {
                                if (list[i] == number)
                                {
                                    found = true;
                                    break;

                                }
                            }
                            if (found)
                            {
                                Console.WriteLine("Number already exists in the list.");
                            }
                            else
                            {
                                list.Add(number);
                                Console.WriteLine($"{number} added to the list.");
                            }
                          
                            Console.WriteLine("do you want to add another number? (y/n)");
                            flag = Console.ReadLine().Trim();
                        }
                        while (flag == "y" || flag == "Y");

                        break;

                    case "M":
                    case "m":
                        if (list.Count > 0)
                        {
                            double sum = 0;
                            for (int i = 0; i < list.Count; i++)
                            {
                                sum += list[i];
                            }
                            double mean = sum / list.Count;
                            Console.WriteLine($"The mean of the numbers is: {mean}");
                        }
                        else
                        {
                            Console.WriteLine("unable to calculate mean-no data.");
                        }

                        break;

                    case "S":
                    case "s":
                        if (list.Count > 0)
                        {
                            int smallest = list[0];
                            for (int i = 1; i < list.Count; i++)
                            {
                                if (list[i] < smallest)
                                {
                                    smallest = list[i];
                                }
                            }
                            Console.WriteLine($"The smallest number is: {smallest}");
                        }
                        else
                        {
                            Console.WriteLine("unable to determine the smallest number-no data.");
                        }

                        break;

                    case "L":
                    case "l":
                        if (list.Count > 0)
                        {
                            int largest = list[0];
                            for (int i = 1; i < list.Count; i++)
                            {
                                if (list[i] > largest)
                                {
                                    largest = list[i];
                                }
                            }
                            Console.WriteLine($"The largest number is: {largest}");

                        }
                        else
                        {
                            Console.WriteLine("unable to determine the largest number-no data.");
                        }

                        break;

                    case "k":
                    case "K":

                        int key;

                        if (list.Count == 0)
                        {
                            Console.WriteLine("The list is empty.");
                            break;
                        }

                        Console.WriteLine("Enter the number to search for: ");
                        key = Convert.ToInt32(Console.ReadLine());

                        bool foundKey = false;
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (list[i] == key)
                            {
                                foundKey = true;
                                Console.WriteLine($"Number {key} found at index {i}");
                                break;

                            }
                        }



                        if (!foundKey)
                        {
                            Console.WriteLine($"The number {key} is not found in the list.");
                        }

                        break;

                    case "r":
                    case "R":
                        list.Clear();
                        Console.WriteLine("The list has been cleared." + " [  ] ");
                        break;



                    case "C":
                    case "c":

                        if (list.Count > 0)
                        {
                            int sum = 0;
                            for (int i = 0; i < list.Count; i++)
                            {
                                sum += list[i];
                            }
                            Console.WriteLine($"The sum of the numbers in the list is: {sum}");
                        }
                        else
                        {
                            Console.WriteLine("unable to calculate sum-no data.");
                        }
                        break;
                    
                    case "Q":
                    case "q":
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            } while (choice != "Q" && choice != "q");
        }
    }
}
