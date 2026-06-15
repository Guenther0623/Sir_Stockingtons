using ScottPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SirStockingtons.objects
{
    public class HistoryPlotObject
    {
        public string plotWindow { get; set; }
        public string candleSize { get; set; }

        private HistoryPlotObject() { }

        public static HistoryPlotObject CreateObject(string plw, string cds)
        {
            return new HistoryPlotObject
            {
                plotWindow = plw.ToUpper(),
                candleSize = cds.ToUpper(),
                
            };
        }
    }
}
