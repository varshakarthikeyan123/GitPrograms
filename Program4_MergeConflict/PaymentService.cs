namespace GitPrograms.Program4_MergeConflict
{
    class PaymentService
    {
        public bool ProcessPayment(dynamic payment)
        {
            if (payment == null) return false;
            return payment.Amount > 0;
        }
    }
}
