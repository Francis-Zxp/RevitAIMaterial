using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace RevitAIMaterial.Extensions
{
    public static class CollectionExtensions
    {
        /// <summary>
        /// 为 ObservableCollection 添加批量添加功能
        /// </summary>
        /// <typeparam name="T">集合元素类型</typeparam>
        /// <param name="collection">要扩展的集合</param>
        /// <param name="items">要添加的项目</param>
        public static void AddRange<T>(this ObservableCollection<T> collection, IEnumerable<T> items)
        {
            if (items == null) return;
            
            foreach (var item in items)
            {
                collection.Add(item);
            }
        }
    }
} 