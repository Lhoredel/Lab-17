using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab_17
{
    internal class Program
    {
        enum CouponType { Percent, Fixed, FreeShipping }

        class Coupon
        {
            public CouponType Type { get; }
            public decimal Amount { get; }
            public string Code { get; }
            public bool IsMutuallyExclusive { get; }

            public Coupon(string code)
            {
                Code = code.ToUpper();
                if (Code.EndsWith("OFF"))
                {
                    Type = CouponType.Fixed;
                    Amount = decimal.Parse(Code.Replace("OFF", ""));
                }
                else if (Code.EndsWith("%"))
                { 
                    Type = CouponType.Percent;
                    Amount = decimal.Parse(Code.Replace("%", ""));
                }
                else if (Code == "FREESHIP")
                {
                    Type = CouponType.FreeShipping;
                    Amount = 0;
                }
                else
                {
                    throw new ArgumentException("Unknown coupon code: " + code);
                }

                IsMutuallyExclusive = (Type == CouponType.Percent);
            }

            public decimal Apply(decimal subtotal, decimal shipping)
            {
                switch (Type)
                {
                    case CouponType.Fixed:
                        return Math.Max(0, subtotal - Amount);
                    case CouponType.Percent:
                        return subtotal * (1 - Amount / 100m);
                    case CouponType.FreeShipping:
                        return subtotal; 
                    default:
                        return subtotal;
                }
            }
        }

        static decimal CalculateTotal(decimal subtotal, decimal shipping, List<Coupon> coupons)
        {
            decimal total = subtotal;
            bool freeShipping = false;

           
            foreach (var coupon in coupons.OrderBy(c => c.Type))
            {
                if (coupon.Type == CouponType.FreeShipping)
                    freeShipping = true;
                else
                    total = coupon.Apply(total, shipping);
            }

            if (!freeShipping)
                total += shipping;

            return Math.Max(0, total);
        }

        static bool IsValidStack(List<Coupon> stack)
        {
         return stack.Count(c => c.IsMutuallyExclusive) <= 1;
        }

        static List<List<Coupon>> GetAllValidStacks(List<Coupon> coupons)
        {
            var result = new List<List<Coupon>>();
            int n = coupons.Count;
            for (int i = 1; i < (1 << n); i++)
            {
                var stack = new List<Coupon>();
                for (int j = 0; j < n; j++)
                    if ((i & (1 << j)) != 0)
                        stack.Add(coupons[j]);
                if (IsValidStack(stack))
                    result.Add(stack);
            }
            return result;
        }

        static void Main(string[] args)
        {
            decimal cartTotal = 100m;
            decimal shipping = 10m;
            var couponStrings = new List<string> { "10OFF", "FREESHIP", "15%" };
            var coupons = couponStrings.Select(s => new Coupon(s)).ToList();

            var validStacks = GetAllValidStacks(coupons);

            decimal bestTotal = decimal.MaxValue;
            List<Coupon> bestStack = null;

            foreach (var stack in validStacks)
            {
                decimal total = CalculateTotal(cartTotal, shipping, stack);
                if (total < bestTotal)
                {
                    bestTotal = total;
                    bestStack = stack;
                }
            }

            Console.WriteLine($"Best total: {bestTotal:C}");
            Console.WriteLine("Best coupon stack: " + string.Join(", ", bestStack.Select(c => c.Code)));
        }
    }
}
