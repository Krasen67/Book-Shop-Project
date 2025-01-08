using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Strategy_design_pattern
{
    public class FilterClass
    {
        private List<IFilterStrategy> _filterStrategies;

        public FilterClass()
        {
            _filterStrategies = new List<IFilterStrategy>();
        }

        public void AddStrategy(IFilterStrategy strategy)
        {
            _filterStrategies.Add(strategy);
        }
        public List<Product> ExecuteStrategies(List<Product> products, List<string>filters)
        {
            if (filters.Count > 0)
            {
                List<Product> result = new List<Product>();
                foreach (IFilterStrategy filter in _filterStrategies)
                {
                    result=filter.GetFilteredProducts(products);
                }
                return result;
            }
            return products;
        }
        public void ClearStrategies()
        {
            _filterStrategies.Clear();
        }
        public int StrategyCount()
        {
            return _filterStrategies.Count;
        }
    }
}
