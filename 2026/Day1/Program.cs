internal class Program
{
    public record EntryCount(string Entry, int Count);

    private void Product(List<EntryCount> data)
    {
        double product = 1;
        data.ForEach(x => product = Double.Parse(x.Entry) * product);
        Console.WriteLine(product);
    }

    private void PartOne(List<string> data)
    {
        var counts = data.GroupBy(n => n).Select(g => new EntryCount(g.Key, g.Count())).ToList();
        counts = counts.OrderByDescending(c => c.Count).ToList().GetRange(0, 3);
        Product(counts);
    }

    private void PartTwo(List<string> data)
    {
        var counts = data.GroupBy(n => n).Select(g => new EntryCount(g.Key, g.Count())).ToList();
        counts = counts.OrderByDescending(c => c.Count).Reverse().ToList().GetRange(0, 3);
        Product(counts);
    }

    private static void Main(string[] args)
    {
        var file = File.ReadAllLines("/home/zzz711/Documents/AoC/2026/Day1/input.txt").ToList();
        var program = new Program();
        program.PartOne(file);
        program.PartTwo(file);
    }
}