using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class GridHelper
    {
        public static void BuildColumns<T>(DataGridView grid)
        {
            grid.Columns.Clear();
            grid.AutoGenerateColumns = false;

            var properties = typeof(T).GetProperties();

            foreach (var prop in properties)
            {
                var attr = prop.GetCustomAttribute<GridAttribute>();
                if (attr == null)
                    continue;

                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.DataPropertyName = prop.Name;
                col.HeaderText = attr.Title;

                grid.Columns.Add(col);
            }
        }
    }
}
