public class Solution {
    public int CharacterReplacement(string s, int k) {
        
        var set = new HashSet<char>(s);
        
        int res = 0;

        foreach(var c in set)
        {
            int l = 0;
            int count = 0;
            for(int r = 0; r < s.Length ; r++)
            {
                if(s[r] == c)
                {
                    count++;
                }

                while(l<s.Length && r - l + 1 - count > k)
                {
                    if(s[l] == c) count--;
                                        l++;

                }

                res = Math.Max(res, r - l + 1);
            }
        }

        return res;
    }
}
