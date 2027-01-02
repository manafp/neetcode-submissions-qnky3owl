public class Solution {
    public bool CheckInclusion(string s1, string s2) {
        
        var s1Array = new int[26];
        var s2Array = new int[26];

        for(int i = 0; i<s1.Length; i++)
        {
            s1Array[s1[i] - 'a']++;
            s2Array[s2[i] - 'a']++;
        }
        int matches = 0;

        for(int i =0; i< 26;i++)
        {
            if(s1Array[i] == s2Array[i])
            {
                matches++;
            }
            
        }
        int l =0;
        for(int r = s1.Length; r < s2.Length ; r++)
        {
            if(matches == 26) return true;
            
            var index = s2[r] - 'a';
            s2Array[index]++;
            if(s1Array[index] == s2Array[index])
            {
                matches++;
            }
            else if(s1Array[index] == s2Array[index] - 1)
            {
                matches--;
            }

            index = s2[l] - 'a';

            s2Array[index]--;  
            if(s1Array[index] == s2Array[index])
            {
                matches++;
            }
            else if(s1Array[index] == s2Array[index] + 1)
            {
                matches--;
            }
            l++;
        }

        return matches == 26;
    }
}
