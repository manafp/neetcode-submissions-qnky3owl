public class Solution {
    public int LengthOfLongestSubstring(string s) {
       
       var dic = new Dictionary<char,int>();

       int res = 0, l = 0;

       for(int i = 0; i < s.Length ; i++)
       {
          if(dic.ContainsKey(s[i]))
          {
             l = Math.Max(l , dic[s[i]] + 1);
          }
          dic[s[i]] = i;

          res = Math.Max(res , i - l + 1);
       }

       return res;
    }
}
