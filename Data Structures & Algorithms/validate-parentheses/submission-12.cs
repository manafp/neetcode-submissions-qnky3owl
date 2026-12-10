public class Solution {
    public bool IsValid(string s) {
        var dic = new Dictionary<char,char>()
        {
            {'}','{'},
            {')','('},
            {']','['}
        };
        var stack = new Stack<char>();
        foreach(char c in s)
        {
            if(c == '{' || c == '[' || c == '(')
            {
                stack.Push(c);
            }
            else
            {
                if(stack.Count == 0) return false;
                var pop = stack.Pop();

                if(dic[c] != pop) return false;
            }
        }

        return stack.Count == 0;
    }
}
