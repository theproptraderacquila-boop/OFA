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
		
		private OFAIndSTProfileAccess[] cacheOFAIndSTProfileAccess;

		
		public OFAIndSTProfileAccess OFAIndSTProfileAccess()
		{
			return OFAIndSTProfileAccess(Input);
		}


		
		public OFAIndSTProfileAccess OFAIndSTProfileAccess(ISeries<double> input)
		{
			if (cacheOFAIndSTProfileAccess != null)
				for (int idx = 0; idx < cacheOFAIndSTProfileAccess.Length; idx++)
					if ( cacheOFAIndSTProfileAccess[idx].EqualsInput(input))
						return cacheOFAIndSTProfileAccess[idx];
			return CacheIndicator<OFAIndSTProfileAccess>(new OFAIndSTProfileAccess(), input, ref cacheOFAIndSTProfileAccess);
		}

	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		
		public Indicators.OFAIndSTProfileAccess OFAIndSTProfileAccess()
		{
			return indicator.OFAIndSTProfileAccess(Input);
		}


		
		public Indicators.OFAIndSTProfileAccess OFAIndSTProfileAccess(ISeries<double> input )
		{
			return indicator.OFAIndSTProfileAccess(input);
		}
	
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		
		public Indicators.OFAIndSTProfileAccess OFAIndSTProfileAccess()
		{
			return indicator.OFAIndSTProfileAccess(Input);
		}


		
		public Indicators.OFAIndSTProfileAccess OFAIndSTProfileAccess(ISeries<double> input )
		{
			return indicator.OFAIndSTProfileAccess(input);
		}

	}
}

#endregion
