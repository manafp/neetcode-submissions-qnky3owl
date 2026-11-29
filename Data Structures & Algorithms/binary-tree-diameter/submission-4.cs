/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public int DiameterOfBinaryTree(TreeNode root) {
          
          if(root == null) return 0;
          
          var sub = Math.Max(DiameterOfBinaryTree(root.left),DiameterOfBinaryTree(root.right));
          int left = MaximumHeight(root.left);
          int right = MaximumHeight(root.right);

          int diameter = left + right;

          return Math.Max(sub,diameter);
                
    }

    private int MaximumHeight(TreeNode root)
    {
        if(root == null) return 0;

        return 1 + Math.Max(MaximumHeight(root.left),MaximumHeight(root.right));
    }
}
