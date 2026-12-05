internal class Program
{
    private void PartOne(List<string> data)
    {
        uint squares = 0;

        for(int i = 0;  i < data.Count -1; i++)
        {
            for(int j = 0; j < data[i].Length -1; j++)
            {
                if (!data[i].Contains('#'))
                    break;
                else if (data[i][j] != '#')
                    continue;
                int index = data[i].IndexOf('#', j+1);
                while (index != -1)
                {
                    int distance = index - j;
                    if(distance + i < data.Count && data[distance + i][j] == '#' && data[distance + i][index] == '#')
                        squares++;
                    index = data[i].IndexOf('#', index+1);
                }
            }
        }
        Console.WriteLine(squares);
    }

    private static void Main(string[] args)
    {
        var data = File.ReadAllLines("input.txt").ToList();
        Program program = new();
        program.PartOne(data);
    }
}