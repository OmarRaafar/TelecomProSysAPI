using ApplicationTele.ContractTele;
using AutoMapper;
using DTOsTele.Bill;
using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationTele.ServiceTele
{
    public class BillService : IBillService
    {
        private readonly ISubscriberRepository _subscriberRepo;
        private readonly IUsageRecordRepository _usageRepo;
        private readonly IBillRepository _billRepo;
        private readonly IMapper _mapper;

        public BillService(ISubscriberRepository subscriberRepo,
                           IUsageRecordRepository usageRepo,
                           IBillRepository billRepo,
                           IMapper mapper)
        {
            _subscriberRepo = subscriberRepo;
            _usageRepo = usageRepo;
            _billRepo = billRepo;
            _mapper = mapper;
        }
        /// <summary>
        /// توليد فاتورة جديدة
        /// </summary>
        /// <param name="subscriberId"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<BillReadDto> GenerateBillAsync(int subscriberId, string month)
        {
            //  1) التأكد من المشترك
            var subscriber = await _subscriberRepo.GetByIdAsync(subscriberId);
            if (subscriber == null)
                throw new Exception("Subscriber not found.");

            //  2) حساب بداية ونهاية الشهر
            var monthStart = DateTime.Parse($"{month}-01");
            var nextMonth = monthStart.AddMonths(1);

            //  3) جلب السجلات الخاصة بهذا الشهر
            var usageRecords = await _usageRepo.FindAsync(u =>
                u.SubscriberId == subscriberId &&
                u.Timestamp >= monthStart &&
                u.Timestamp < nextMonth);

            if (!usageRecords.Any())
                throw new Exception($"No usage records found for {month}");

            //  4) التأكد إن الفاتورة مش موجودة مسبقًا
            var existingBill = await _billRepo.FindAsync(b =>
                b.SubscriberId == subscriberId && b.Month == month);
            if (existingBill.Any())
                throw new Exception("Bill already exists for this month.");

            //  5) حساب التكلفة
            decimal usageCost = 0;


            var totalCalls = usageRecords.Sum(u => u.CallMinutes);
            var totalData = usageRecords.Sum(u => u.DataMB);
            bool exceededCalls = totalCalls > 1000;
            bool exceededData = totalData > 10240;
            foreach (var record in usageRecords)
            {
                decimal callRate = (record.Timestamp.Hour >= 8 && record.Timestamp.Hour < 20)
                    ? 0.15m : 0.05m;

                record.CallsCost = record.CallMinutes * callRate;
                record.DataCost = (decimal)record.DataMB * (record.IsRoaming ? 0.20m : 0.05m);
                record.SmsCost = record.SMSCount * (record.IsRoaming ? 0.10m : 0.02m);
                if (exceededCalls) record.CallsCost *= 2;
                if (exceededData) record.DataCost *= 2;

                record.TotalCost = record.CallsCost + record.DataCost + record.SmsCost;
                usageCost += record.TotalCost;
            }

            //  6) رسوم التجوال
            decimal roamingCharges = subscriber.IsRoaming ? usageCost * 0.10m : 0m;

            //  7) خصم الولاء
            decimal loyaltyDiscount = 0m;
            if (subscriber.ActivatedAt.AddYears(2) < DateTime.Now)
                loyaltyDiscount = (usageCost + subscriber.PlanFee) * 0.05m;

            //  8) VAT
            decimal vat = (usageCost + subscriber.PlanFee - loyaltyDiscount) * 0.15m;

            //  9) الإجمالي النهائي
            decimal finalAmount = subscriber.PlanFee + usageCost + roamingCharges + vat - loyaltyDiscount;

            //  10) إنشاء الفاتورة
            var bill = new Bill
            {
                SubscriberId = subscriberId,
                Month = month,
                PlanFee = subscriber.PlanFee,
                UsageCost = usageCost,
                RoamingCharges = roamingCharges,
                Discounts = loyaltyDiscount,
                VAT = vat,
                FinalAmount = finalAmount
            };

            await _billRepo.AddAsync(bill);
            await _billRepo.SaveChangesAsync();

            //  11) ربط الفاتورة بالمشترك (للعرض فقط)
            bill.Subscriber = subscriber;

            //  12) تحويل لـ DTO جاهز للعرض
            return _mapper.Map<BillReadDto>(bill);
        }

        public async Task<BillReadDto?> GetBillByMonthAsync(int subscriberId, string month)
        {
            var bill = (await _billRepo.FindAsync(b => b.SubscriberId == subscriberId && b.Month == month)).FirstOrDefault();
            if (bill == null)
                return null;

            bill.Subscriber = await _subscriberRepo.GetByIdAsync(subscriberId);
            return _mapper.Map<BillReadDto>(bill);
        }
    }

}
