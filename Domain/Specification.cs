using AccountingDLL.DbEntities;

namespace Accounting.Domain
{
    public interface ISpecification<T>
    {
        bool IsSatisfiedBy(T entity);
    }
    public class AccountSpecification : ISpecification<Account>
    {
        public bool IsSatisfiedBy(Account entity)
        {
            if(entity.type == "Active" || entity.type == "Passive" || entity.type == "Net Worth" || entity.type == "Income" || entity.type == "Expenses")
            {
                if(entity.nature == "Creditor" || entity.nature == "Debtor")
                {
                        return true;
                }
            }
            return false;
        }
    }
    public class JournalEntryLinesSpecification : ISpecification<JournalEntryLine>
    {
        public bool IsSatisfiedBy(JournalEntryLine entity)
        {
            if(entity.credit > 0 && entity.debit == 0 || entity.debit > 0 && entity.credit == 0)
            { 
                return true;   
            }
            return false;
        }
    }
}
//