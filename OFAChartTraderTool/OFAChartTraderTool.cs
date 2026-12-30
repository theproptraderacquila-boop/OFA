#region Using declarations
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Serialization;
using NinjaTrader.Cbi;
using NinjaTrader.Gui;
using NinjaTrader.Gui.Chart;
using NinjaTrader.Gui.SuperDom;
using NinjaTrader.Gui.Tools;
using NinjaTrader.Data;
using NinjaTrader.NinjaScript;
using NinjaTrader.Core.FloatingPoint;

#endregion



#region NinjaScript generated code. Neither change nor remove.

namespace NinjaTrader.NinjaScript.Indicators
{
	public partial class Indicator : NinjaTrader.Gui.NinjaScript.IndicatorRenderBase
	{
		
		private OFAChartEntryTool[] cacheOFAChartEntryTool;

		
		public OFAChartEntryTool OFAChartEntryTool(NinjaTrader.OFA.OFAChart_ModifierKeys buyModifier, NinjaTrader.OFA.OFAChart_ModifierKeys sellModifier, bool showPreviewLines, bool useMIT, bool useStopLimit)
		{
			return OFAChartEntryTool(Input, buyModifier, sellModifier, showPreviewLines, useMIT, useStopLimit);
		}


		
		public OFAChartEntryTool OFAChartEntryTool(ISeries<double> input, NinjaTrader.OFA.OFAChart_ModifierKeys buyModifier, NinjaTrader.OFA.OFAChart_ModifierKeys sellModifier, bool showPreviewLines, bool useMIT, bool useStopLimit)
		{
			if (cacheOFAChartEntryTool != null)
				for (int idx = 0; idx < cacheOFAChartEntryTool.Length; idx++)
					if (cacheOFAChartEntryTool[idx].BuyModifier == buyModifier && cacheOFAChartEntryTool[idx].SellModifier == sellModifier && cacheOFAChartEntryTool[idx].ShowPreviewLines == showPreviewLines && cacheOFAChartEntryTool[idx].UseMIT == useMIT && cacheOFAChartEntryTool[idx].UseStopLimit == useStopLimit && cacheOFAChartEntryTool[idx].EqualsInput(input))
						return cacheOFAChartEntryTool[idx];
			return CacheIndicator<OFAChartEntryTool>(new OFAChartEntryTool(){ BuyModifier = buyModifier, SellModifier = sellModifier, ShowPreviewLines = showPreviewLines, UseMIT = useMIT, UseStopLimit = useStopLimit }, input, ref cacheOFAChartEntryTool);
		}

	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		
		public Indicators.OFAChartEntryTool OFAChartEntryTool(NinjaTrader.OFA.OFAChart_ModifierKeys buyModifier, NinjaTrader.OFA.OFAChart_ModifierKeys sellModifier, bool showPreviewLines, bool useMIT, bool useStopLimit)
		{
			return indicator.OFAChartEntryTool(Input, buyModifier, sellModifier, showPreviewLines, useMIT, useStopLimit);
		}


		
		public Indicators.OFAChartEntryTool OFAChartEntryTool(ISeries<double> input , NinjaTrader.OFA.OFAChart_ModifierKeys buyModifier, NinjaTrader.OFA.OFAChart_ModifierKeys sellModifier, bool showPreviewLines, bool useMIT, bool useStopLimit)
		{
			return indicator.OFAChartEntryTool(input, buyModifier, sellModifier, showPreviewLines, useMIT, useStopLimit);
		}
	
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		
		public Indicators.OFAChartEntryTool OFAChartEntryTool(NinjaTrader.OFA.OFAChart_ModifierKeys buyModifier, NinjaTrader.OFA.OFAChart_ModifierKeys sellModifier, bool showPreviewLines, bool useMIT, bool useStopLimit)
		{
			return indicator.OFAChartEntryTool(Input, buyModifier, sellModifier, showPreviewLines, useMIT, useStopLimit);
		}


		
		public Indicators.OFAChartEntryTool OFAChartEntryTool(ISeries<double> input , NinjaTrader.OFA.OFAChart_ModifierKeys buyModifier, NinjaTrader.OFA.OFAChart_ModifierKeys sellModifier, bool showPreviewLines, bool useMIT, bool useStopLimit)
		{
			return indicator.OFAChartEntryTool(input, buyModifier, sellModifier, showPreviewLines, useMIT, useStopLimit);
		}

	}
}

#endregion
