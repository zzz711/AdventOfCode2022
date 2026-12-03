var input = File.ReadAllText("input.txt");
const string pattern = "roygbv";
string waypoints = "roygbv";
int sum = 0;
int curpos = 0;

foreach (var color in input)
{
    curpos = waypoints.IndexOf(color, curpos + 1);
    while (curpos == -1)
    {
        waypoints += pattern;
        curpos = waypoints.IndexOf(color, curpos + 2);
    }
    waypoints = waypoints.Substring(curpos) + pattern;
    sum += curpos;
    curpos = 0;
}

Console.WriteLine(sum);

// Part 2

var weightedDict = new Dictionary<char, int>
{
    { 'r', 6 },
    { 'v', 5 },
    { 'b', 4 },
    { 'g', 3 },
    { 'y', 2 },
    { 'o', 1 },
};

var sortedIn = new string([.. input.OrderBy(x => weightedDict[x]).Reverse()]);
waypoints = "roygbv";
sum = 0;
curpos = 0;
var newPattern = string.Empty;

foreach (var color in sortedIn)
{
    curpos = waypoints.IndexOf(color, curpos + 1);
    while (curpos == -1)
    {
        waypoints += pattern;
        curpos = waypoints.IndexOf(color, curpos + 2);
    }
    waypoints = waypoints.Substring(curpos) + pattern;
    sum += curpos;
    curpos = 0;
}

Console.WriteLine(sum);