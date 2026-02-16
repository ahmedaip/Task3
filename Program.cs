namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char option;
            List <int> x = new List <int>();
            while (true)
            {

                Console.WriteLine("Meue Options");
                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("M - Dispaly mean of the nunmbers");
                Console.WriteLine("S - Display th smallest number");
                Console.WriteLine("L - Display th largest number");
                Console.WriteLine("F - Find a number in the list");
                Console.WriteLine("C - Clear the list");
                Console.WriteLine("Q - Quit");
                Console.WriteLine("--------------------");
                Console.WriteLine("\nEnter your choice\n");
 
                option = Convert.ToChar(Console.ReadLine());


                if (option == 'P' || option == 'p')
                {
                    if (x.Count > 0)
                    {
                        Console.WriteLine("\nThe List\n======================");
                        Console.Write("\n[ ");
                        for (int i = 0; i < x.Count; i++)
                        {
                            Console.Write($"{x[i]} ");
                        }
                        Console.WriteLine("]\n");
                    }
                    else
                        Console.WriteLine("\n[]- The list is empty..!\n");
                }

                else if (option == 'A' || option == 'a')
                {
                    Console.WriteLine("Enter the number : ");
                    int number = Convert.ToInt32(Console.ReadLine());
                    bool s = true;         //for cancelling duplicates
                    for (int i = 0; i < x.Count; i++)
                    {
                        if (x[i] == number)
                        {
                            s = false;
                        }
                    }
                    //for reject duplicates
                    if (s)
                    {
                        x.Add(number);
                        Console.WriteLine($"\n{number} : is added ..!\n");
                    }
                    else
                        Console.WriteLine($"\nNumber {number} is here already..!\n");

                }

                else if (option == 'M' || option == 'm')
                {
                    double sum = 0;
                    if (x.Count > 0)
                    {
                        for (int i = 0; i < x.Count; i++)
                        {
                            sum += x[i];
                        }
                        Console.WriteLine($"\nThe mean of list : {(double)sum / x.Count}\n");
                    }
                    else
                        Console.WriteLine("\nUnable to calculatethe mean - no data\n");
                }
                else if (option == 'S' || option == 's')
                {
                    if (x.Count > 0)
                    {
                        int min = x[0];
                        for (int i = 0; i < x.Count; i++)
                        {
                            if (min > x[i])
                            {
                                min = x[i];
                            }
                        }
                        Console.WriteLine($"\nThe Smallest number of list : {min}\n");
                    }
                    else
                        Console.WriteLine("\nUnable to determine the samlllest number - list is empty ..!\n");

                }
                else if (option == 'L' || option == 'l')
                {
                    if (x.Count > 0)
                    {
                        int max = x[0];
                        for (int i = 0; i < x.Count; i++)
                        {
                            if (max < x[i])
                            {
                                max = x[i];
                            }
                        }
                        Console.WriteLine($"\nThe Largest number of list : {max}\n");
                    }
                    else
                        Console.WriteLine("\nUnable to determine the largest number - list is empty ..!\n");

                }
                else if (option == 'F' || option == 'f')
                {
                    if (x.Count > 0)
                    {
                        Console.WriteLine("Enter the number : ");
                        int number = Convert.ToInt32(Console.ReadLine());
                        bool f = false;
                        for (int i = 0; i < x.Count; i++)
                        {
                            if (x[i] == number)
                            {
                                Console.WriteLine($"\nThe number : {x[i]} founded in index : {i}\n");
                                f = true;
                            }

                        }
                        if (f == false)
                            Console.WriteLine("\nNot Found\n");
                    }
                    else
                        Console.WriteLine("\nFailed action , the list is empty\n");
                }


                else if (option == 'C' || option == 'c')
                {
                    x.Clear();
                    Console.WriteLine("\nThe list is clear now\n");
                }

                else if (option == 'Q' || option == 'q')
                {
                    Console.WriteLine("\nGood bye...!\n");
                    break;
                }

                //My Ideas..
                //1 - Sort ascending
                else if (option == 'K' || option == 'k')
                {
                    if (x.Count > 0)
                    {
                        int a;
                        for (int i = 0; i < x.Count; i++)
                        {
                            for (int j = i + 1; j < x.Count; j++)
                            {
                                if (x[i] > x[j]) ;
                                {
                                    a = x[i];
                                    x[i] = x[j];
                                    x[j] = a;
                                }
                            }
                        }
                        Console.WriteLine("\nThe list is sorted\n");
                    }
                    else
                        Console.WriteLine("\nCan't Sort - the list is empty ..!\n");
                }


                //2 - Make numbers in list positive -> negative and make negative -> poistive
                else if (option == 'N' || option == 'n')
                {
                    if (x.Count > 0)
                    {
                        for (int i = 0; i < x.Count; i++)
                        {
                            x[i] = x[i] - (2 * x[i]);
                        }
                    }
                    else
                        Console.WriteLine("\nFailed the list is empty\n");
                }


                else
                {
                    Console.WriteLine("\nUnkown Selection ");
                    Console.WriteLine("Please try again ..!\n");
                }

            }
        }
    }
}
