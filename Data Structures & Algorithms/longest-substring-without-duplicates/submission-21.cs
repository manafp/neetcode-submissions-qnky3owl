public class Solution {
    public int LengthOfLongestSubstring(string s) {

        var mp = new Dictionary<char,int>();

        int res = 0,l = 0;

        for(int i = 0; i < s.Length; i++)
        {

            if(mp.ContainsKey(s[i]))
            {
                if(mp[s[i]] >= l)
                 l = Math.Max(l , mp[s[i]]) + 1;
            }

            mp[s[i]] = i;
            res = Math.Max(res, i - l + 1);

        }
        return res;
    }
}
