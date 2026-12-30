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
		
		private OFAIndicatorSTCOREBH[] cacheOFAIndicatorSTCOREBH;

		
		public OFAIndicatorSTCOREBH OFAIndicatorSTCOREBH(int clusterPercent_VCA, int valueAreaPercent_VCA, NinjaTrader.OFA.OFABHColorLogic _colorLogic)
		{
			return OFAIndicatorSTCOREBH(Input, clusterPercent_VCA, valueAreaPercent_VCA, _colorLogic);
		}


		
		public OFAIndicatorSTCOREBH OFAIndicatorSTCOREBH(ISeries<double> input, int clusterPercent_VCA, int valueAreaPercent_VCA, NinjaTrader.OFA.OFABHColorLogic _colorLogic)
		{
			if (cacheOFAIndicatorSTCOREBH != null)
				for (int idx = 0; idx < cacheOFAIndicatorSTCOREBH.Length; idx++)
					if (cacheOFAIndicatorSTCOREBH[idx].ClusterPercent_VCA == clusterPercent_VCA && cacheOFAIndicatorSTCOREBH[idx].ValueAreaPercent_VCA == valueAreaPercent_VCA && cacheOFAIndicatorSTCOREBH[idx]._ColorLogic == _colorLogic && cacheOFAIndicatorSTCOREBH[idx].EqualsInput(input))
						return cacheOFAIndicatorSTCOREBH[idx];
			return CacheIndicator<OFAIndicatorSTCOREBH>(new OFAIndicatorSTCOREBH(){ ClusterPercent_VCA = clusterPercent_VCA, ValueAreaPercent_VCA = valueAreaPercent_VCA, _ColorLogic = _colorLogic }, input, ref cacheOFAIndicatorSTCOREBH);
		}

	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		
		public Indicators.OFAIndicatorSTCOREBH OFAIndicatorSTCOREBH(int clusterPercent_VCA, int valueAreaPercent_VCA, NinjaTrader.OFA.OFABHColorLogic _colorLogic)
		{
			return indicator.OFAIndicatorSTCOREBH(Input, clusterPercent_VCA, valueAreaPercent_VCA, _colorLogic);
		}


		
		public Indicators.OFAIndicatorSTCOREBH OFAIndicatorSTCOREBH(ISeries<double> input , int clusterPercent_VCA, int valueAreaPercent_VCA, NinjaTrader.OFA.OFABHColorLogic _colorLogic)
		{
			return indicator.OFAIndicatorSTCOREBH(input, clusterPercent_VCA, valueAreaPercent_VCA, _colorLogic);
		}
	
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		
		public Indicators.OFAIndicatorSTCOREBH OFAIndicatorSTCOREBH(int clusterPercent_VCA, int valueAreaPercent_VCA, NinjaTrader.OFA.OFABHColorLogic _colorLogic)
		{
			return indicator.OFAIndicatorSTCOREBH(Input, clusterPercent_VCA, valueAreaPercent_VCA, _colorLogic);
		}


		
		public Indicators.OFAIndicatorSTCOREBH OFAIndicatorSTCOREBH(ISeries<double> input , int clusterPercent_VCA, int valueAreaPercent_VCA, NinjaTrader.OFA.OFABHColorLogic _colorLogic)
		{
			return indicator.OFAIndicatorSTCOREBH(input, clusterPercent_VCA, valueAreaPercent_VCA, _colorLogic);
		}

	}
}

#endregion
