/* Write a program in C# Sharp to find the sum of all array elements.
Test Data :
Input the number of elements to be stored in the array :3
Input 3 elements in the array :
element - 0 : 2
element - 1 : 5
element - 2 : 8
Expected Output :
Sum of all elements stored in the array is : 15
*/

Console.WriteLine("Input the number of elements to be stored in the array: ");
int numElements = Convert.ToInt32(Console.ReadLine());

int[] userArray = new int[numElements];
int sum = 0;

Console.WriteLine($"Input {numElements} in the array");

for (int i = 0; i < numElements; i++)
{
    Console.Write($"element -  {i} : ");
    userArray[i] = Convert.ToInt32(Console.ReadLine());
    sum += userArray[i];
}

Console.WriteLine($"Sum of all elements stored in the array is: {sum}");