public class Solution {
    public bool CheckInclusion(string s1, string s2) {
        var s1Array = s1.ToArray();

        Array.Sort(s1Array);

        var s1Sorted = new String(s1Array);

        for(int i = 0;i <= s2.Length - s1.Length; i++)
        {
            var s2Sub = s2.Substring(i,s1.Length);

            var s2SubArray = s2Sub.ToArray();

            Array.Sort(s2SubArray);

            if(s1Sorted == new String(s2SubArray)) return true;
        }

        return false;
    }
}
