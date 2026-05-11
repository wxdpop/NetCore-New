using System;
using System.Collections.Generic;
using System.Linq;

namespace PXTNetCore.Common
{
    public class TreeNodeData
    {
        /// <summary>
        /// 节点ID
        /// </summary>
        public string NodeID { get; set; }
        /// <summary>
        /// 父节点ID
        /// </summary>
        public string ParentNodeID { get; set; }
        /// <summary>
        /// 节点名称
        /// </summary>
        public string NodeName { get; set; }
        /// <summary>
        /// 类型（1-区域，2-楼宇，3-单元，4-门禁设备，5-视频设备，6-部门，7-人员，8-停车场，9-机构）
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 扩展数据
        /// </summary>
        public dynamic Data { get; set; }
        /// <summary>
        /// 子节点
        /// </summary>
        public List<TreeNodeData> Children { get; set; }
    }
    public class TreeNodeByZTree
    {
        /// <summary>
        /// 节点唯一索引值，用于对指定节点进行各类操作 String/Number 任意唯一的字符或数字
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 节点名称的属性名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 父节点Id
        /// </summary>
        public string pId { get; set; }
        ///// <summary>
        ///// 节点图标
        ///// </summary>
        //public string icon { get; set; }
        ///// <summary>
        ///// 节点是否被隐藏
        ///// </summary>
        //public bool? isHidden { get; set; } = false;
        ///// <summary>
        ///// true 表示此节点不显示 checkbox / radio，不影响勾选的关联关系，不影响父节点的半选状态。
        ///// </summary>
        //public bool? nocheck { get; set; }=false;
        ///// <summary>
        ///// false 表示节点为 折叠 状态
        ///// </summary>
        //public bool? open { get; set; } = false;
        ///// <summary>
        ///// 同超链接 target 属性: "_blank", "_self" 或 其他指定窗口名称
        ///// </summary>
        //public string target { get; set; }
        ///// <summary>
        ///// 节点链接的目标 URL
        ///// </summary>
        //public string url { get; set; }
        ///// <summary>
        ///// true 表示节点的输入框被勾选
        ///// </summary>
        //public bool? @checked { get; set; } = false;
    }
    public class TreeNodeDataHelper
    {
        public static List<TreeNodeData> BuildTree(List<TreeNodeData> list, string rootParentId)
        {
            var ret = list.Where(w => w.ParentNodeID == rootParentId).ToList();
            ret.ForEach(i => {
                BuildTree(i, list);
            });
            return ret;
        }
        static TreeNodeData BuildTree(TreeNodeData tree, List<TreeNodeData> list)
        {
            tree.Children = list.Where(w => w.ParentNodeID == tree.NodeID).ToList();
            if(tree.Children != null && tree.Children.Count > 0)
            {
                tree.Children.ForEach(i => {
                    BuildTree(i, list);
                });
            }
            return tree;
        }
    }
    //public class TreeNodeDataHelperByLayUI
    //{
    //    public static List<TreeNodeByLayUI> BuildTree(List<TreeNodeByLayUI> list, string rootParentId)
    //    {
    //        var ret = list.Where(w => w.ParentNodeID == rootParentId).ToList();
    //        ret.ForEach(i => {
    //            BuildTree(i, list);
    //        });
    //        return ret;
    //    }
    //    static TreeNodeByLayUI BuildTree(TreeNodeByLayUI tree, List<TreeNodeByLayUI> list)
    //    {
    //        tree.children = list.Where(w => w.ParentNodeID == tree.id).ToList();
    //        if (tree.children != null && tree.children.Count > 0)
    //        {
    //            tree.children.ForEach(i => {
    //                BuildTree(i, list);
    //            });
    //        }
    //        return tree;
    //    }
    //}

}
