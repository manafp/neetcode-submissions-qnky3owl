public class MinStack {
    Stack<int> stack;
    Stack<int> minStack;
    public MinStack() {
        stack = new Stack<int>();
        minStack = new Stack<int>();
    }
    public void Push(int val) {

        if(stack.Count == 0)
        {
            stack.Push(val);
            minStack.Push(val);
            return;
        }

        var min = minStack.Peek();
        stack.Push(val);
        minStack.Push(Math.Min(min,val));
          
    }
    
    public void Pop() {
        if(stack.Count == 0) return;
        stack.Pop();
        minStack.Pop();
    }
    
    public int Top() {
        return stack.Peek();
    }
    
    public int GetMin() {
        return minStack.Peek();
    }
}
