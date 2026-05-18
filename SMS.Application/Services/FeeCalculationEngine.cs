using SMS.Domain.Entities;

namespace SMS.Application.Services
{
    public class FeeCalculationEngine
    {
        private readonly ConcessionEngineService _concession;
        private readonly LateFeeEngine _lateFeeEngine;

        public FeeCalculationEngine(
            ConcessionEngineService concession,
            LateFeeEngine lateFeeEngine)
        {
            _concession = concession;
            _lateFeeEngine = lateFeeEngine;
        }

        public decimal CalculateNetPayable(
            Student student,
            List<FeeStructure> feeStructures,
            List<StudentConcession> concessions,
            LateFeeRule? lateRule = null,
            DateTime? dueDate = null,
            DateTime? paymentDate = null)
        {
            decimal total = 0;

            // ================= BASE FEES =================
            foreach (var fee in feeStructures)
            {
                total += fee.Amount;
            }

            // ================= TRANSPORT FEE =================
            if (student.StudentTransport != null &&
                student.StudentTransport.IsActive)
            {
                total += student.StudentTransport.MonthlyFee;
            }

            // ================= CATEGORY DISCOUNT (DB BASED) =================
            var categoryDiscount = 0m;

            if (student.StudentCategory != null)
            {
                categoryDiscount = total * (student.StudentCategory.DiscountPercentage / 100m);
            }

            // ================= OTHER CONCESSIONS =================
            var concessionDiscount = _concession.CalculateConcession(
                student,
                total,
                concessions);

            decimal net = total - categoryDiscount - concessionDiscount;

            // ================= LATE FEE =================
            if (lateRule != null && dueDate.HasValue && paymentDate.HasValue)
            {
                var lateFee = _lateFeeEngine.CalculateLateFee(
                    dueDate.Value,
                    paymentDate.Value,
                    net,
                    lateRule);

                net += lateFee;
            }

            return net < 0 ? 0 : net;
        }

        public decimal CalculateConcessionOnly(
            Student student,
            decimal baseAmount,
            List<StudentConcession> concessions)
        {
            var categoryDiscount = 0m;

            if (student.StudentCategory != null)
            {
                categoryDiscount =
                    baseAmount * (student.StudentCategory.DiscountPercentage / 100m);
            }

            var concessionDiscount =
                _concession.CalculateConcession(student, baseAmount, concessions);

            return categoryDiscount + concessionDiscount;
        }
    }
}