public class Solution {
    public int LengthOfLongestSubstring(string s) {

       var set = new HashSet<char>();

       int l = 0;
       int r = 0;
       int sum = 0;
       while(r < s.Length)
       {
         
          while(set.Contains(s[r]))
          {
             set.Remove(s[l]);
             l++;
          }
          set.Add(s[r]);
          sum = Math.Max(sum, r - l + 1);
          r++;
       }

       return sum;
    }
}
