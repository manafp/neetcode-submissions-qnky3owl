public class Solution {
    public int CharacterReplacement(string s, int k) {
        var dic = new Dictionary<char,int>();

        int maxf = 0, l = 0, res = 0;

        for(int r = 0; r<s.Length; r++)
        {
            if(dic.ContainsKey(s[r]))
            {
                dic[s[r]]++;
            }
            else
            {
                dic[s[r]] = 1;
            }

            maxf = Math.Max(maxf,dic[s[r]]);

            if( (r - l + 1) - maxf - k >0 )
            {
                dic[s[l]]-- ;
                l++;
            }

            res = Math.Max(res, r - l + 1);
        }

        return res;
    }
}
