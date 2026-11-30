public class Solution {
    public int LengthOfLongestSubstring(string s) {


        var dic = new Dictionary<char,int>();

        int l=0,res = 0;

        for(int r = 0;r<s.Length;r++)
        {
            if(dic.ContainsKey(s[r]))
            {
                l = Math.Max(l,dic[s[r]] + 1);
            }
            dic[s[r]] = r;
            res = Math.Max(res,r - l + 1);
        }

        return res;
    }
}
