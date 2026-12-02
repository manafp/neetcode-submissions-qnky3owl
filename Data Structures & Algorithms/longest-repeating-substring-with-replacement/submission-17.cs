public class Solution {
    public int CharacterReplacement(string s, int k) {
        var freq = new Dictionary<char,int>();

        int res = 0;

        int maxF = 0 , l = 0;
        for(int r = 0;r < s.Length; r++)
        {
            if(freq.ContainsKey(s[r]))
            {
                freq[s[r]]++;
            }
            else
            {
                freq[s[r]] = 1;
            }

            maxF = Math.Max(maxF,freq[s[r]]);
            if(( r - l + 1) - maxF > k)
            {
                if(s[l] == maxF)
                {
                    freq[s[l]]--;
                }
                l++;
            }
            res = Math.Max(res,(r - l + 1));

        }
        return res;
    }
}
