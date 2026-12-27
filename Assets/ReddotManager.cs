
    using System;
    using System.Collections.Generic;

    public class ReddotManager
    {
        private static ReddotManager m_instance;

        public static ReddotManager Instance
        {
            get
            {
                if (m_instance == null)
                {
                    m_instance = new ReddotManager();
                }
                return m_instance;
            }
        }
        
        public TreeNode Root{get; private set;}
        private readonly HashSet<TreeNode> m_DirtyNodes=new HashSet<TreeNode>();
        private readonly List<TreeNode> m_Snapshot = new List<TreeNode>();
        private readonly Dictionary<string,TreeNode> m_AllNodes=new Dictionary<string,TreeNode>();

        private ReddotManager()
        {
            Root = new TreeNode("Root",null);
        }

        public string[] SplitPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new Exception("路径不能为空");       
            }
            return path.Split('/');
        }

        public TreeNode GetTreeNode(string path)
        {
            if (m_AllNodes.TryGetValue(path, out TreeNode cached))
            {
                return cached;
            }
            string[] parts=SplitPath(path);
            TreeNode cur=Root;
            for (int i = 0; i < parts.Length; i++)
            {
                TreeNode child=cur.GetChild(parts[i]);
                if (child == null)
                {
                    child.AddChild(parts[i]);
                }
                cur=child;
            }
            m_AllNodes[path] = cur;
            return cur;
        }

        public bool RemoveNode(string path)
        {
            string[] parts=SplitPath(path);
            TreeNode parent = Root;
            for (int i = 0; i < parts.Length - 1; i++)
            {
                parent = parent.GetChild(parts[i]);
                if (parent == null)
                {
                    return false;
                }
            }
            string childName=parts[parts.Length - 1];
            TreeNode target=parent.GetChild(childName);
            if (target == null)
            {
                return false;
            }

            if (!parent.RemoveChild(childName))
            {
                return false;
            }
            RemoveCacheRecursive(target);
            return true;
        }

        private void RemoveCacheRecursive(TreeNode target)
        {
            m_AllNodes.Remove(target.FullPath);
            for (int i = 0; i < target.Children.Count; i++)
            {
                RemoveCacheRecursive(target.Children[i]);
            }
        }

        public void MarkDirty(TreeNode node)
        {
            if (node == null || node == Root)
            {
                return;
            }
            m_DirtyNodes.Add(node);
        }

        public void Update()
        {
            if (m_AllNodes.Count == 0)
            {
                return;
            }

            while (m_DirtyNodes.Count > 0)
            {
                m_Snapshot.Clear();
                m_Snapshot.AddRange(m_DirtyNodes);
                m_DirtyNodes.Clear();
            }
            int maxDepth = 0;
            for (int i = 0; i < m_Snapshot.Count; i++)
            {
                if (m_Snapshot[i].Depth > maxDepth)
                {
                    maxDepth=m_Snapshot[i].Depth;
                }
            }

            for (int i = 0; i < m_Snapshot.Count; i++)
            {
                TreeNode node=m_Snapshot[i];
                if (node.Depth < maxDepth)
                {
                    continue;
                }
                m_Snapshot[i].RefreshValue();
            }
        }
        
    }
    
