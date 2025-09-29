using Pol_Laminat.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pol_Laminat.Function
{
    class MaterialAmountCalculation
    {
        static int Calculate(int productID, int materialTypeID, int ProductionGoal, double param1, double param2)
        {
            PolLaminatContext context = new();
            Product? product = context.Products.Find(productID);
            Material? material = context.Materials.Find(materialTypeID);
            if ( material == null || product == null || param1 <= 0 || param2 <= 0)
            {
                return -1;
            }
            double productParam = context.ProductCoefficients.Find(product.PPcType).PcCoefficient;
            context.Dispose();
            return Convert.ToInt32(Math.Ceiling(Convert.ToDouble(ProductionGoal) * productParam * param1 * param2 / (1.0 - material.MDefectRate)));
        }
    }
}
