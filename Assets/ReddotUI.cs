
    using UnityEngine;
    using UnityEngine.UI;

    public class ReddotUI : MonoBehaviour
    {
        public string path = "A/B/C";
        public Text label;
        private TreeNode node;

        void Awake()
        {
            label=GetComponentInChildren<Text>();
        }

        void Start()
        {
            node=ReddotManager.Instance.GetTreeNode(path);
            node.AddListener(OnValueChange);
        }

        void OnValueChange(int value)
        {
            label.text=value>0?value.ToString():"";
        }

        void OnDestroy()
        {
            if (node != null)
            {
                node.RemoveListener(OnValueChange);
            }
        }
    }
