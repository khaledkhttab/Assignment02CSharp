namespace Assignment02CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region check if that can divided by 3 and 4
            //Console.WriteLine("Enter the num and I will chenck if that can divided by 3 and 4");
           // Console.ReadLine();
            //int num = Convert.ToInt32(Console.ReadLine());
            //if (num % 3 == 0 && num % 4 == 0)
               // Console.WriteLine("Yes");
            //else
               // Console.WriteLine("No");

           // Console.ReadLine();

            #endregion

            #region positive negative
            //Console.WriteLine("Enter num I will check positive negative");
            //int num2 = Convert.ToInt32(Console.ReadLine());
            //if (num2 > 0)
            //    Console.WriteLine("Positive");
            //else if (num2 < 0)
            //    Console.WriteLine("Negative");
            //else
            //    Console.WriteLine("Zero"); 
            //Console.ReadLine();
            #endregion

            #region Max and Min Number
            //Console.WriteLine("Enter 3 num prints the max and min");
            //int num3 = Convert.ToInt32(Console.ReadLine());
            //int num4 = Convert.ToInt32(Console.ReadLine());
            //int num5 = Convert.ToInt32(Console.ReadLine());

            //int max = num3;
            //if (num4 < max && num5 < max)
            //    Console.WriteLine("Max is " + max);
            //else if (num4 > max && num5 < num4)
            //    Console.WriteLine("Max is " + num4);
            //else
            //    Console.WriteLine("Max is " + num5);
            //int min = num3;
            //if (num4 > min && num5 > min)
            //    Console.WriteLine("Min is " + min);
            //else if (num4 < min && num5 > num4)
            //    Console.WriteLine("Min is " + num4);
            //else
            //    Console.WriteLine("Min is " + num5);

            //Console.ReadLine(); 
            #endregion

            #region Even or Odd
            //Console.Write("Enter an integer number: ");
            //string input = Console.ReadLine();

            //bool success = int.TryParse(input, out int number);

            //if (!success)
            //    Console.WriteLine("Invalid input. Please enter an integer.");
            //    return;

            //if (number % 2 == 0)
            //    Console.WriteLine($"The number {number} is even.");
            //else
            //    Console.WriteLine($"The number {number} is odd.");
            #endregion

            #region Vowel or Consonant
            //Console.Write("Enter a single character: ");
            //string input = Console.ReadLine();

            //if (string.IsNullOrEmpty(input) || input.Length != 1)
            //{
            //    Console.WriteLine("Invalid input. Please enter a single character.");
            //    return;
            //}

            //char ch = char.ToLower(input[0]);

            //if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
            //{
            //    Console.WriteLine("Vowel");
            //}
            //else if (char.IsLetter(ch))
            //{
            //    Console.WriteLine("Consonant");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input. Not a letter.");
            //} 
            #endregion

            #region All num between this num and 1 
            //Console.WriteLine("Enter number");
            //int num6 = Convert.ToInt32(Console.ReadLine());
            //if (num >= 1)
            //{
            //    for (int i = 1; i <= num6; i++)
            //        Console.WriteLine(i);
            //}

            //if (num6 < 1)
            //{
            //    for (int i = 1; i >= num6; i--)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            #endregion

            #region multiplication Num to to 12.
            //Console.Write("Enter num :");
            //int num7 = Convert.ToInt32(Console.ReadLine());

            //for (int i = 1; i < 12; i++)
            //{
            //    Console.WriteLine($"{num7} x {i} = {num7 * i}");
            //}
            //Console.ReadLine();
            //#endregion

            //#region even numbers between 1 to this number
            //Console.WriteLine("Entter num");
            //int num8 = Convert.ToInt32(Console.ReadLine());
            //if (num8 < 2)
            //{
            //    Console.WriteLine("There is no even number between 1 and " + num8);
            //}
            //else
            //{
            //    for (int i = 2; i <= num8; i += 2)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            #endregion

            #region prints the power
            //Console.WriteLine("Enter Num");
            //int baseNum = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter power of this num");
            //int exponent = Convert.ToInt32(Console.ReadLine());
            //int result = 1;
            //for (int i = 1; i <= exponent; i++)
            //    result *= baseNum;

            //Console.WriteLine($"{baseNum} to the power of {exponent} is {result}");
            //#endregion

            //#region total and avg of 5 subjects
            //Console.WriteLine("Enter marks of five subjects");
            //int totalMarks = 0;
            //int[] subject;
            //subject = new int[5];
            //for (int i = 0; i < subject.Length; i++)
            //{
            //    Console.Write($"Subject {i + 1}: ");
            //    subject[i] = Convert.ToInt32(Console.ReadLine());
            //    totalMarks += subject[i];
            //}
            //double average = (double)totalMarks / subject.Length;
            //Console.WriteLine($"Total Marks: {totalMarks}");
            //Console.WriteLine($"Average Marks: {average}");

            #endregion

            #region Num of days at this month
            //Console.Write("Enter Month Number (1-12): ");
            //int month = Convert.ToInt32(Console.ReadLine());

            //int days;

            //switch (month)
            //{
            //    case 1:
            //    case 3:
            //    case 5:
            //    case 7:
            //    case 8:
            //    case 10:
            //    case 12:
            //        days = 31;
            //        break;
            //    case 4:
            //    case 6:
            //    case 9:
            //    case 11:
            //        days = 30;
            //        break;
            //    case 2:
            //        days = 28;
            //        break;
            //    default:
            //        Console.WriteLine("Invalid month number.");
            //        return;
            //}
            //Console.WriteLine($"Days in Month: {days}");
            #endregion

            #region Simple calculator
            //Console.Write("Enter first number: ");
            //double num1 = Convert.ToDouble(Console.ReadLine());

            //Console.Write("Enter second number: ");
            //double num2 = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Choose operation: +  -  *  /");
            //Console.Write("Enter operator: ");
            //char op = Console.ReadLine()[0];

            //double resullt;

            //switch (op)
            //{
            //    case '+':
            //        resullt = num1 + num2;
            //        break;
            //    case '-':
            //        resullt = num1 - num2;
            //        break;
            //    case '*':
            //        resullt = num1 * num2;
            //        break;
            //    case '/':
            //        if (num2 == 0)
            //        {
            //            Console.WriteLine("Error: Division by zero is not allowed!");
            //            return;
            //        }
            //        resullt = num1 / num2;
            //        break;
            //    default:
            //        Console.WriteLine("Invalid operator!");
            //        return;
            //}

            //Console.WriteLine($"Result: {num1} {op} {num2} = {resullt}");
            #endregion

            #region Reversed string
            //Console.WriteLine("Enter sentense :");
            //string sentence = Console.ReadLine();

            //string reversedSentence = "";
            //for (int i = sentence.Length - 1; i >= 0; i--)
            //    reversedSentence += sentence[i];

            //Console.WriteLine($"Reversed string: {reversedSentence}"); 
            #endregion

            #region Primary num beween this ring
            //Console.WriteLine("Starting number");
            //int startNum = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Ending number");
            //int endNum = Convert.ToInt32(Console.ReadLine());

            //if (endNum < 1 || startNum > endNum)
            //    Console.WriteLine("Numbers out of range for prime numbers.");

            //else
            //{
            //    Console.WriteLine($"The prime numbers between {startNum} and {endNum} are:");

            //    for (int nums = startNum; nums <= endNum; nums++)
            //    {
            //        if (IsPrime(nums))
            //        {
            //            Console.Write(nums + " ");
            //        }
            //    }
            //}


            //static bool IsPrime(int n)
            //{
            //    if (n < 2) return false; 
            //    for (int i = 2; i * i <= n; i++) 
            //    {
            //        if (n % i == 0) return false;
            //    }
            //    return true;
            //}

            #endregion

            #region convert to binary
            //Console.Write("Enter a number to convert: ");
            //int num0 = Convert.ToInt32(Console.ReadLine());

            //string binary = Convert.ToString(num0, 2);

            //Console.WriteLine($"Binary representation of {num0} is: {binary}");
            #endregion

            #region MyRegion
            //Console.WriteLine("Enter x1: ");
            //int x1 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter y1: ");
            //int y1 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Enter x2: ");
            //int x2 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter y2: ");
            //int y2 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Enter x3: ");
            //int x3 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter y3: ");
            //int y3 = Convert.ToInt32(Console.ReadLine());

            //int area = x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2);

            //if (area == 0)
            //{
            //    Console.WriteLine("The points lie on a straight line.");
            //}
            //else
            //{
            //    Console.WriteLine("The points do NOT lie on a straight line.");
            //}

            #endregion

            #region efficiency of workers
            //Console.Write("Enter the time taken by the worker (in hours): ");
            //double timeTaken = Convert.ToDouble(Console.ReadLine());

            //if (timeTaken >= 2 && timeTaken < 3)
            //{
            //    Console.WriteLine("Highly Efficient");
            //}
            //else if (timeTaken >= 3 && timeTaken < 4)
            //{
            //    Console.WriteLine("Increase Speed");
            //}
            //else if (timeTaken >= 4 && timeTaken <= 5)
            //{
            //    Console.WriteLine("Training Required");
            //}
            //else if (timeTaken > 5)
            //{
            //    Console.WriteLine("Leave the company");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid time entered.");
            //}
            #endregion

            #region matrix
            //Console.Write("Enter the size of the identity matrix: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j < n; j++)
            //        if (i == j)
            //            Console.Write("1 ");
            //        else
            //            Console.Write("0 ");

            //    Console.WriteLine();
            //}
            #endregion

            #region Sum elemnts at array
            //Console.Write("Enter the size of the array: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];
            //int sum = 0;

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"Enter element {i + 1}: ");
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //    sum += arr[i];
            //}
            //Console.WriteLine($"The sum of all elements is: {sum}");
            #endregion

            #region merge two array
            //Console.Write("Enter the size of the arrays: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr1 = new int[n];
            //int[] arr2 = new int[n];

            //Console.WriteLine("Enter elements of first array in ascending order:");
            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    arr1[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //Console.WriteLine("Enter elements of second array in ascending order:");
            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    arr2[i] = Convert.ToInt32(Console.ReadLine());
            //}
            //int[] merged = new int[2 * n];
            //int i1 = 0, i2 = 0, m = 0;

            //while (i1 < n && i2 < n)
            //{
            //    if (arr1[i1] <= arr2[i2])
            //        merged[m++] = arr1[i1++];
            //    else
            //        merged[m++] = arr2[i2++];
            //}

            //while (i1 < n)
            //    merged[m++] = arr1[i1++];
            //while (i2 < n)
            //    merged[m++] = arr2[i2++];

            //Console.WriteLine("Merged array in ascending order:");
            //for (int i = 0; i < merged.Length; i++)
            //{
            //    Console.Write(merged[i] + " ");
            //} 
            #endregion

            #region count the frequency of each element
            //Console.Write("Enter the size of the array: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"Enter element {i + 1}: ");
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}
            //bool[] counted = new bool[n];
            //for (int i = 0; i < n; i++)
            //{
            //    if (counted[i])
            //        continue;

            //    int count = 1;
            //    for (int j = i + 1; j < n; j++)
            //    {
            //        if (arr[i] == arr[j])
            //        {
            //            count++;
            //            counted[j] = true;
            //        }
            //    }

            //    Console.WriteLine($"{arr[i]} appears {count} time{(count > 1 ? "s" : "")}");
            //} 
            #endregion

            #region Max and min num at array
            //Console.Write("Enter the size of the array: ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int[] arr = new int[n];

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"Enter element {i + 1}: ");
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //int max = arr[0];
            //int min = arr[0];

            //for (int i = 1; i < n; i++)
            //{
            //    if (arr[i] > max)
            //        max = arr[i];
            //    if (arr[i] < min)
            //        min = arr[i];
            //}

            //Console.WriteLine($"Maximum element: {max}");
            //Console.WriteLine($"Minimum element: {min}"); .
            #endregion

            #region second largest element in array.
            //Console.Write("Enter the size of the array: ");
            //int n = Convert.ToInt32(Console.ReadLine());
           // int[] arr = new int[n];

           // for (int i = 0; i < n; i++)
           // {
           //     Console.Write($"Enter element {i + 1}: ");
          //      arr[i] = Convert.ToInt32(Console.ReadLine());
           // }

           // int largest = arr[0];
           // int secondLargest = int.MinValue;

           // for (int i = 1; i < n; i++)
           // {
               // if (arr[i] > largest)
              //  {
              //      secondLargest = largest;
             //       largest = arr[i];
             //   }

              //  else if (arr[i] > secondLargest && arr[i] < largest)
              //  {
              //      secondLargest = arr[i];
              //  }
           // }
            //if (secondLargest == int.MinValue)
              //  Console.WriteLine("There is no second largest element.");
           // else
             //   Console.WriteLine($"Second largest element: {secondLargest}");

            #endregion


        }
    }
}



