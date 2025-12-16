namespace GitPrograms.Program4_MergeConflict
{
    class PaymentService
    {
        public bool ProcessPayment(dynamic payment)
        {
            return payment.Amount > 0;
        }
    }
}
