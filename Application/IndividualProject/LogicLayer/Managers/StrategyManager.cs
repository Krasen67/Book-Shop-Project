using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Managers
{
    public class StrategyManager
    {
        private IFilterStrategy _filterStrategy;

        public StrategyManager(IFilterStrategy filterStrategy)
        {
            _filterStrategy = filterStrategy;
        }

        public void SetStrategy(IFilterStrategy filterStrategy)
        {
            this._filterStrategy = filterStrategy;
        }
        public IFilterStrategy GetStrategy()
        {
            return _filterStrategy;
        }
    }
}
