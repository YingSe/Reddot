using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeNode
{
    public string Name { get;private set; }
    public TreeNode Parent { get; private set; }
    public int Value { get; private set; }
    public int Depth { get; private set; }
    private string m_FullPath;

    public string FullPath
    {
        get
        {
            if (m_FullPath == null)
            {
                if (Parent == null)
                {
                    m_FullPath = "";
                }
                else if (Parent.Parent == null)
                {
                    m_FullPath = Name;
                }
                else m_FullPath =Parent.FullPath + "/" + Name;
            }
            return m_FullPath;
        }
    }
    private readonly List<TreeNode> m_Children = new List<TreeNode>();
    private readonly List<Action<int>> m_ValueChanged=new List<Action<int>>();
    private readonly Dictionary<string,TreeNode> m_ChildIndex=new Dictionary<string,TreeNode>();

    public IReadOnlyList<TreeNode> Children => m_Children;

    public TreeNode(string name, TreeNode parent)
    {
        Name = name;
        Parent = parent;
        Value = 0;
        Depth = parent==null?0:parent.Depth+1;
    }

    public void AddListener(Action<int> callback)
    {
        if (callback == null)
        {
            return;
        }
        m_ValueChanged.Add(callback);
        callback(Value);
    }

    public void RemoveListener(Action<int> callback)
    {
        if (callback == null)
        {
            return;
        }
        m_ValueChanged.Remove(callback);
    }

    private void SetValue(int newValue)
    {
        if (Value == newValue)
        {
            return;
        }
        Value = newValue;
        for (int i = 0; i < m_ValueChanged.Count; i++)
        {
            m_ValueChanged[i](Value);
        }
    }

    public TreeNode AddChild(string name)
    {
        if (m_ChildIndex.TryGetValue(name, out TreeNode existing))
        {
            return existing;
        }
        TreeNode child=new TreeNode(name, this);
        m_Children.Add(child);
        m_ChildIndex.Add(name, child);
        ReddotManager.Instance.MarkDirty(this);
        return child;
    }

    public TreeNode GetChild(string name)
    {
        m_ChildIndex.TryGetValue(name, out TreeNode child);
        return child;
    }

    public bool RemoveChild(string name)
    {
        if (!m_ChildIndex.TryGetValue(name, out TreeNode child))
        {
            return false;
        }
        m_Children.Remove(child);
        m_ChildIndex.Remove(name);
        ReddotManager.Instance.MarkDirty(this);
        return true;
    }

    public void ChangeValue(int newValue)
    {
        if (m_Children.Count > 0)
        {
            throw new Exception("Cannot change the value of a child");
        }
        SetValue(newValue);
        ReddotManager.Instance.MarkDirty(Parent);
    }

    public void RefreshValue()
    {
        if (Parent == null)
        {
            return;
        }

        int sum = 0;
        for (int i = 0; i < m_Children.Count; i++)
        {
            sum += m_Children[i].Value;
        }

        if (Value == sum)
        {
            return;
        }
        SetValue(sum);
        ReddotManager.Instance.MarkDirty(Parent);
    }
    
    
    
}
