
    using UnityEngine;

    public class ReddotTest : MonoBehaviour
    {
        private TreeNode a;
        private TreeNode b;
        private TreeNode c;

        void Start()
        {
            c = ReddotManager.Instance.GetTreeNode("A/C");
            b = ReddotManager.Instance.GetTreeNode("A/B");
            a = b.Parent;
            a=c.Parent;
            c.ChangeValue(1);
            b.ChangeValue(1);
        }
        
        
        private void Update()
        {
            ReddotManager.Instance.Update();
        }
    }

   
