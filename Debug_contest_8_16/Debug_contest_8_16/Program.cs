public class Solution
{
    public static void Main()
    {
        int[][] drones = [[-18, 4, 10], [-16, 23, 29], [18, 21, 87], [0, 10, 47], [-20, 25, 51], [-25, -9, 69]];
        int[] target = [-18, 4];
        Solution s = new Solution();
        int result=s.NearestDrone(drones, target);
        Console.WriteLine(result);
    }
    public int NearestDrone(int[][] drones, int[] target)
    {
        int finalIndex = -1;
        int lastDifference = 0;
        Dictionary<int, int> finalDifference = new Dictionary<int, int>();
        for (int i = 0; i < drones.Length; i++)
        {
            int difference = Math.Abs(drones[i][0] - target[0]) + Math.Abs(drones[i][1] - target[1]);
            finalDifference.Add(i, difference);
            int lastIndexOfValue = finalDifference.First(kvp => kvp.Value == difference).Key;
            if (i == 0 && difference < drones[i][2])
            {
                lastDifference = difference;
            }
            if (difference <= drones[i][2])
            {
                if (difference<lastDifference)
                {
                    lastDifference = difference;
                    finalIndex = i;
                }
                else if (difference == lastDifference)
                {
                    if (lastIndexOfValue>i)
                    {
                        finalIndex = i;
                    }
                    if (lastIndexOfValue==i)
                    {
                        finalIndex = i;
                    }
                }
                else if (difference > lastDifference && lastDifference == 0 && i==0)
                {
                    finalIndex = i;
                    lastDifference = difference;
                }
            }
        }
        return finalIndex;
    }
}