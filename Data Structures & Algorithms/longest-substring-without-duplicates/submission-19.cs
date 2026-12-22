public class Solution {
    public int LengthOfLongestSubstring(string s) {

        var set = new HashSet<char>();
        int count = 0,l = 0;
        for(int i = 0;i < s.Length ; i++)
        {
            while(!set.Add(s[i]))
            {
                set.Remove(s[l]);
                l++;
            }

            count = Math.Max(count , i - l + 1);
        }

        return count;
    }
}
