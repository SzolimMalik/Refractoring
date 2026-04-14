using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            //Errors
            if (customerId <= 0)
            {
                throw new ArgumentException("Customer id must be positive");
            }

            if (string.IsNullOrWhiteSpace(planCode))
            {
                throw new ArgumentException("Plan code is required");
            }

            if (seatCount <= 0)
            {
                throw new ArgumentException("Seat count must be positive");
            }

            if (string.IsNullOrWhiteSpace(paymentMethod))
            {
                throw new ArgumentException("Payment method is required");
            }

            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();

            RepoClass customerRepository = new RepoClass(new CustomerRepository());
            RepoClass planRepository = new RepoClass(new SubscriptionPlanRepository());

            Customer customer = (Customer)customerRepository.GetItem(customerId.ToString());
            SubscriptionPlan plan = (SubscriptionPlan)planRepository.GetItem(normalizedPlanCode);

            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }

            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;           
            DecisionMaker customeRtypeDisc = new CustomerDecisionMaker(customer.Segment, plan.IsEducationEligible);
            DecisionMaker loyalDisc = new CustomerLoyalDisc(customer.YearsWithCompany);
            DecisionMaker teamDisc = new ChairDisc(seatCount);
            List<DecisionMaker> strategies = new List<DecisionMaker>(){customeRtypeDisc, loyalDisc, teamDisc};
            PaymentStrategy payfee = new PFeeCalc().GetPaymentStrategy(normalizedPaymentMethod);
            SupportFeeType supportFeeT = new GetSupFeee().GetPaymentStrategy(includePremiumSupport, normalizedPlanCode);
            TaxesLogic tax = new TaxesLogic(customer.Country);
            InvoiceCalculator newRenewal = new CalcCustomerRenewal(strategies, payfee, baseAmount, supportFeeT, tax, customer.LoyaltyPoints, useLoyaltyPoints);

            decimal finalAmount = newRenewal.getResult();
            string notes = newRenewal.getNotes();
            decimal discountAmount = newRenewal.getDiscount();
            decimal supportFee = newRenewal.getSupportFee();
            decimal paymentFee = newRenewal.getPaymentFee();
            decimal taxAmount = newRenewal.getTax();

            var invoice = new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(discountAmount, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(supportFee, 2, MidpointRounding.AwayFromZero),
                PaymentFee = Math.Round(paymentFee, 2, MidpointRounding.AwayFromZero),
                TaxAmount = Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero),
                FinalAmount = Math.Round(finalAmount, 2, MidpointRounding.AwayFromZero),
                Notes = notes.Trim(),
                GeneratedAt = DateTime.UtcNow
            };

            LegacyBillingGateway.SaveInvoice(invoice);
            Sender output = new EmailSender(
                customer.Email,
                "Subscription renewal invoice",
                $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}."
                );
            output.send();

            return invoice;
        }
    }
}
