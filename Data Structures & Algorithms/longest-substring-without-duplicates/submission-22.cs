public class Solution {
    public int LengthOfLongestSubstring(string s) {

        var set = new HashSet<char>();

        int res = 0, l = 0;

        for(int i = 0;i < s.Length;i++)
        {
            while(!set.Add(s[i]))
            {
                set.Remove(s[l]);
                l++;
            }

            res = Math.Max(res,i - l + 1);
        }

        return res;
    }
}
