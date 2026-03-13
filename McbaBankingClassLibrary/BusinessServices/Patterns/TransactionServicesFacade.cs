namespace McbaBankingClassLibrary.BusinessServices
{
    // Facade class for services
    //Author: Kithmini De Silva - S4116079
    public class TransactionServicesFacade
    {
        /*
         * References: https://www.geeksforgeeks.org/
        Facade design pattern is a design pattern which provides a single interface for a collection of interfaces in a subsystem. 
        A high-level interface defined by Facade facilitates the ease in use of the subsystem
        */
        private readonly WithdrawService _withdrawService;
        private readonly TransferService _transferService;

        public TransactionServicesFacade(
            WithdrawService withdrawService,
            TransferService transferService)
        {
            _withdrawService = withdrawService;
            _transferService = transferService;
        }

        //Call the withdrawal service
        public void Withdraw(int customerId) => _withdrawService.Withdraw(customerId);
        
        //Call transfer service
        public void TransferFunds(int customerId) => _transferService.TransferFunds(customerId);
        
        //Call deposit service
        public void DepositAmount(TransactionManager transactionManager, AccountManager accountManager, int customerId) => DepositService.DepositAmount(transactionManager, accountManager, customerId);
        
        //Call show for customer service
        public void AccountsMenu(int customerId, AccountManager accountManager, TransactionManager transactionManager) => TransactionsTableService.AccountsMenu(customerId, accountManager, transactionManager);

    }
}
