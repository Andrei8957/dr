// See https://aka.ms/new-console-template for more information
Console.WriteLine("napishi list ot chisla - ");
List<double> nums = Console.ReadLine().Split(' ').Select(double.Parse).ToList();
double sum = 0;
for (int i = 0; i < nums.Count; i++)
{
    sum += nums[i];
}
Console.WriteLine(sum);
