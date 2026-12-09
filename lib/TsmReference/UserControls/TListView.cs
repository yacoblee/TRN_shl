using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TsmReference
{
    public class TListView : ListView
    {
        public TListView()
        {
            //Dock = DockStyle.Fill;
            Font = new System.Drawing.Font("맑은 고딕", 9, System.Drawing.FontStyle.Regular);
            Margin = new Padding(3);
        }

        public void AddColumn(params string[] values)
        {
            Columns.Clear();
            for (int i = 0; i < values?.Length; i++)
            {
                Columns.Add(values[i], 100, HorizontalAlignment.Center);
            }
        }

        public void AddItem(params string[] values)
        {
            if (Columns.Count == values.Length)
            {
                var item = new ListViewItem();

                item.SubItems.AddRange(values);

                myCache.Add(item);

                VirtualListSize = myCache.Count;
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);

            var width = (int)(Width / (double)Columns.Count + 0.5);
            for(int i = 0; i < Columns.Count; i++)
            {
                Columns[i].Width = width;
            }
        }

        protected override void OnColumnReordered(ColumnReorderedEventArgs e)
        {
            base.OnColumnReordered(e);

            var width = (int)(Width / (double)Columns.Count + 0.5);
            for (int i = 0; i < Columns.Count; i++)
            {
                Columns[i].Width = width;
            }
        }

        private List<ListViewItem> myCache = new List<ListViewItem>();
        
        private int firstItem;

        protected override void OnRetrieveVirtualItem(RetrieveVirtualItemEventArgs e)
        {
            base.OnRetrieveVirtualItem(e);

            try
            {
                if (myCache != null && e.ItemIndex >= firstItem && e.ItemIndex < firstItem + myCache.Count)
                {
                    //A cache hit, so get the ListViewItem from the cache instead of making a new one.
                    e.Item = myCache[e.ItemIndex - firstItem];
                }
                else
                {
                    //A cache miss, so create a new ListViewItem and pass it back.
                    int x = e.ItemIndex * e.ItemIndex;
                    e.Item = new ListViewItem(x.ToString());
                }
            }
            catch (Exception)
            {

            }
        }

        protected override void OnCacheVirtualItems(CacheVirtualItemsEventArgs e)
        {
            base.OnCacheVirtualItems(e);

            try
            {
                //We've gotten a request to refresh the cache.
                //First check if it's really neccesary.
                if (myCache != null && e.StartIndex >= firstItem && e.EndIndex <= firstItem + myCache.Count)
                {
                    //If the newly requested cache is a subset of the old cache, 
                    //no need to rebuild everything, so do nothing.
                    return;
                }

                //Now we need to rebuild the cache.
                firstItem = e.StartIndex;
                int length = e.EndIndex - e.StartIndex + 1; //indexes are inclusive
                myCache = new List<ListViewItem>();

                //Fill the cache with the appropriate ListViewItems.
                int x = 0;
                for (int i = 0; i < length; i++)
                {
                    x = (i + firstItem) * (i + firstItem);
                    myCache.Add(new ListViewItem(x.ToString()));
                }
            }
            catch (Exception)
            {

            }
        }

        protected override void OnSearchForVirtualItem(SearchForVirtualItemEventArgs e)
        {
            base.OnSearchForVirtualItem(e);

            try
            {
                //We've gotten a search request.
                //In this example, finding the item is easy since it's
                //just the square of its index.  We'll take the square root
                //and round.
                double x = 0;
                if (Double.TryParse(e.Text, out x)) //check if this is a valid search
                {
                    x = Math.Sqrt(x);
                    x = Math.Round(x);
                    e.Index = (int)x;
                }
                //If e.Index is not set, the search returns null.
                //Note that this only handles simple searches over the entire
                //list, ignoring any other settings.  Handling Direction, StartIndex,
                //and the other properties of SearchForVirtualItemEventArgs is up
                //to this handler.
            }
            catch (Exception)
            {

            }
        }
    }
}
