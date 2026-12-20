using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace TecnocrilERP.UI
{
    /// <summary>
    /// BindingList generica com suporte nativo a ordenacao (ASC/DESC) ao clicar
    /// no cabecalho de qualquer coluna de um DataGridView.
    /// </summary>
    public class SortableBindingList<T> : BindingList<T>
    {
        private bool _isSorted;
        private PropertyDescriptor _sortProperty;
        private ListSortDirection _sortDirection = ListSortDirection.Ascending;

        public SortableBindingList() : base() { }

        public SortableBindingList(IList<T> list) : base(list) { }

        public SortableBindingList(IEnumerable<T> items) : base(new List<T>(items)) { }

        protected override bool SupportsSortingCore => true;
        protected override bool IsSortedCore => _isSorted;
        protected override PropertyDescriptor SortPropertyCore => _sortProperty;
        protected override ListSortDirection SortDirectionCore => _sortDirection;

        protected override void ApplySortCore(PropertyDescriptor prop, ListSortDirection direction)
        {
            var items = Items as List<T>;
            if (items == null) return;

            items.Sort((x, y) =>
            {
                object vx = prop.GetValue(x);
                object vy = prop.GetValue(y);
                int cmp = CompareValues(vx, vy);
                return direction == ListSortDirection.Ascending ? cmp : -cmp;
            });

            _sortProperty = prop;
            _sortDirection = direction;
            _isSorted = true;
            OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
        }

        protected override void RemoveSortCore()
        {
            _isSorted = false;
            _sortProperty = null;
        }

        private static int CompareValues(object a, object b)
        {
            if (ReferenceEquals(a, b)) return 0;
            if (a == null) return -1;
            if (b == null) return 1;

            if (a is string sa && b is string sb)
                return StringComparer.CurrentCultureIgnoreCase.Compare(sa, sb);

            if (a is IComparable ca)
                return ca.CompareTo(b);

            return StringComparer.CurrentCultureIgnoreCase.Compare(a.ToString(), b.ToString());
        }
    }
}
